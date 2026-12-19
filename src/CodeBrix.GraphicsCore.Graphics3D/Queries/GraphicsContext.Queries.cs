using System;
using CodeBrix.GraphicsCore.Graphics3D.Interop;
using CodeBrix.GraphicsCore.WebGpu.Native;

namespace CodeBrix.GraphicsCore.Graphics3D;

/// <summary>The query factories of <see cref="GraphicsContext" />.</summary>
public sealed unsafe partial class GraphicsContext
{
    /// <summary>The most queries one set may hold.</summary>
    public const int MaxQueriesPerSet = 4096;

    /// <summary>
    /// Creates an occlusion or timestamp query set. Timestamp sets need the device feature
    /// <see cref="FeatureName.TimestampQuery" />.
    /// </summary>
    /// <param name="type">The query type.</param>
    /// <param name="count">The number of queries (1 to <see cref="MaxQueriesPerSet" />).</param>
    /// <param name="label">A label, or null.</param>
    /// <returns>The query set.</returns>
    /// <exception cref="InvalidOperationException">The device lacks the feature the type needs.</exception>
    /// <exception cref="GraphicsException">WebGPU rejected the set.</exception>
    public GpuQuerySet CreateQuerySet(QueryType type, int count, string label = null)
    {
        ThrowIfDisposed();
        if (type != QueryType.Occlusion && type != QueryType.Timestamp) throw new ArgumentOutOfRangeException(nameof(type), "A query set is an occlusion or a timestamp set.");
        if (type == QueryType.Timestamp && !HasFeature(FeatureName.TimestampQuery)) throw new InvalidOperationException("Timestamp queries need the device feature FeatureName.TimestampQuery (GraphicsContextOptions.RequiredFeatures).");
        return CreateQuerySetCore(type, count, label);
    }

    /// <summary>Creates a timestamp query set (see <see cref="CreateQuerySet" />).</summary>
    /// <param name="count">The number of queries.</param>
    /// <param name="label">A label, or null.</param>
    /// <returns>The query set.</returns>
    public GpuQuerySet CreateTimestampQuerySet(int count, string label = null) => CreateQuerySet(QueryType.Timestamp, count, label);

    /// <summary>Creates an occlusion query set (see <see cref="CreateQuerySet" />); pass it as <see cref="RenderPassOptions.OcclusionQuerySet" />.</summary>
    /// <param name="count">The number of queries.</param>
    /// <param name="label">A label, or null.</param>
    /// <returns>The query set.</returns>
    public GpuQuerySet CreateOcclusionQuerySet(int count, string label = null) => CreateQuerySet(QueryType.Occlusion, count, label);

    /// <summary>
    /// Creates a buffer to resolve a query set into: <see cref="BufferUsage.QueryResolve" /> plus copy usages, sized
    /// for every query (<see cref="GpuQuerySet.ResolvedSize" />). Read it with <see cref="GpuBuffer.Read{T}(int)" /> of
    /// <see cref="ulong" /> after the frame that resolved it was submitted.
    /// </summary>
    /// <param name="querySet">The query set.</param>
    /// <param name="label">A label, or null.</param>
    /// <returns>The buffer.</returns>
    public GpuBuffer CreateQueryResolveBuffer(GpuQuerySet querySet, string label = null)
    {
        ArgumentNullException.ThrowIfNull(querySet);
        return CreateBuffer(querySet.ResolvedSize, BufferUsage.QueryResolve, label);
    }

    /// <summary>
    /// Creates a <see cref="FrameTimer" />: CPU time per frame, and GPU time per marked pass where the device has
    /// <see cref="FeatureName.TimestampQuery" /> (it never waits for the GPU). A device without the feature still gets a
    /// timer, whose GPU values are "not available".
    /// </summary>
    /// <param name="options">The settings, or null for the defaults.</param>
    /// <returns>The timer.</returns>
    /// <exception cref="ArgumentOutOfRangeException"><see cref="FrameTimerOptions.MaxPasses" /> is outside 1 to <see cref="FrameTimer.MaxPasses" />.</exception>
    public FrameTimer CreateFrameTimer(FrameTimerOptions options = null)
    {
        ThrowIfDisposed();
        return new FrameTimer(this, options);
    }

    /// <summary>
    /// Creates a GPU timer with <paramref name="capacity" /> slots, each measuring one span (a pass, or anything between
    /// two timestamp writes) in milliseconds. Needs <see cref="FeatureName.TimestampQuery" />.
    /// </summary>
    /// <param name="capacity">The number of slots.</param>
    /// <param name="label">A label, or null.</param>
    /// <returns>The timer.</returns>
    public GpuTimer CreateTimer(int capacity = 16, string label = null)
    {
        ThrowIfDisposed();
        return new GpuTimer(this, capacity, label);
    }

    private GpuQuerySet CreateQuerySetCore(QueryType type, int count, string label)
    {
        if (count < 1 || count > MaxQueriesPerSet) throw new ArgumentOutOfRangeException(nameof(count), "A query set holds 1 to " + MaxQueriesPerSet + " queries.");
        using Utf8Text text = new Utf8Text();
        QuerySetDescriptor descriptor = new QuerySetDescriptor { Label = text.View(label), Type = type, Count = (uint)count };
        BeginGuard();
        QuerySet handle = WebGpu.Native.WebGpu.DeviceCreateQuerySet(Device, &descriptor);
        string error = EndGuard();
        if (error != null || handle.IsNull)
        {
            if (!handle.IsNull) WebGpu.Native.WebGpu.QuerySetRelease(handle);
            throw new GraphicsException("The query set" + LabelText(label) + " could not be created: " + (error ?? "wgpuDeviceCreateQuerySet returned null."));
        }

        return new GpuQuerySet(this, handle, type, count, false, label);
    }
}
