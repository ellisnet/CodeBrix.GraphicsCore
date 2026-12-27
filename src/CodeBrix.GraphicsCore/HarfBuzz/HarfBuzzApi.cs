namespace CodeBrix.GraphicsCore.HarfBuzz; //was previously: HarfBuzzSharp;

internal unsafe partial class HarfBuzzApi
{
	private static readonly NativeHarfBuzzApi Backend;

	// CodeBrix.GraphicsCore: every operation goes to the platform library (NativeBackend), which loads the native
	// library here. When it is missing, this throws the GraphicsCoreNativeLibraryException that names the platform
	// package to add.
	static HarfBuzzApi ()
	{
		Backend = NativeBackend.Require (GraphicsCoreNativeLibraries.HarfBuzzLibraryName).CreateHarfBuzzApi ();
	}
}
