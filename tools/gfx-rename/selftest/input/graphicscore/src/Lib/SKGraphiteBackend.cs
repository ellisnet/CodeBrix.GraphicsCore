public enum SKGraphiteBackend {
	// DAWN_SK_GRAPHITE_BACKEND = 0
	/// <summary>The Dawn, or WebGPU, backend.</summary>
	Dawn = 0,
	Metal = 1,
}
class Other { int Dawn = 1; bool B => x == SKGraphiteBackend.Dawn && Dawn == 1; }
