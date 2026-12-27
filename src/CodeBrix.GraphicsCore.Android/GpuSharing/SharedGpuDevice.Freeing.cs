using System;
using System.Threading;
using CodeBrix.WebGpu.Native;
using SkiaSharp;
using Engine = CodeBrix.WebGpu.Native.WebGpu;

namespace CodeBrix.GraphicsCore.Android.GpuSharing;

/// <summary>Letting go of what Skia has finished with, and waiting for the GPU.</summary>
/// <remarks>
/// The engine frees an image when no handle reaches the texture and its own work with it is finished. Skia says when it has
/// finished with a wrapper, after the GPU has. With the last one the library's reference goes, but not inside Skia's callback.
/// </remarks>
internal sealed unsafe partial class SharedGpuDevice
{
    private const int CollectDelayMilliseconds = 20;

    private void ScheduleCollect()
    {
        try
        {
            idleTimer.Change(CollectDelayMilliseconds, Timeout.Infinite);
        }
        catch (ObjectDisposedException)
        {
            // The device went away meanwhile, with everything it had to let go.
        }
    }

    /// <summary>
    /// Lets go of what Skia has finished with. Runs after every submit and, when the application goes quiet, from a timer.
    /// Never waits, not even for another thread that is collecting.
    /// </summary>
    internal void Collect()
    {
        if (!Monitor.TryEnter(collectLock)) return;
        try
        {
            DrainDisposals();
        }
        finally
        {
            Monitor.Exit(collectLock);
        }
    }

    // The collect lock must be held: what was dropped first goes first, a context after its textures.
    private void DrainDisposals()
    {
        IDisposable[] items;
        lock (StateLock)
        {
            if (deferredDisposals.Count == 0) return;
            items = deferredDisposals.ToArray();
            deferredDisposals.Clear();
        }

        foreach (IDisposable item in items) item.Dispose();
    }

    /// <summary>
    /// Waits until the GPU has finished everything submitted so far by either side. The locks are free while it waits, and so
    /// are the WebGPU engine's own: <c>wgpuDevicePoll</c> with <c>wait</c> blocks every other thread's submit for as long as it waits.
    /// </summary>
    /// <param name="nanoseconds">The longest wait, or <c>-1</c>.</param>
    /// <returns>False when the time was over or the device is lost.</returns>
    internal bool WaitForSubmittedWork(long nanoseconds = Forever)
    {
        if (lost) return false;
        ulong fence = vulkan.CreateFence();
        if (fence == 0) return false;
        int result;
        lock (SubmitLock) result = vulkan.SubmitFence(fence);
        if (result == VulkanApi.Success)
        {
            result = nanoseconds < 0 ? VulkanApi.Timeout : vulkan.WaitFence(fence, (ulong)nanoseconds);
            while (nanoseconds < 0 && result == VulkanApi.Timeout) result = vulkan.WaitFence(fence, 1_000_000_000);
        }

        lock (StateLock)
        {
            if (result == VulkanApi.Timeout) lateFences.Add(fence);
            else vulkan.DestroyFence(fence);

            // Fences of earlier waits that gave up.
            lateFences.RemoveAll(late =>
            {
                if (vulkan.FenceStatus(late) == VulkanApi.NotReady) return false;
                vulkan.DestroyFence(late);
                return true;
            });
        }

        if (result == VulkanApi.ErrorDeviceLost) lost = true;
        return result == VulkanApi.Success;
    }

    // An application that makes and drops large textures faster than the GPU works would fill the memory, because the engine frees
    // none before the GPU has finished with it. So when half of what is allowed has been dropped, a new texture waits for the
    // GPU to get to where the half before that ended, which it nearly always has.
    private void WaitForDropped()
    {
        lock (StateLock)
        {
            if (droppedBytes < MaxDroppedBytes / 2) return;
            droppedBytes = 0;
        }

        lock (throttleLock)
        {
            if (throttleFence != 0)
            {
                while (!lost && vulkan.WaitFence(throttleFence, 1_000_000_000) == VulkanApi.Timeout)
                {
                }

                vulkan.DestroyFence(throttleFence);
                throttleFence = 0;
            }

            if (IsLost) return;
            ulong fence = vulkan.CreateFence();
            if (fence == 0) return;
            int result;
            lock (SubmitLock) result = vulkan.SubmitFence(fence);
            if (result == VulkanApi.Success) throttleFence = fence;
            else vulkan.DestroyFence(fence);
        }
    }

    /// <summary>The end of Skia's work with a texture: gives back its reference, and makes a <c>wgpuTextureDestroy</c> that had to wait.</summary>
    /// <param name="device">The device.</param>
    /// <param name="texture">The WebGPU texture.</param>
    /// <param name="skia">What Skia knew of the image.</param>
    /// <param name="destroy">Whether the application asked for the destruction meanwhile.</param>
    private sealed class SessionEnd(SharedGpuDevice device, Texture texture, SKGraphiteBackendTexture skia, bool destroy) : IDisposable
    {
        public void Dispose()
        {
            skia.Dispose();
            if (destroy) lock (device.SubmitLock) Engine.TextureDestroy(texture);
            Engine.TextureRelease(texture);
        }
    }
}
