using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CodeBrix.GraphicsCore.Skia;
using sk_canvas_t = System.IntPtr;
using sk_document_t = System.IntPtr;
using sk_wstream_t = System.IntPtr;

namespace CodeBrix.GraphicsCore.Desktop;

// Written by tools/native-layer/native_layer.py from SkiaApi_include_c_sk_document_h.generated.cs; do not edit.
internal sealed unsafe partial class DesktopSkiaApi
{
	internal override void sk_document_abort (sk_document_t document) =>
		Native.sk_document_abort (document);

	internal override sk_canvas_t sk_document_begin_page (sk_document_t document, Single width, Single height, GfxRect* content) =>
		Native.sk_document_begin_page (document, width, height, content);

	internal override void sk_document_close (sk_document_t document) =>
		Native.sk_document_close (document);

	internal override sk_document_t sk_document_create_pdf_from_stream (sk_wstream_t stream) =>
		Native.sk_document_create_pdf_from_stream (stream);

	internal override sk_document_t sk_document_create_pdf_from_stream_with_metadata (sk_wstream_t stream, GfxDocumentPdfMetadataInternal* metadata) =>
		Native.sk_document_create_pdf_from_stream_with_metadata (stream, metadata);

	internal override sk_document_t sk_document_create_xps_from_stream (sk_wstream_t stream, Single dpi) =>
		Native.sk_document_create_xps_from_stream (stream, dpi);

	internal override sk_document_t sk_document_create_xps_from_stream_with_options (sk_wstream_t stream, GfxDocumentXpsOptions* options) =>
		Native.sk_document_create_xps_from_stream_with_options (stream, options);

	internal override void sk_document_end_page (sk_document_t document) =>
		Native.sk_document_end_page (document);

	internal override void sk_document_unref (sk_document_t document) =>
		Native.sk_document_unref (document);

	internal static unsafe partial class Native
	{
		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_document_abort")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial void sk_document_abort (sk_document_t document);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_document_begin_page")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial sk_canvas_t sk_document_begin_page (sk_document_t document, Single width, Single height, GfxRect* content);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_document_close")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial void sk_document_close (sk_document_t document);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_document_create_pdf_from_stream")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial sk_document_t sk_document_create_pdf_from_stream (sk_wstream_t stream);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_document_create_pdf_from_stream_with_metadata")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial sk_document_t sk_document_create_pdf_from_stream_with_metadata (sk_wstream_t stream, GfxDocumentPdfMetadataInternal* metadata);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_document_create_xps_from_stream")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial sk_document_t sk_document_create_xps_from_stream (sk_wstream_t stream, Single dpi);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_document_create_xps_from_stream_with_options")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial sk_document_t sk_document_create_xps_from_stream_with_options (sk_wstream_t stream, GfxDocumentXpsOptions* options);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_document_end_page")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial void sk_document_end_page (sk_document_t document);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_document_unref")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial void sk_document_unref (sk_document_t document);
	}
}
