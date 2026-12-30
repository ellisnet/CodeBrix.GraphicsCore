using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using sk_canvas_t = System.IntPtr;
using sk_document_t = System.IntPtr;
using sk_wstream_t = System.IntPtr;

namespace CodeBrix.GraphicsCore.Skia; //was previously: SkiaSharp;

internal unsafe partial class SkiaApi
{
	#region sk_document.h

	// void sk_document_abort(sk_document_t* document)
	internal static void sk_document_abort (sk_document_t document) =>
		Backend.sk_document_abort (NativeHandle.Live (document, "GfxDocument"));

	// sk_canvas_t* sk_document_begin_page(sk_document_t* document, float width, float height, const sk_rect_t* content)
	internal static sk_canvas_t sk_document_begin_page (sk_document_t document, Single width, Single height, GfxRect* content) =>
		Backend.sk_document_begin_page (NativeHandle.Live (document, "GfxDocument"), width, height, content);

	// void sk_document_close(sk_document_t* document)
	internal static void sk_document_close (sk_document_t document) =>
		Backend.sk_document_close (NativeHandle.Live (document, "GfxDocument"));

	// sk_document_t* sk_document_create_pdf_from_stream(sk_wstream_t* stream)
	internal static sk_document_t sk_document_create_pdf_from_stream (sk_wstream_t stream) =>
		Backend.sk_document_create_pdf_from_stream (stream);

	// sk_document_t* sk_document_create_pdf_from_stream_with_metadata(sk_wstream_t* stream, const sk_document_pdf_metadata_t* metadata)
	internal static sk_document_t sk_document_create_pdf_from_stream_with_metadata (sk_wstream_t stream, GfxDocumentPdfMetadataInternal* metadata) =>
		Backend.sk_document_create_pdf_from_stream_with_metadata (stream, metadata);

	// sk_document_t* sk_document_create_xps_from_stream(sk_wstream_t* stream, float dpi)
	internal static sk_document_t sk_document_create_xps_from_stream (sk_wstream_t stream, Single dpi) =>
		Backend.sk_document_create_xps_from_stream (stream, dpi);

	// sk_document_t* sk_document_create_xps_from_stream_with_options(sk_wstream_t* stream, const sk_document_xps_options_t* options)
	internal static sk_document_t sk_document_create_xps_from_stream_with_options (sk_wstream_t stream, GfxDocumentXpsOptions* options) =>
		Backend.sk_document_create_xps_from_stream_with_options (stream, options);

	// void sk_document_end_page(sk_document_t* document)
	internal static void sk_document_end_page (sk_document_t document) =>
		Backend.sk_document_end_page (NativeHandle.Live (document, "GfxDocument"));

	// void sk_document_unref(sk_document_t* document)
	internal static void sk_document_unref (sk_document_t document) =>
		Backend.sk_document_unref (document);

	#endregion

}
