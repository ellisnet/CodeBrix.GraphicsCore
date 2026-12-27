using System;
using System.IO;
using System.Reflection;
using CodeBrix.GraphicsCore.HarfBuzz;
using CodeBrix.GraphicsCore.Skia;
using CodeBrix.GraphicsCore.Tests.Skia;
using SilverAssertions;
using Xunit;

namespace CodeBrix.GraphicsCore.Tests.HarfBuzz; //was previously: HarfBuzzSharp.Tests;

public class HBBlobTests : HBTests
{
	[Fact]
	public void should_create_from_file_name()
	{
		using (var blob = Blob.FromFile(Path.Combine(PathToFonts, "Distortable.ttf")))
		{
			blob.Length.Should().Be(16384);
		}
	}

	[Fact]
	public void should_create_from_stream()
	{
		using (var blob = Blob.FromStream(File.Open(Path.Combine(PathToFonts, "Funkster.ttf"), FileMode.Open, FileAccess.Read)))
		{
			blob.Length.Should().Be(236808);
		}
	}

	[Fact]
	public void blob_from_a_stream_keeps_its_bytes()
	{
		//Arrange
		var bytes = new byte[4000];
		Array.Fill(bytes, (byte)5);
		using var blob = Blob.FromStream(new MemoryStream(bytes));

		//Act
		var others = new byte[2000][];
		for (var i = 0; i < others.Length; i++)
		{
			others[i] = new byte[4000];
			Array.Fill(others[i], (byte)9);
			if (i % 500 == 0) CollectGarbage();
		}

		//Assert
		blob.AsSpan().SequenceEqual(bytes).Should().BeTrue();
		GC.KeepAlive(others);
	}

	[Fact]
	public void empty_blobs_are_exactly_the_same_instance()
	{
		//Arrange
		var emptyBlob1 = Blob.Empty;
		//Act
		var emptyBlob2 = Blob.Empty;

		//Assert
		emptyBlob2.Should().Be(emptyBlob1);
		emptyBlob2.Handle.Should().Be(emptyBlob1.Handle);
		emptyBlob2.Should().BeSameAs(emptyBlob1);
	}

	[Fact]
	public void empty_blobs_are_not_disposed()
	{
		//Arrange
		var emptyBlob = Blob.Empty;
		//Act
		emptyBlob.Dispose();

		//Assert
		emptyBlob.IsDisposed().Should().BeFalse();
		emptyBlob.Handle.Should().NotBe(IntPtr.Zero);
	}
}
