using System;
using sk_canvas_t = System.IntPtr;
using sk_document_t = System.IntPtr;
using sk_wstream_t = System.IntPtr;

namespace CodeBrix.GraphicsCore.Skia;

// Written by tools/native-layer/native_layer.py from SkiaApi_include_c_sk_document_h.generated.cs; do not edit.
internal abstract unsafe partial class NativeSkiaApi
{
	internal virtual void sk_document_abort (sk_document_t document) =>
		throw NativeBackend.NotSupported (nameof (sk_document_abort));

	internal virtual sk_canvas_t sk_document_begin_page (sk_document_t document, Single width, Single height, GfxRect* content) =>
		throw NativeBackend.NotSupported (nameof (sk_document_begin_page));

	internal virtual void sk_document_close (sk_document_t document) =>
		throw NativeBackend.NotSupported (nameof (sk_document_close));

	internal virtual sk_document_t sk_document_create_pdf_from_stream (sk_wstream_t stream) =>
		throw NativeBackend.NotSupported (nameof (sk_document_create_pdf_from_stream));

	internal virtual sk_document_t sk_document_create_pdf_from_stream_with_metadata (sk_wstream_t stream, GfxDocumentPdfMetadataInternal* metadata) =>
		throw NativeBackend.NotSupported (nameof (sk_document_create_pdf_from_stream_with_metadata));

	internal virtual sk_document_t sk_document_create_xps_from_stream (sk_wstream_t stream, Single dpi) =>
		throw NativeBackend.NotSupported (nameof (sk_document_create_xps_from_stream));

	internal virtual sk_document_t sk_document_create_xps_from_stream_with_options (sk_wstream_t stream, GfxDocumentXpsOptions* options) =>
		throw NativeBackend.NotSupported (nameof (sk_document_create_xps_from_stream_with_options));

	internal virtual void sk_document_end_page (sk_document_t document) =>
		throw NativeBackend.NotSupported (nameof (sk_document_end_page));

	internal virtual void sk_document_unref (sk_document_t document) =>
		throw NativeBackend.NotSupported (nameof (sk_document_unref));
}
