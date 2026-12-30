using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using CodeBrix.GraphicsCore.Skia;
using SilverAssertions;
using Xunit;

namespace CodeBrix.GraphicsCore.Android.Tests;

/// <summary>
/// Documents and pictures written to a file. SkiaSharp's file stream does not say whether the file is complete, so the
/// library writes the file itself. GfxFailedFileTests, which run here too, have the files that are full.
/// </summary>
[Collection(nameof(RunAloneCollection))]
public sealed class FileWStreamTests : IDisposable
{
    private readonly LineListener trace = new LineListener();
    private readonly string path = Path.Combine(Path.GetTempPath(), Path.GetRandomFileName());

    public FileWStreamTests() => Trace.Listeners.Add(trace);

    public void Dispose()
    {
        Trace.Listeners.Remove(trace);
        File.Delete(path);
    }

    [Fact]
    public void a_file_that_can_be_written_gives_no_error()
    {
        //Arrange
        using GfxPicture picture = Picture(200);
        long afterPicture;

        //Act
        using (GfxFileWStream stream = new GfxFileWStream(path))
        {
            picture.Serialize(stream);
            stream.Flush();
            afterPicture = new FileInfo(path).Length;
            using GfxDocument document = GfxDocument.CreatePdf(stream);
            document.BeginPage(100, 100).DrawPicture(picture);
            document.EndPage();
            document.Close();
        }

        using (GfxDocument document = GfxDocument.CreatePdf(path + ".pdf"))
        {
            document.BeginPage(100, 100).DrawPicture(picture);
            document.EndPage();
            document.Close();
        }

        string pdf = File.ReadAllText(path + ".pdf");
        File.Delete(path + ".pdf");

        //Assert
        afterPicture.Should().BeGreaterThan(10000);
        new FileInfo(path).Length.Should().BeGreaterThan(afterPicture);
        pdf.TrimEnd().Should().EndWith("%%EOF");
        trace.Lines.Should().BeEmpty();
    }

    [Fact]
    public void a_file_that_is_full_makes_the_call_throw()
    {
        //Arrange
        const string Full = "/dev/full";
        Assert.SkipUnless(File.Exists(Full), "This platform has no file that is always full.");
        using GfxPicture picture = Picture(500);
        using GfxFileWStream stream = new GfxFileWStream(Full);

        //Act
        Action serialize = () => picture.Serialize(stream);

        //Assert
        serialize.Should().ThrowExactly<IOException>().WithMessage($"*'{Full}'*");
    }

    // What a full disk leaves of a small file, which fails only when the end of it is written: a file that is too short.
    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void a_file_that_is_too_short_is_noticed(bool link)
    {
        //Arrange
        string name = link ? path + ".link" : path;
        if (link) MakeLink(name);
        GfxFileWStream stream = new GfxFileWStream(name);
        stream.Write(new byte[5000], 5000);
        stream.Flush();
        using (FileStream shorter = File.Open(path, FileMode.Open, FileAccess.Write, FileShare.ReadWrite)) shorter.SetLength(0);

        //Act
        stream.Dispose();

        //Assert
        trace.Lines.Should().ContainSingle().Which.Should().Contain(name).And.Contain("could not be written completely");
        File.Delete(name);
    }

    private void MakeLink(string name)
    {
        try
        {
            File.CreateSymbolicLink(name, path);
        }
        catch (IOException exception) when (OperatingSystem.IsWindows())
        {
            Assert.Skip("Windows lets this user make no symbolic links: " + exception.Message);
        }
    }

    private static GfxPicture Picture(int bitmaps)
    {
        using GfxPictureRecorder recorder = new GfxPictureRecorder();
        GfxCanvas canvas = recorder.BeginRecording(GfxRect.Create(100, 100));
        for (int index = 0; index < bitmaps; index++)
        {
            using GfxBitmap noise = new GfxBitmap(new GfxImageInfo(16, 16, GfxColorType.Rgba8888, GfxAlphaType.Opaque));
            new Random(index).NextBytes(noise.GetPixelSpan());
            canvas.DrawBitmap(noise, 0, 0, GfxSamplingOptions.Default);
        }

        return recorder.EndRecording();
    }

    private sealed class LineListener : TraceListener
    {
        public List<string> Lines { get; } = new List<string>();

        public override void Write(string message)
        {
        }

        public override void WriteLine(string message)
        {
            if (message.StartsWith("CodeBrix.GraphicsCore:")) Lines.Add(message);
        }
    }
}
