using System;
using System.ComponentModel;
using System.IO;

namespace CodeBrix.GraphicsCore.Skia; //was previously: SkiaSharp;

/// <summary>A high-level API for creating a document-based canvas.</summary>
/// <remarks><format type="text/markdown"><![CDATA[
/// ## Remarks
///
/// For each page, call <xref:CodeBrix.GraphicsCore.Skia.GfxDocument.BeginPage%2A> to get the
/// canvas, and then complete the page with a call to
/// <xref:CodeBrix.GraphicsCore.Skia.GfxDocument.EndPage%2A>. Finally, call
/// <xref:CodeBrix.GraphicsCore.Skia.GfxDocument.Close%2A> to complete the document.
/// ]]></format></remarks>
public unsafe class GfxDocument : GfxObject, IGfxReferenceCounted, IGfxSkipObjectRegistration
{
	/// <summary>Gets the default DPI for raster graphics.</summary>
	/// <remarks />
	public const float DefaultRasterDpi = 72.0f;

	// Deleting a document writes its end to the stream.
	private OutputStreamReference output;

	// Null for a stream in memory, and after the document was closed or aborted.
	private WriteFailureWatch failures;

	// The canvas of the open page of an XPS document. Skia deletes it when the page ends. The one of a PDF document lives as
	// long as the document and draws nothing between two pages.
	private GfxCanvas xpsPage;
	private bool isXps;

	internal GfxDocument (IntPtr handle, bool owns)
		: base (handle, owns)
	{
	}

	/// <summary>Releases the unmanaged resources used by the <see cref="T:CodeBrix.GraphicsCore.Skia.GfxDocument" /> and optionally releases the managed resources.</summary>
	/// <param name="disposing"><see langword="true" /> to release both managed and unmanaged resources; <see langword="false" /> to release only unmanaged resources.</param>
	/// <remarks>Always dispose the object before you release your last reference to the <see cref="T:CodeBrix.GraphicsCore.Skia.GfxDocument" />. Otherwise, the resources it is using will not be freed until the garbage collector calls the finalizer. The document is then finished only when the application still has the <see cref="T:CodeBrix.GraphicsCore.Skia.GfxWStream" /> it was created with; in every other case it is aborted, and what is in the stream is incomplete.</remarks>
	protected override void Dispose (bool disposing)
	{
		// A document nobody disposed, whose stream goes with it: the stream may be gone already, so nothing more must be
		// written. SkiaSharp writes, which crashes.
		var stream = output.GetUsable ();
		if (!disposing && OwnsHandle && Handle != IntPtr.Zero && stream == null)
			SkiaApi.sk_document_abort (Handle);

		base.Dispose (disposing);
		GC.KeepAlive (stream);
		output.Free ();

		// Not thrown: in a using block it could hide the exception that ended the block.
		failures?.ReportFailure ();
		failures = null;
	}

	/// <summary>Stops producing the document immediately.</summary>
	/// <remarks />
	public void Abort ()
	{
		SkiaApi.sk_document_abort (Handle);
		GC.KeepAlive (this);
		failures?.End ();
		failures = null;
	}

	/// <summary>Begins a new page for the document, returning the canvas that will draw into the page.</summary>
	/// <param name="width">The width of the page.</param>
	/// <param name="height">The height of the page.</param>
	/// <returns>Returns a canvas for the new page.</returns>
	/// <remarks>The document owns this canvas, and it will go out of scope when <see cref="M:CodeBrix.GraphicsCore.Skia.GfxDocument.EndPage" /> or <see cref="M:CodeBrix.GraphicsCore.Skia.GfxDocument.Close" /> is called, or the document is deleted.</remarks>
	public GfxCanvas BeginPage (float width, float height)
	{
		EndXpsPage ();
		var result = OwnedBy (GfxCanvas.GetObject (SkiaApi.sk_document_begin_page (Handle, width, height, null), false), this);
		if (isXps)
			xpsPage = result;
		GC.KeepAlive (this);
		return result;
	}

	/// <summary>Begins a new page for the document, returning the canvas that will draw into the page.</summary>
	/// <param name="width">The width of the page.</param>
	/// <param name="height">The height of the page.</param>
	/// <param name="content">The area for the page contents.</param>
	/// <returns>Returns a canvas for the new page.</returns>
	/// <remarks>The document owns this canvas, and it will go out of scope when <see cref="M:CodeBrix.GraphicsCore.Skia.GfxDocument.EndPage" /> or <see cref="M:CodeBrix.GraphicsCore.Skia.GfxDocument.Close" /> is called, or the document is deleted.</remarks>
	public GfxCanvas BeginPage (float width, float height, GfxRect content)
	{
		EndXpsPage ();
		var result = OwnedBy (GfxCanvas.GetObject (SkiaApi.sk_document_begin_page (Handle, width, height, &content), false), this);
		if (isXps)
			xpsPage = result;
		GC.KeepAlive (this);
		return result;
	}

	/// <summary>Completes the drawing for the current page created by <see cref="M:CodeBrix.GraphicsCore.Skia.GfxDocument.BeginPage(System.Single,System.Single)" />.</summary>
	/// <remarks />
	public void EndPage ()
	{
		EndXpsPage ();
		SkiaApi.sk_document_end_page (Handle);
		GC.KeepAlive (this);
	}

	/// <summary>Closes the current file or stream holding the document's contents.</summary>
	/// <remarks>Call it when you have to know whether the document was written. <see cref="M:CodeBrix.GraphicsCore.Skia.GfxNativeObject.Dispose" /> closes the document as well, but does not throw: it writes the failure to <see cref="T:System.Diagnostics.Trace" />.</remarks>
	/// <exception cref="T:System.IO.IOException">The file of the document could not be written completely, or a stream class of your own returned <see langword="false" /> from <see cref="M:CodeBrix.GraphicsCore.Skia.GfxAbstractManagedWStream.OnWrite(System.IntPtr,System.IntPtr)" />.</exception>
	/// <exception cref="T:System.Exception">The first exception that the .NET stream threw while the document was written, also in an earlier call such as <see cref="M:CodeBrix.GraphicsCore.Skia.GfxDocument.EndPage" />. The document is closed all the same, and what is in the stream is incomplete.</exception>
	public void Close ()
	{
		EndXpsPage ();
		SkiaApi.sk_document_close (Handle);
		GC.KeepAlive (this);
		var watch = failures;
		failures = null;
		watch?.ThrowFailure ();
	}

	// Before Skia deletes the canvas, so that using it throws and no n-way canvas draws to it.
	private void EndXpsPage ()
	{
		if (xpsPage == null)
			return;
		LeaveNWayCanvases ();
		xpsPage.DisposeInternal ();
		xpsPage = null;
	}

	// CreateXps

	/// <summary>Create a XPS-backed document, writing the results into a file.</summary>
	/// <param name="path">The path of the file to write to.</param>
	/// <returns>Returns the new XPS-backed document.</returns>
	/// <remarks />
	public static GfxDocument CreateXps (string path) =>
		CreateXps (path, DefaultRasterDpi);

	/// <summary>Create a XPS-backed document, writing the results into a stream.</summary>
	/// <param name="stream">The stream to write to.</param>
	/// <returns>Returns the new XPS-backed document.</returns>
	/// <remarks />
	public static GfxDocument CreateXps (Stream stream) =>
		CreateXps (stream, DefaultRasterDpi);

	/// <summary>Create a XPS-backed document, writing the results into a stream.</summary>
	/// <param name="stream">The stream to write to.</param>
	/// <returns>Returns the new XPS-backed document.</returns>
	/// <remarks />
	public static GfxDocument CreateXps (GfxWStream stream) =>
		CreateXps (stream, DefaultRasterDpi);

	/// <summary>Create a XPS-backed document, writing the results into a file.</summary>
	/// <param name="path">The path of the file to write to.</param>
	/// <param name="dpi">The DPI (pixels-per-inch) at which features without native XPS support will be rasterized.</param>
	/// <returns>Returns the new XPS-backed document.</returns>
	/// <remarks>XPS pages are sized in point units. 1 pt == 1/72 inch == 127/360 mm.</remarks>
	public static GfxDocument CreateXps (string path, float dpi)
	{
		if (path == null) {
			throw new ArgumentNullException (nameof (path));
		}

		var stream = GfxFileWStream.OpenStream (path);
		return OwnedFile (CreateXps (stream, dpi), stream);
	}

	/// <summary>Create a XPS-backed document, writing the results into a stream.</summary>
	/// <param name="stream">The stream to write to.</param>
	/// <param name="dpi">The DPI (pixels-per-inch) at which features without native XPS support will be rasterized.</param>
	/// <returns>Returns the new XPS-backed document.</returns>
	/// <remarks>XPS pages are sized in point units. 1 pt == 1/72 inch == 127/360 mm.</remarks>
	public static GfxDocument CreateXps (Stream stream, float dpi)
	{
		if (stream == null) {
			throw new ArgumentNullException (nameof (stream));
		}

		var managed = new GfxManagedWStream (stream);
		return Owned (CreateXps (managed, dpi), managed);
	}

	/// <summary>Create a XPS-backed document, writing the results into a stream.</summary>
	/// <param name="stream">The stream to write to.</param>
	/// <param name="dpi">The DPI (pixels-per-inch) at which features without native XPS support will be rasterized.</param>
	/// <returns>Returns the new XPS-backed document.</returns>
	/// <remarks>XPS pages are sized in point units. 1 pt == 1/72 inch == 127/360 mm.</remarks>
	public static GfxDocument CreateXps (GfxWStream stream, float dpi)
	{
		if (stream == null) {
			throw new ArgumentNullException (nameof (stream));
		}

		var failures = WriteFailureWatch.Start (stream);
		return Referenced (GetObject (SkiaApi.sk_document_create_xps_from_stream (stream.Handle, dpi), stream, failures, isXps: true), stream);
	}

	/// <summary>Creates an XPS document writer that writes to the specified file using the provided options.</summary>
	/// <param name="path">The file path to which the XPS document will be written.</param>
	/// <param name="options">The <see cref="T:CodeBrix.GraphicsCore.Skia.GfxDocumentXpsOptions" /> structure that specifies the options for creating the XPS document.</param>
	/// <returns>A new <see cref="T:CodeBrix.GraphicsCore.Skia.GfxDocument" /> for writing XPS content, or <see langword="null" /> if XPS is not supported on the current platform.</returns>
	/// <remarks></remarks>
	public static GfxDocument CreateXps (string path, GfxDocumentXpsOptions options)
	{
		if (path == null) {
			throw new ArgumentNullException (nameof (path));
		}

		var stream = GfxFileWStream.OpenStream (path);
		return OwnedFile (CreateXps (stream, options), stream);
	}

	/// <summary>Creates an XPS document writer that writes to the specified managed stream using the provided options.</summary>
	/// <param name="stream">The managed stream to which the XPS document will be written.</param>
	/// <param name="options">The <see cref="T:CodeBrix.GraphicsCore.Skia.GfxDocumentXpsOptions" /> structure that specifies the options for creating the XPS document.</param>
	/// <returns>A new <see cref="T:CodeBrix.GraphicsCore.Skia.GfxDocument" /> for writing XPS content, or <see langword="null" /> if XPS is not supported on the current platform.</returns>
	/// <remarks></remarks>
	public static GfxDocument CreateXps (Stream stream, GfxDocumentXpsOptions options)
	{
		if (stream == null) {
			throw new ArgumentNullException (nameof (stream));
		}

		var managed = new GfxManagedWStream (stream);
		return Owned (CreateXps (managed, options), managed);
	}

	/// <summary>Creates an XPS document writer that writes to the specified stream using the provided options.</summary>
	/// <param name="stream">The stream to which the XPS document will be written.</param>
	/// <param name="options">The <see cref="T:CodeBrix.GraphicsCore.Skia.GfxDocumentXpsOptions" /> structure that specifies the options for creating the XPS document.</param>
	/// <returns>A new <see cref="T:CodeBrix.GraphicsCore.Skia.GfxDocument" /> for writing XPS content, or <see langword="null" /> if XPS is not supported on the current platform.</returns>
	/// <remarks></remarks>
	public static GfxDocument CreateXps (GfxWStream stream, GfxDocumentXpsOptions options)
	{
		if (stream == null) {
			throw new ArgumentNullException (nameof (stream));
		}

		var failures = WriteFailureWatch.Start (stream);
		return Referenced (GetObject (SkiaApi.sk_document_create_xps_from_stream_with_options (stream.Handle, &options), stream, failures, isXps: true), stream);
	}

	// CreatePdf

	/// <summary>Create a PDF-backed document, writing the results into a file.</summary>
	/// <param name="path">The path of the file to write to.</param>
	/// <returns>Returns the new PDF-backed document.</returns>
	/// <remarks />
	public static GfxDocument CreatePdf (string path)
	{
		if (path == null) {
			throw new ArgumentNullException (nameof (path));
		}

		var stream = GfxFileWStream.OpenStream (path);
		return OwnedFile (CreatePdf (stream), stream);
	}

	/// <summary>Create a PDF-backed document, writing the results into a stream.</summary>
	/// <param name="stream">The stream to write to.</param>
	/// <returns>Returns the new PDF-backed document.</returns>
	/// <remarks />
	public static GfxDocument CreatePdf (Stream stream)
	{
		if (stream == null) {
			throw new ArgumentNullException (nameof (stream));
		}

		var managed = new GfxManagedWStream (stream);
		return Owned (CreatePdf (managed), managed);
	}

	/// <summary>Create a PDF-backed document, writing the results into a stream.</summary>
	/// <param name="stream">The stream to write to.</param>
	/// <returns>Returns the new PDF-backed document.</returns>
	/// <remarks />
	public static GfxDocument CreatePdf (GfxWStream stream)
	{
		if (stream == null) {
			throw new ArgumentNullException (nameof (stream));
		}

		var failures = WriteFailureWatch.Start (stream);
		return Referenced (GetObject (SkiaApi.sk_document_create_pdf_from_stream (stream.Handle), stream, failures), stream);
	}

	/// <summary>Create a PDF-backed document, writing the results into a file.</summary>
	/// <param name="path">The path of the file to write to.</param>
	/// <param name="dpi">The DPI (pixels-per-inch) at which features without native PDF support will be rasterized.</param>
	/// <returns>Returns the new PDF-backed document.</returns>
	/// <remarks>PDF pages are sized in point units. 1 pt == 1/72 inch == 127/360 mm.</remarks>
	public static GfxDocument CreatePdf (string path, float dpi) =>
		CreatePdf (path, new GfxDocumentPdfMetadata (dpi));

	/// <summary>Create a PDF-backed document, writing the results into a stream.</summary>
	/// <param name="stream">The stream to write to.</param>
	/// <param name="dpi">The DPI (pixels-per-inch) at which features without native PDF support will be rasterized.</param>
	/// <returns>Returns the new PDF-backed document.</returns>
	/// <remarks>PDF pages are sized in point units. 1 pt == 1/72 inch == 127/360 mm.</remarks>
	public static GfxDocument CreatePdf (Stream stream, float dpi) =>
		CreatePdf (stream, new GfxDocumentPdfMetadata (dpi));

	/// <summary>Create a PDF-backed document, writing the results into a stream.</summary>
	/// <param name="stream">The stream to write to.</param>
	/// <param name="dpi">The DPI (pixels-per-inch) at which features without native PDF support will be rasterized.</param>
	/// <returns>Returns the new PDF-backed document.</returns>
	/// <remarks>PDF pages are sized in point units. 1 pt == 1/72 inch == 127/360 mm.</remarks>
	public static GfxDocument CreatePdf (GfxWStream stream, float dpi) =>
		CreatePdf (stream, new GfxDocumentPdfMetadata (dpi));

	/// <summary>Create a PDF-backed document with the specified metadata, writing the results into a file.</summary>
	/// <param name="path">The path of the file to write to.</param>
	/// <param name="metadata">The document metadata to include.</param>
	/// <returns>Returns the new PDF-backed document.</returns>
	/// <remarks />
	public static GfxDocument CreatePdf (string path, GfxDocumentPdfMetadata metadata)
	{
		if (path == null) {
			throw new ArgumentNullException (nameof (path));
		}

		var stream = GfxFileWStream.OpenStream (path);
		return OwnedFile (CreatePdf (stream, metadata), stream);
	}

	/// <summary>Create a PDF-backed document with the specified metadata, writing the results into a stream.</summary>
	/// <param name="stream">The stream to write to.</param>
	/// <param name="metadata">The document metadata to include.</param>
	/// <returns>Returns the new PDF-backed document.</returns>
	/// <remarks />
	public static GfxDocument CreatePdf (Stream stream, GfxDocumentPdfMetadata metadata)
	{
		if (stream == null) {
			throw new ArgumentNullException (nameof (stream));
		}

		var managed = new GfxManagedWStream (stream);
		return Owned (CreatePdf (managed, metadata), managed);
	}

	/// <summary>Create a PDF-backed document, writing the results into a stream.</summary>
	/// <param name="stream">The stream to write to.</param>
	/// <param name="metadata">The document metadata to include.</param>
	/// <returns>Returns the new PDF-backed document.</returns>
	/// <remarks />
	public static GfxDocument CreatePdf (GfxWStream stream, GfxDocumentPdfMetadata metadata)
	{
		if (stream == null) {
			throw new ArgumentNullException (nameof (stream));
		}

		using var title = GfxString.Create (metadata.Title);
		using var author = GfxString.Create (metadata.Author);
		using var subject = GfxString.Create (metadata.Subject);
		using var keywords = GfxString.Create (metadata.Keywords);
		using var creator = GfxString.Create (metadata.Creator);
		using var producer = GfxString.Create (metadata.Producer);

		var cmetadata = new GfxDocumentPdfMetadataInternal {
			fTitle = title?.Handle ?? IntPtr.Zero,
			fAuthor = author?.Handle ?? IntPtr.Zero,
			fSubject = subject?.Handle ?? IntPtr.Zero,
			fKeywords = keywords?.Handle ?? IntPtr.Zero,
			fCreator = creator?.Handle ?? IntPtr.Zero,
			fProducer = producer?.Handle ?? IntPtr.Zero,
			fRasterDPI = metadata.RasterDpi,
			fPDFA = metadata.PdfA ? (byte)1 : (byte)0,
			fEncodingQuality = metadata.EncodingQuality,
		};

		GfxTimeDateTimeInternal creation;
		if (metadata.Creation != null) {
			creation = GfxTimeDateTimeInternal.Create (metadata.Creation.Value);
			cmetadata.fCreation = &creation;
		}
		GfxTimeDateTimeInternal modified;
		if (metadata.Modified != null) {
			modified = GfxTimeDateTimeInternal.Create (metadata.Modified.Value);
			cmetadata.fModified = &modified;
		}

		var failures = WriteFailureWatch.Start (stream);
		return Referenced (GetObject (SkiaApi.sk_document_create_pdf_from_stream_with_metadata (stream.Handle, &cmetadata), stream, failures), stream);
	}

	private static GfxDocument OwnedFile (GfxDocument document, GfxWStream file)
	{
		if (document != null)
			document.failures.ClosesFile = true;
		return Owned (document, file);
	}

	private static GfxDocument GetObject (IntPtr handle, GfxWStream stream, WriteFailureWatch failures, bool isXps = false)
	{
		if (handle != IntPtr.Zero)
			return new GfxDocument (handle, true) { output = new OutputStreamReference (stream), failures = failures, isXps = isXps };

		failures?.ReportFailure ();
		return null;
	}
}
