using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using sk_string_t = System.IntPtr;

namespace CodeBrix.GraphicsCore.Skia; //was previously: SkiaSharp;

// sk_document_pdf_metadata_t
[StructLayout (LayoutKind.Sequential)]
internal unsafe partial struct GfxDocumentPdfMetadataInternal : IEquatable<GfxDocumentPdfMetadataInternal> {
	// public sk_string_t* fTitle
	public sk_string_t fTitle;

	// public sk_string_t* fAuthor
	public sk_string_t fAuthor;

	// public sk_string_t* fSubject
	public sk_string_t fSubject;

	// public sk_string_t* fKeywords
	public sk_string_t fKeywords;

	// public sk_string_t* fCreator
	public sk_string_t fCreator;

	// public sk_string_t* fProducer
	public sk_string_t fProducer;

	// public sk_document_pdf_datetime_t* fCreation
	public GfxTimeDateTimeInternal* fCreation;

	// public sk_document_pdf_datetime_t* fModified
	public GfxTimeDateTimeInternal* fModified;

	// public float fRasterDPI
	public Single fRasterDPI;

	// public bool fPDFA
	public Byte fPDFA;

	// public int fEncodingQuality
	public Int32 fEncodingQuality;

	public readonly bool Equals (GfxDocumentPdfMetadataInternal obj) =>
#pragma warning disable CS8909
		fTitle == obj.fTitle && fAuthor == obj.fAuthor && fSubject == obj.fSubject && fKeywords == obj.fKeywords && fCreator == obj.fCreator && fProducer == obj.fProducer && fCreation == obj.fCreation && fModified == obj.fModified && fRasterDPI == obj.fRasterDPI && fPDFA == obj.fPDFA && fEncodingQuality == obj.fEncodingQuality;
#pragma warning restore CS8909

	public readonly override bool Equals (object obj) =>
		obj is GfxDocumentPdfMetadataInternal f && Equals (f);

	public static bool operator == (GfxDocumentPdfMetadataInternal left, GfxDocumentPdfMetadataInternal right) =>
		left.Equals (right);

	public static bool operator != (GfxDocumentPdfMetadataInternal left, GfxDocumentPdfMetadataInternal right) =>
		!left.Equals (right);

	public readonly override int GetHashCode ()
	{
		var hash = new HashCode ();
		hash.Add (fTitle);
		hash.Add (fAuthor);
		hash.Add (fSubject);
		hash.Add (fKeywords);
		hash.Add (fCreator);
		hash.Add (fProducer);
		hash.Add (fCreation);
		hash.Add (fModified);
		hash.Add (fRasterDPI);
		hash.Add (fPDFA);
		hash.Add (fEncodingQuality);
		return hash.ToHashCode ();
	}

}
