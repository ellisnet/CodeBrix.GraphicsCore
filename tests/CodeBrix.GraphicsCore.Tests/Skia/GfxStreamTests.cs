using System;
using System.Diagnostics;
using System.IO;
using CodeBrix.GraphicsCore.Skia;
using SilverAssertions;
using Xunit;

namespace CodeBrix.GraphicsCore.Tests.Skia; //was previously: SkiaSharp.Tests;

public class GfxStreamTests : GfxTest
{
	[Fact]
	[Trait(Traits.Category.Key, Traits.Category.Values.Smoke)]
	public void can_write_text_to_stream()
	{
		using (var stream = new GfxDynamicMemoryWStream())
		{
			stream.Should().NotBeNull();
			stream.BytesWritten.Should().Be(0);

			stream.WriteText("Hello");

			stream.BytesWritten.Should().Be(5);
		}
	}

	[Fact]
	public void writeable_file_stream_select_correct_stream_for_ascii_path()
	{
		//Act
		var path = Path.Combine(PathToImages, Guid.NewGuid().ToString("D") + ".jpg");

		//Assert
		using (var stream = GfxFileWStream.OpenStream(path))
		{
			stream.Should().BeOfType<GfxFileWStream>();
		}
	}

	[Fact]
	public void writeable_file_stream_select_correct_stream_for_non_ascii_path()
	{
		//Act
		var path = Path.Combine(PathToImages, Guid.NewGuid().ToString("D") + "-上田雅美.jpg");

		//Assert
		using (var stream = GfxFileWStream.OpenStream(path))
		{
			stream.Should().BeOfType<GfxFileWStream>();
			((GfxFileWStream)stream).IsValid.Should().BeTrue();
		}
	}

	[Fact]
	public void file_stream_for_missing_file()
	{
		//Act
		var path = Path.Combine(PathToImages, "missing-image.png");

		//Act + Assert
		GfxFileStream.OpenStream(path).Should().BeNull();

		var stream = new GfxFileStream(path);

		stream.Length.Should().Be(0);
		stream.IsValid.Should().BeFalse();
	}

	[Fact]
	public void memory_stream_can_be_duplicated()
	{
		//Act
		var stream = new GfxMemoryStream(new byte[] { 1, 2, 3, 4, 5 });
		//Act + Assert
		((int)stream.ReadByte()).Should().Be(1);
		((int)stream.ReadByte()).Should().Be(2);
		((int)stream.ReadByte()).Should().Be(3);

		var dupe = stream.Duplicate();
		dupe.Should().NotBeSameAs(stream);
		dupe.Should().BeOfType<GfxStreamImplementation>();
		((int)dupe.ReadByte()).Should().Be(1);
		((int)stream.ReadByte()).Should().Be(4);
		((int)dupe.ReadByte()).Should().Be(2);
		((int)stream.ReadByte()).Should().Be(5);
		((int)dupe.ReadByte()).Should().Be(3);
	}

	[Fact]
	public void memory_stream_can_be_forked()
	{
		//Act
		var stream = new GfxMemoryStream(new byte[] { 1, 2, 3, 4, 5 });
		//Act + Assert
		((int)stream.ReadByte()).Should().Be(1);
		((int)stream.ReadByte()).Should().Be(2);

		var dupe = stream.Fork();
		dupe.Should().NotBeSameAs(stream);
		dupe.Should().BeOfType<GfxStreamImplementation>();
		((int)dupe.ReadByte()).Should().Be(3);
		((int)stream.ReadByte()).Should().Be(3);
		((int)dupe.ReadByte()).Should().Be(4);
		((int)stream.ReadByte()).Should().Be(4);
	}

	[Fact]
	public void memory_stream_get_data_returns_backing_data()
	{
		//Arrange
		var bytes = new byte[] { 10, 20, 30, 40, 50 };
		using var data = GfxData.CreateCopy(bytes);
		using var stream = new GfxMemoryStream(data);

		//Act
		using var result = stream.GetData();

		//Assert
		result.Should().NotBeNull();
		((int)result.Size).Should().Be(bytes.Length);
		result.ToArray().Should().Equal(bytes);
	}

	[Fact]
	public void memory_stream_get_data_from_byte_array_returns_data()
	{
		//Arrange
		var bytes = new byte[] { 1, 2, 3 };
		using var stream = new GfxMemoryStream(bytes);

		//Act
		using var result = stream.GetData();

		//Assert
		result.Should().NotBeNull();
		((int)result.Size).Should().Be(bytes.Length);
		result.ToArray().Should().Equal(bytes);
	}

	[Fact]
	public void memory_stream_get_data_is_zero_copy()
	{
		//Arrange
		var bytes = new byte[] { 100, 200 };
		using var data = GfxData.CreateCopy(bytes);
		using var stream = new GfxMemoryStream(data);

		using var result1 = stream.GetData();
		//Act
		using var result2 = stream.GetData();

		//Assert
		result1.Should().NotBeNull();
		result2.Should().NotBeNull();
		result2.Data.Should().Be(result1.Data);
	}

	[Fact]
	public void empty_memory_stream_get_data_returns_empty_data()
	{
		//Arrange
		using var stream = new GfxMemoryStream();

		//Act
		using var result = stream.GetData();

		//Assert
		result.Should().NotBeNull();
		((int)result.Size).Should().Be(0);
	}

	[Fact]
	public void get_data_interop_round_trip()
	{
		//Arrange
		var bytes = new byte[] { 0xDE, 0xAD, 0xBE, 0xEF };
		using var data = GfxData.CreateCopy(bytes);
		using var stream = new GfxMemoryStream(data);

		//Act
		using var result = stream.GetData();

		//Assert
		result.Should().NotBeNull();
		result.ToArray().Should().Equal(bytes);
	}

	[Fact]
	public void managed_stream_get_data_returns_null()
	{
		//Arrange
		using var memoryStream = new MemoryStream(new byte[] { 1, 2, 3 });
		using var stream = new GfxManagedStream(memoryStream);

		//Act
		var result = stream.GetData();

		//Assert
		result.Should().BeNull();
	}

	[Fact]
	public void managed_stream_get_data_returns_null_for_non_seekable_stream()
	{
		//Arrange
		using var inner = new MemoryStream(new byte[] { 10, 20, 30 });
		using var nonSeekable = new NonSeekableReadOnlyStream(inner);
		using var stream = new GfxManagedStream(nonSeekable);

		//Act
		var result = stream.GetData();

		//Assert
		result.Should().BeNull();
	}

	[Fact]
	public void managed_stream_get_data_returns_null_even_after_read()
	{
		//Arrange
		using var memoryStream = new MemoryStream(new byte[] { 1, 2, 3, 4, 5 });
		using var stream = new GfxManagedStream(memoryStream);

		// read some data first, then ask for getData
		stream.ReadByte();
		stream.ReadByte();

		//Act
		var result = stream.GetData();

		//Assert
		result.Should().BeNull();
	}

	[Fact]
	public void get_data_returns_same_managed_object()
	{
		//Arrange
		var bytes = new byte[] { 10, 20, 30, 40 };
		using var data = GfxData.CreateCopy(bytes);
		using var stream = new GfxMemoryStream(data);

		//Act
		var result = stream.GetData();

		//Assert
		// GetOrAddObject finds the existing C# wrapper and returns it
		result.Should().BeSameAs(data);
	}

	[Fact]
	public void get_data_survives_stream_disposal()
	{
		//Arrange
		var bytes = new byte[] { 10, 20, 30, 40 };
		using var data = GfxData.CreateCopy(bytes);
		var stream = new GfxMemoryStream(data);

		//Act
		var result = stream.GetData();
		//Act + Assert
		result.Should().NotBeNull();

		// dispose stream — data survives because SkData is ref-counted
		stream.Dispose();

		((int)data.Size).Should().Be(bytes.Length);
		data.ToArray().Should().Equal(bytes);
	}

	[Fact]
	public void get_data_survives_native_created_stream_disposal()
	{
		//Arrange
		var bytes = new byte[] { 0xCA, 0xFE, 0xBA, 0xBE };

		// byte[] constructor: native side creates the SkData internally
		var stream = new GfxMemoryStream(bytes);

		//Act
		var result = stream.GetData();
		//Act + Assert
		result.Should().NotBeNull();

		// dispose the stream — result holds its own native ref
		stream.Dispose();

		// result survives because ref-counted SkData keeps it alive
		((int)result.Size).Should().Be(bytes.Length);
		result.ToArray().Should().Equal(bytes);

		result.Dispose();
	}

	// The process inherits handles, because its output is redirected. On other systems an open file can be deleted.
	[Theory]
	[InlineData("plain")]
	[InlineData("Šamaš-é")]
	public void file_is_not_open_in_a_process_that_was_started_meanwhile(string name)
	{
		//Arrange
		Assert.SkipUnless(OperatingSystem.IsWindows(), "Only Windows keeps a file that another process has open.");
		AndroidLayer.SkipOnWindows("the library of SkiaSharp lets a process that is started inherit its files.");
		var path = Path.Combine(Path.GetTempPath(), Path.GetRandomFileName() + name);
		Process process;

		//Act
		using (var stream = new GfxFileWStream(path))
		{
			stream.Write8(1);
			process = Process.Start(new ProcessStartInfo("ping", "-n 60 127.0.0.1") { RedirectStandardOutput = true, UseShellExecute = false });
		}

		//Assert
		using (process)
		{
			try
			{
				process.HasExited.Should().BeFalse();
				File.ReadAllBytes(path).Should().Equal(1);
				using (new FileStream(path, FileMode.Open, FileAccess.ReadWrite, FileShare.None)) { }
			}
			finally
			{
				process.Kill();
				process.WaitForExit();
				File.Delete(path);
			}
		}
	}
}
