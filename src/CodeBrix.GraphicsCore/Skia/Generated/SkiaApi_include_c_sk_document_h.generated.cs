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
	[LibraryImport (SKIA, EntryPoint = "codebrix_sk_document_abort")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial void sk_document_abort (sk_document_t document);

	// sk_canvas_t* sk_document_begin_page(sk_document_t* document, float width, float height, const sk_rect_t* content)
	[LibraryImport (SKIA, EntryPoint = "codebrix_sk_document_begin_page")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial sk_canvas_t sk_document_begin_page (sk_document_t document, Single width, Single height, SKRect* content);

	// void sk_document_close(sk_document_t* document)
	[LibraryImport (SKIA, EntryPoint = "codebrix_sk_document_close")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial void sk_document_close (sk_document_t document);

	// sk_document_t* sk_document_create_pdf_from_stream(sk_wstream_t* stream)
	[LibraryImport (SKIA, EntryPoint = "codebrix_sk_document_create_pdf_from_stream")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial sk_document_t sk_document_create_pdf_from_stream (sk_wstream_t stream);

	// sk_document_t* sk_document_create_pdf_from_stream_with_metadata(sk_wstream_t* stream, const sk_document_pdf_metadata_t* metadata)
	[LibraryImport (SKIA, EntryPoint = "codebrix_sk_document_create_pdf_from_stream_with_metadata")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial sk_document_t sk_document_create_pdf_from_stream_with_metadata (sk_wstream_t stream, SKDocumentPdfMetadataInternal* metadata);

	// sk_document_t* sk_document_create_xps_from_stream(sk_wstream_t* stream, float dpi)
	[LibraryImport (SKIA, EntryPoint = "codebrix_sk_document_create_xps_from_stream")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial sk_document_t sk_document_create_xps_from_stream (sk_wstream_t stream, Single dpi);

	// sk_document_t* sk_document_create_xps_from_stream_with_options(sk_wstream_t* stream, const sk_document_xps_options_t* options)
	[LibraryImport (SKIA, EntryPoint = "codebrix_sk_document_create_xps_from_stream_with_options")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial sk_document_t sk_document_create_xps_from_stream_with_options (sk_wstream_t stream, SKDocumentXpsOptions* options);

	// void sk_document_end_page(sk_document_t* document)
	[LibraryImport (SKIA, EntryPoint = "codebrix_sk_document_end_page")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial void sk_document_end_page (sk_document_t document);

	// void sk_document_unref(sk_document_t* document)
	[LibraryImport (SKIA, EntryPoint = "codebrix_sk_document_unref")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial void sk_document_unref (sk_document_t document);

	#endregion

}
