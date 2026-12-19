using CodeBrix.GraphicsCore.WebGpu.Native;

namespace CodeBrix.GraphicsCore.Graphics3D;

/// <summary>
/// A set of GPU queries: occlusion (samples that passed the depth test) or timestamp (GPU clock ticks). Write it from
/// passes and frames, then <see cref="GraphicsFrame.ResolveQuerySet" /> it into a buffer made by
/// <see cref="GraphicsContext.CreateQueryResolveBuffer" /> and read that. <see cref="GpuTimer" /> wraps the timestamp
/// case into milliseconds.
/// </summary>
public sealed class GpuQuerySet : GraphicsResource
{
    internal GpuQuerySet(GraphicsContext context, QuerySet handle, QueryType type, int count, bool isWrapped, string label)
        : base(context, label)
    {
        Handle = handle;
        Type = type;
        Count = count;
        IsWrapped = isWrapped;
    }

    /// <summary>The native query set. Owned by this object (for a wrapped one: this object's reference).</summary>
    public QuerySet Handle { get; private set; }

    /// <summary>The query type (<see cref="QueryType.Occlusion" /> or <see cref="QueryType.Timestamp" />).</summary>
    public QueryType Type { get; }

    /// <summary>The number of queries.</summary>
    public int Count { get; }

    /// <summary>The bytes all queries resolve to (<see cref="Count" /> x 8: one 64-bit value per query).</summary>
    public ulong ResolvedSize => (ulong)Count * 8;

    /// <summary>True when the set belongs to another library and this object holds only its own reference.</summary>
    public bool IsWrapped { get; }

    private protected override void ReleaseNative()
    {
        if (!Handle.IsNull) WebGpu.Native.WebGpu.QuerySetRelease(Handle);
        Handle = QuerySet.Null;
    }
}
