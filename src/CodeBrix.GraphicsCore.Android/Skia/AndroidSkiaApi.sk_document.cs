using System;
using CodeBrix.GraphicsCore.Skia;
using S = SkiaSharp;

namespace CodeBrix.GraphicsCore.Android;

internal sealed unsafe partial class AndroidSkiaApi
{
	internal override IntPtr sk_document_create_pdf_from_stream_with_metadata (IntPtr stream, GfxDocumentPdfMetadataInternal* metadata)
	{
		S.SKDocumentPdfMetadata copy = new S.SKDocumentPdfMetadata {
			Title = Text (metadata->fTitle),
			Author = Text (metadata->fAuthor),
			Subject = Text (metadata->fSubject),
			Keywords = Text (metadata->fKeywords),
			Creator = Text (metadata->fCreator),
			Producer = Text (metadata->fProducer),
			Creation = Time (metadata->fCreation),
			Modified = Time (metadata->fModified),
			RasterDpi = metadata->fRasterDPI,
			PdfA = metadata->fPDFA != 0,
			EncodingQuality = metadata->fEncodingQuality,
		};
		return HandleTable.Own (S.SKDocument.CreatePdf (WStream (stream), copy));

		static string Text (IntPtr handle) => HandleTable.Get<NativeText> (handle)?.ToString ();

		// The same moment as a local time. SkiaSharp takes the difference of the local and the UTC hour for the zone, which
		// is right for a local time while both are on the same day; for a time in UTC it is wrong in every other zone.
		static DateTime? Time (GfxTimeDateTimeInternal* time)
		{
			if (time == null) return null;
			DateTime utc = new DateTime (time->fYear, time->fMonth, time->fDay, time->fHour, time->fMinute, time->fSecond, DateTimeKind.Utc);
			return utc.AddMinutes (-time->fTimeZoneMinutes).ToLocalTime ();
		}
	}

	internal override IntPtr sk_document_create_xps_from_stream (IntPtr stream, float dpi) =>
		HandleTable.Own (S.SKDocument.CreateXps (WStream (stream), dpi));

	internal override IntPtr sk_document_create_xps_from_stream_with_options (IntPtr stream, GfxDocumentXpsOptions* options) =>
		HandleTable.Own (S.SKDocument.CreateXps (WStream (stream), *(S.SKDocumentXpsOptions*)options));

	internal override IntPtr sk_document_create_pdf_from_stream (IntPtr stream) =>
		HandleTable.Own (S.SKDocument.CreatePdf (WStream (stream)));

	internal override IntPtr sk_document_begin_page (IntPtr document, float width, float height, GfxRect* content) =>
		HandleTable.Lend (content == null ? Document (document).BeginPage (width, height) : Document (document).BeginPage (width, height, *(S.SKRect*)content), document);

	internal override void sk_document_end_page (IntPtr document) =>
		Document (document).EndPage ();

	internal override void sk_document_close (IntPtr document) =>
		Document (document).Close ();

	internal override void sk_document_abort (IntPtr document) =>
		Document (document).Abort ();

	internal override void sk_document_unref (IntPtr document) =>
		HandleTable.Release (document);
}
