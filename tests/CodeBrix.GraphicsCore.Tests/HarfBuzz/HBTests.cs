using System.IO;
using CodeBrix.GraphicsCore.HarfBuzz;
using CodeBrix.GraphicsCore.Skia;
using CodeBrix.GraphicsCore.Tests.Skia;

namespace CodeBrix.GraphicsCore.Tests.HarfBuzz; //was previously: HarfBuzzSharp.Tests;

public class HBTests : BaseTest
{
	protected static readonly Blob Blob;
	protected static readonly Face Face;
	protected static readonly Font Font;

	static HBTests()
	{
		Blob = Blob.FromFile(Path.Combine(PathToFonts, "content-font.ttf"));
		Blob.MakeImmutable();
		Face = new Face(Blob, 0);
		Font = new Font(Face);
	}
}
