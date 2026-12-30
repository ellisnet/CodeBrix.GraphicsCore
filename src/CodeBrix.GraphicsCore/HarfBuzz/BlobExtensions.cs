using System;
using System.Runtime.InteropServices;
using CodeBrix.GraphicsCore.Skia;

namespace CodeBrix.GraphicsCore.HarfBuzz; //was previously: SkiaSharp.HarfBuzz;

/// <summary>Various extension methods to integrate SkiaSharp and a HarfBuzz <see cref="T:CodeBrix.GraphicsCore.HarfBuzz.Blob" />.</summary>
/// <remarks />
public static class BlobExtensions
{
	/// <summary>Converts a seekable stream into a <see cref="T:CodeBrix.GraphicsCore.HarfBuzz.Blob" />.</summary>
	/// <param name="asset">The stream to convert into a <see cref="T:CodeBrix.GraphicsCore.HarfBuzz.Blob" />.</param>
	/// <returns>Returns the new <see cref="T:CodeBrix.GraphicsCore.HarfBuzz.Blob" /> instance.</returns>
	/// <remarks />
	public static Blob ToHarfBuzzBlob(this GfxStreamAsset asset)
	{
		if (asset == null)
		{
			throw new ArgumentNullException(nameof(asset));
		}

		var size = asset.Length;

		Blob blob;

		var memoryBase = asset.GetMemoryBase();
		if (memoryBase != IntPtr.Zero)
		{
			blob = new Blob(memoryBase, size, MemoryMode.ReadOnly, () => asset.Dispose());
		}
		else
		{
			var ptr = Marshal.AllocCoTaskMem(size);
			// Only what the stream gave: the rest of the memory was never written.
			var read = asset.Read(ptr, size);
			blob = new Blob(ptr, read, MemoryMode.ReadOnly, () =>
			{
				Marshal.FreeCoTaskMem(ptr);
				asset.Dispose();
			});
		}

		blob.MakeImmutable();

		return blob;
	}
}
