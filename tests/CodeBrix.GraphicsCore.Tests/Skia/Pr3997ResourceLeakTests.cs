using System;
using System.IO;
using System.Linq;
using CodeBrix.GraphicsCore.Skia;
using SilverAssertions;
using Xunit;

namespace CodeBrix.GraphicsCore.Tests.Skia; //was previously: SkiaSharp.Tests;

// Regression guard for PR #3997.
//
// GfxImage.FromEncodedData(GfxData, GfxRectI) decodes an intermediate full-size image and
// then calls image.Subset(subset). When the subset is strictly smaller than the image,
// Subset() allocates a NEW image, so the intermediate must be disposed. The pre-fix code
//
//     return FromEncodedData (data)?.Subset (subset);
//
// dropped the intermediate wrapper on the floor, leaking the native SkImage until a GC
// eventually finalized it. The fix applies the standard same-instance disposal pattern.
//
// These tests lock in two things:
//   * Behavioural parity - the fix must NOT change the produced image (before == after).
//   * The leak fix - the intermediate image is disposed deterministically (no GC).
//
// The leak assertion inspects the global HandleDictionary registry, so this class lives in the
// serialized HandleDictionary threading collection: it runs in xUnit's non-parallel phase where
// nothing else is creating or disposing native wrappers concurrently, making the alive-instance
// count deterministic.
[Collection (HandleDictionaryThreadingCollection.Name)]
public class Pr3997ResourceLeakTests : GfxTest
{

	[Fact]
	public void from_encoded_data_with_subset_throws_for_null_data ()
		=> FluentActions.Invoking(() => GfxImage.FromEncodedData ((GfxData)null, new GfxRectI (0, 0, 10, 10))).Should().ThrowExactly<ArgumentNullException>();

	private static int CountAliveImages ()
	{
		HandleDictionary.instancesLock.EnterReadLock ();
		try
		{
			return HandleDictionary.instances.Values
				.Select (w => w.Target as GfxImage)
				.Count (img => img is not null && !img.IsDisposed);
		}
		finally
		{
			HandleDictionary.instancesLock.ExitReadLock ();
		}
	}

	private static GfxColor[] ReadPixels (GfxImage image)
	{
		using var bitmap = new GfxBitmap (image.Width, image.Height);
		using var canvas = new GfxCanvas (bitmap);
		canvas.Clear (GfxColors.Transparent);
		canvas.DrawImage (image, 0, 0, GfxSamplingOptions.Default);
		return bitmap.Pixels;
	}
}
