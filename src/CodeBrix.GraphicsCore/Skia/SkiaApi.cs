namespace CodeBrix.GraphicsCore.Skia; //was previously: SkiaSharp;

internal partial class SkiaApi
{
	private static readonly NativeSkiaApi Backend;

	// The native-library compatibility gate.
	//
	// SkiaApi is the single internal type through which EVERY call into the native Skia library (CodeBrixSkia; libSkiaSharp in SkiaSharp) flows.
	// Defining an explicit static constructor strips this type's `beforefieldinit` flag, so the CLR
	// guarantees this body runs before the first access to any SkiaApi static member - i.e. before
	// the first byte crosses into native code - on every platform. That covers ALL consumers, including
	// code that only touches non-singleton wrappers (GfxBitmap, GfxCanvas), structs (GfxMatrix), or
	// static utility classes (GfxGraphics): they all reach native only through SkiaApi. The check runs
	// once; a throw becomes a cached TypeInitializationException (inner = the InvalidOperationException
	// carrying the supported-version-range message, or the GraphicsCoreNativeLibraryException that names the
	// platform package the application needs to add) - the desired one-shot poison for an unusable lib.
	//
	// This is deliberately NOT a [ModuleInitializer]. A module initializer runs at ASSEMBLY LOAD, which
	// would load the native library before a consumer can configure native-library loading (adjusting the search
	// path). Placing the gate in SkiaApi's static constructor defers it to the first native call - as late as
	// possible - while still always preceding it, so "set up the native binary, then use Skia later" keeps working.
	//
	// CodeBrix.GraphicsCore: the check itself is the platform library's (NativeBackend.CreateSkiaApi); it must not call
	// back into SkiaApi, whose Backend is still null while it runs.
	static SkiaApi ()
	{
		Backend = NativeBackend.Require (GraphicsCoreNativeLibraries.SkiaLibraryName).CreateSkiaApi ();
	}

	/// <summary>Triggers the static constructor (and so the native library check) before another API class calls into the same native library.</summary>
	internal static void EnsureInitialized ()
	{
	}
}
