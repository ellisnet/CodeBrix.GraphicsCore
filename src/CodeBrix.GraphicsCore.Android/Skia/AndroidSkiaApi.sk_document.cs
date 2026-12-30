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

		static DateTime? Time (GfxTimeDateTimeInternal* time) =>
			time == null
				? null
				: TimeForSkiaSharp (new DateTime (time->fYear, time->fMonth, time->fDay, time->fHour, time->fMinute, time->fSecond, DateTimeKind.Utc).AddMinutes (-time->fTimeZoneMinutes));
	}

	// SkiaSharp writes the fields of the DateTime it gets, and beside them as the zone the difference between the hours of
	// ToLocalTime () and ToUniversalTime (). For a local time that is right while the local and the UTC date are the same,
	// in a zone of whole hours. Otherwise the same moment is given in another zone, one that this difference gives. What it
	// gives depends on the kind of the DateTime, so each kind is tried. Null when there is none: a wrong date is worse.
	internal static DateTime? TimeForSkiaSharp (DateTime utc)
	{
		DateTime local = utc.ToLocalTime ();
		if (TimeSpan.FromHours (Zone (local)) == TimeZoneInfo.Local.GetUtcOffset (utc)) return local;
		foreach (DateTimeKind kind in new[] { DateTimeKind.Unspecified, DateTimeKind.Utc, DateTimeKind.Local }) {
			for (int zone = 0; zone < 24; zone++) {
				if (Shifted (zone, kind) is DateTime east && Zone (east) == zone) return east;
				if (Shifted (-zone, kind) is DateTime west && Zone (west) == -zone) return west;
			}
		}
		return null;

		static int Zone (DateTime time) => time.ToLocalTime ().Hour - time.ToUniversalTime ().Hour;

		DateTime? Shifted (int hours, DateTimeKind kind) =>
			hours < 0 && utc.Ticks < TimeSpan.TicksPerDay * 2 || hours > 0 && DateTime.MaxValue.Ticks - utc.Ticks < TimeSpan.TicksPerDay * 2
				? null
				: DateTime.SpecifyKind (utc.AddHours (hours), kind);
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
