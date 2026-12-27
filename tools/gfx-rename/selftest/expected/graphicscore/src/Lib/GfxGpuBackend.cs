public enum GfxGpuBackend {
	// DAWN_SK_GRAPHITE_BACKEND = 0
	/// <summary>The Dawn, or WebGPU, backend.</summary>
	WebGpu = 0,
	Metal = 1,
}
class Other { int Dawn = 1; bool B => x == GfxGpuBackend.WebGpu && Dawn == 1; }
