using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CodeBrix.GraphicsCore.WebGpu.Native;

namespace CodeBrix.GraphicsCore.Graphics3D.Tests;

/// <summary>
/// Loses a device at one exact moment of a blocking read-back: after the engine has mapped the read-back buffer and
/// before the library asks for the mapped memory. The engine runs the map callbacks of a poll before its
/// "work done" callbacks, so a "work done" callback that destroys the device lands in between.
/// </summary>
internal sealed unsafe class DeviceLossScript : IDisposable
{
    private readonly Device device;
    private readonly Queue queue;
    private readonly bool freeResources;
    private GCHandle self;
    private int submissions;

    private DeviceLossScript(Device device, Queue queue, int submissions, bool freeResources)
    {
        this.device = device;
        this.queue = queue;
        this.submissions = submissions;
        this.freeResources = freeResources;
        self = GCHandle.Alloc(this);
    }

    /// <summary>True once the device has been destroyed.</summary>
    public bool Fired { get; private set; }

    /// <summary>Arms the script; the caller then makes the submissions, the last of which is followed by the blocking map.</summary>
    /// <param name="device">The device to lose.</param>
    /// <param name="queue">The queue the read-back waits for (another device's, to lose a device nobody polls).</param>
    /// <param name="submissions">How many submissions the read-back makes before it maps.</param>
    /// <param name="freeResources">Also let the engine free the device's buffers and textures.</param>
    /// <returns>The script, alive until the device is lost.</returns>
    public static DeviceLossScript Arm(Device device, Queue queue, int submissions = 1, bool freeResources = true)
    {
        WebGpu.Native.WebGpu.DevicePoll(device, 1, null);   // an empty queue: every submission then runs the callback once
        DeviceLossScript script = new DeviceLossScript(device, queue, submissions, freeResources);
        script.Register();
        return script;
    }

    /// <summary>Destroys a device and lets the engine free its buffers and textures.</summary>
    /// <param name="device">The device.</param>
    public static void Destroy(Device device)
    {
        WebGpu.Native.WebGpu.DeviceDestroy(device);
        WebGpu.Native.WebGpu.DevicePoll(device, 1, null);
    }

    /// <summary>Frees the script's handle (only after the device was lost: until then the engine holds it).</summary>
    public void Dispose()
    {
        if (Fired && self.IsAllocated) self.Free();
    }

    private void Register()
    {
        QueueWorkDoneCallbackInfo info = new QueueWorkDoneCallbackInfo
        {
            Mode = CallbackMode.AllowSpontaneous,
            Callback = &OnWorkDone,
            Userdata1 = (void*)GCHandle.ToIntPtr(self),
        };
        WebGpu.Native.WebGpu.QueueOnSubmittedWorkDone(queue, info);
    }

    [UnmanagedCallersOnly(CallConvs = new[] { typeof(CallConvCdecl) })]
    private static void OnWorkDone(QueueWorkDoneStatus status, StringView message, void* userdata1, void* userdata2)
    {
        DeviceLossScript script = (DeviceLossScript)GCHandle.FromIntPtr((IntPtr)userdata1).Target;
        if (script.submissions-- > 0)
        {
            script.Register();
            return;
        }

        if (script.freeResources) Destroy(script.device);
        else WebGpu.Native.WebGpu.DeviceDestroy(script.device);
        script.Fired = true;
    }
}
