using System;
using System.ComponentModel;
using System.IO;

namespace CodeBrix.GraphicsCore.Skia; //was previously: SkiaSharp;

// TODO: keep in mind GfxBitmap may be going away (according to Google)
// TODO: `ComputeIsOpaque` may be useful
// TODO: `GenerationID` may be useful
// TODO: `GetAddr` and `GetPixel` are confusing

/// <summary>The <see cref="T:CodeBrix.GraphicsCore.Skia.GfxBitmap" /> specifies a raster bitmap.</summary>
/// <remarks><para>A bitmap has an integer width and height, and a format (color type), and a pointer to the actual pixels. Bitmaps can be drawn into a <see cref="T:CodeBrix.GraphicsCore.Skia.GfxCanvas" />, but they are also used to specify the target of a <see cref="T:CodeBrix.GraphicsCore.Skia.GfxCanvas" />' drawing operations.</para><para>A <see cref="T:CodeBrix.GraphicsCore.Skia.GfxBitmap" /> exposes <see cref="M:CodeBrix.GraphicsCore.Skia.GfxBitmap.GetPixels" />, which lets a caller write its pixels. To retrieve a pointer to the raw image data of the bitmap, call the <see cref="M:CodeBrix.GraphicsCore.Skia.GfxBitmap.GetPixels" /> method to get a pointer to the image data. The raw data is laid out in the format configured at the time that the bitmap was created.</para></remarks>
public unsafe class GfxBitmap : GfxObject, IGfxSkipObjectRegistration
{
	private const string UnsupportedColorTypeMessage = "Setting the ColorTable is only supported for bitmaps with ColorTypes of Index8.";
	private const string UnableToAllocatePixelsMessage = "Unable to allocate pixels for the bitmap.";

	internal GfxBitmap (IntPtr handle, bool owns)
		: base (handle, owns)
	{
	}

	/// <summary>Initializes a new instance of the <see cref="T:CodeBrix.GraphicsCore.Skia.GfxBitmap" /> class with zero width and height, and no pixels. Its color type is set to <see cref="F:CodeBrix.GraphicsCore.Skia.GfxColorType.Unknown" />.</summary>
	/// <remarks>This constructor does not allocate a backing store for the bitmap.</remarks>
	public GfxBitmap ()
		: this (SkiaApi.sk_bitmap_new (), true)
	{
		if (Handle == IntPtr.Zero) {
			throw new InvalidOperationException ("Unable to create a new GfxBitmap instance.");
		}
	}

	/// <summary>Creates a bitmap with the given width, height and opacity with color type set to <see cref="F:CodeBrix.GraphicsCore.Skia.GfxImageInfo.PlatformColorType" /></summary>
	/// <param name="width">The desired width in pixels.</param>
	/// <param name="height">The desired height in pixels.</param>
	/// <param name="isOpaque">If true, sets the <see cref="T:CodeBrix.GraphicsCore.Skia.GfxAlphaType" /> to <see cref="F:CodeBrix.GraphicsCore.Skia.GfxAlphaType.Opaque" />, otherwise it sets it to <see cref="F:CodeBrix.GraphicsCore.Skia.GfxAlphaType.Premul" />.</param>
	/// <remarks>This constructor might throw an exception if it is not possible to create a bitmap with the specified configuration (for example, the image info requires a color table, and there is no color table).</remarks>
	public GfxBitmap (int width, int height, bool isOpaque = false)
		: this (width, height, GfxImageInfo.PlatformColorType, isOpaque ? GfxAlphaType.Opaque : GfxAlphaType.Premul)
	{
	}

	/// <summary>Creates a bitmap with the given width, height, color type and alpha type.</summary>
	/// <param name="width">The desired width in pixels.</param>
	/// <param name="height">The desired height in pixels.</param>
	/// <param name="colorType">The desired <see cref="T:CodeBrix.GraphicsCore.Skia.GfxColorType" />.</param>
	/// <param name="alphaType">The desired <see cref="T:CodeBrix.GraphicsCore.Skia.GfxAlphaType" />.</param>
	/// <remarks>This constructor might throw an exception if it is not possible to create a bitmap with the specified configuration (for example, the image info requires a color table, and there is no color table).</remarks>
	public GfxBitmap (int width, int height, GfxColorType colorType, GfxAlphaType alphaType)
		: this (new GfxImageInfo (width, height, colorType, alphaType))
	{
	}

	/// <summary>Initializes a new instance of the <see cref="T:CodeBrix.GraphicsCore.Skia.GfxBitmap" /> class with the specified dimensions and format.</summary>
	/// <param name="width">The width of the bitmap in pixels.</param>
	/// <param name="height">The height of the bitmap in pixels.</param>
	/// <param name="colorType">The color type for the bitmap.</param>
	/// <param name="alphaType">The alpha type for the bitmap.</param>
	/// <param name="colorspace">The colorspace for the bitmap.</param>
	/// <remarks />
	public GfxBitmap (int width, int height, GfxColorType colorType, GfxAlphaType alphaType, GfxColorSpace colorspace)
		: this (new GfxImageInfo (width, height, colorType, alphaType, colorspace))
	{
	}

	/// <summary>Initializes a new instance of the <see cref="T:CodeBrix.GraphicsCore.Skia.GfxBitmap" /> class with the specified image format.</summary>
	/// <param name="info">The description of the desired image format.</param>
	/// <remarks>This constructor might throw an exception if it is not possible to create a bitmap with the specified configuration (for example, the image info requires a color table, and there is no color table).</remarks>
	public GfxBitmap (GfxImageInfo info)
		: this (info, info.RowBytes)
	{
	}

	/// <summary>Constructor that configures the bitmap based on an <see cref="T:CodeBrix.GraphicsCore.Skia.GfxImageInfo" /> specification, and the specified number of bytes per row (the stride size)</summary>
	/// <param name="info">The description of the desired image format.</param>
	/// <param name="rowBytes">The number of bytes per row.</param>
	/// <remarks>This constructor might throw an exception if it is not possible to create a bitmap with the specified configuration (for example, the image info requires a color table, and there is no color table).</remarks>
	public GfxBitmap (GfxImageInfo info, int rowBytes)
		: this ()
	{
		if (!TryAllocPixels (info, rowBytes)) {
			throw new Exception (UnableToAllocatePixelsMessage);
		}
	}

	/// <summary>Initializes a new instance of the <see cref="T:CodeBrix.GraphicsCore.Skia.GfxBitmap" /> class with the specified image format and allocation flags.</summary>
	/// <param name="info">The description of the desired image format.</param>
	/// <param name="flags">The additional flags.</param>
	/// <remarks>This constructor might throw an exception if it is not possible to create a bitmap with the specified configuration (for example, the image info requires a color table, and there is no color table).</remarks>
	public GfxBitmap (GfxImageInfo info, GfxBitmapAllocFlags flags)
		: this ()
	{
		if (!TryAllocPixels (info, flags)) {
			throw new Exception (UnableToAllocatePixelsMessage);
		}
	}

	/// <summary>Releases the unmanaged resources used by the <see cref="T:CodeBrix.GraphicsCore.Skia.GfxBitmap" /> and optionally releases the managed resources.</summary>
	/// <param name="disposing"><see langword="true" /> to release both managed and unmanaged resources; <see langword="false" /> to release only unmanaged resources.</param>
	/// <remarks>Always dispose the object before you release your last reference to the <see cref="T:CodeBrix.GraphicsCore.Skia.GfxBitmap" />. Otherwise, the resources it is using will not be freed until the garbage collector calls the finalizer.</remarks>
	protected override void Dispose (bool disposing) =>
		base.Dispose (disposing);

	/// <summary>Implemented by derived <see cref="T:CodeBrix.GraphicsCore.Skia.GfxObject" /> types to destroy any native objects.</summary>
	/// <remarks />
	protected override void DisposeNative () =>
		SkiaApi.sk_bitmap_destructor (Handle);

	// TryAllocPixels

	/// <summary>Allocates the memory for the bitmap using the specified image information.</summary>
	/// <param name="info">The image information describing the pixels.</param>
	/// <returns><see langword="true" /> if the allocation was successful; otherwise, <see langword="false" />.</returns>
	/// <remarks />
	public bool TryAllocPixels (GfxImageInfo info)
	{
		return TryAllocPixels (info, info.RowBytes);
	}

	/// <summary>Allocates the memory for the bitmap using the specified image information.</summary>
	/// <param name="info">The image information describing the pixels.</param>
	/// <param name="rowBytes">The stride of the pixels being allocated.</param>
	/// <returns><see langword="true" /> if the allocation was successful; otherwise, <see langword="false" />.</returns>
	/// <remarks />
	public bool TryAllocPixels (GfxImageInfo info, int rowBytes)
	{
		var cinfo = GfxImageInfoNative.FromManaged (ref info);
		var result = SkiaApi.sk_bitmap_try_alloc_pixels (Handle, &cinfo, (IntPtr)rowBytes);
		GC.KeepAlive (this);
		return result;
	}

	/// <summary>Allocates the memory for the bitmap using the specified image information.</summary>
	/// <param name="info">The image information describing the pixels.</param>
	/// <param name="flags">The additional flags.</param>
	/// <returns><see langword="true" /> if the allocation was successful; otherwise, <see langword="false" />.</returns>
	/// <remarks />
	public bool TryAllocPixels (GfxImageInfo info, GfxBitmapAllocFlags flags)
	{
		var cinfo = GfxImageInfoNative.FromManaged (ref info);
		var result = SkiaApi.sk_bitmap_try_alloc_pixels_with_flags (Handle, &cinfo, (uint)flags);
		GC.KeepAlive (this);
		return result;
	}

	// Reset

	/// <summary>Reset the bitmap to its initial state.</summary>
	/// <remarks>The result is a bitmap with zero width and height, and no pixels. Its color type is set to <see cref="F:CodeBrix.GraphicsCore.Skia.GfxColorType.Unknown" />. If we are a (shared) owner of the pixels, that ownership is decremented.</remarks>
	public void Reset ()
	{
		SkiaApi.sk_bitmap_reset (Handle);
		GC.KeepAlive (this);
	}

	// SetImmutable

	/// <summary>Marks the bitmap as immutable.</summary>
	/// <remarks>Marks this bitmap as immutable, meaning that the contents of its pixels will not change for the lifetime of the bitmap and of the underlying pixelref. This state can be set, but it cannot be cleared once it is set. This state propagates to all other bitmaps that share the same pixelref.</remarks>
	public void SetImmutable ()
	{
		SkiaApi.sk_bitmap_set_immutable (Handle);
		GC.KeepAlive (this);
	}

	// Erase

	/// <summary>Fill the entire bitmap with the specified color.</summary>
	/// <param name="color">The color to fill.</param>
	/// <remarks>If the bitmap's color type does not support alpha (e.g. 565) then the alpha of the color is ignored (treated as opaque). If the color type only supports alpha (e.g. A1 or A8) then the color's R, G, B components are ignored.</remarks>
	public void Erase (GfxColor color)
	{
		SkiaApi.sk_bitmap_erase (Handle, (uint)color);
		GC.KeepAlive (this);
	}

	/// <summary>Fill the specified area of this bitmap with the specified color.</summary>
	/// <param name="color">The color to fill.</param>
	/// <param name="rect">The area to fill.</param>
	/// <remarks>If the bitmap's color type does not support alpha (e.g. 565) then the alpha of the color is ignored (treated as opaque). If the color type only supports alpha (e.g. A1 or A8) then the color's R, G, B components are ignored.</remarks>
	public void Erase (GfxColor color, GfxRectI rect)
	{
		SkiaApi.sk_bitmap_erase_rect (Handle, (uint)color, &rect);
		GC.KeepAlive (this);
	}

	// GetAddress

	/// <summary>Gets a pointer to the pixel at the specified coordinates.</summary>
	/// <param name="x">The x-coordinate.</param>
	/// <param name="y">The y-coordinate.</param>
	/// <returns>A pointer to the pixel data.</returns>
	/// <remarks />
	public IntPtr GetAddress (int x, int y)
	{
		var result = (IntPtr)SkiaApi.sk_bitmap_get_addr (Handle, x, y);
		GC.KeepAlive (this);
		return result;
	}

	// Pixels (color)

	/// <summary>Returns the color for the pixel at the specified location.</summary>
	/// <param name="x">The x-cordinate.</param>
	/// <param name="y">The y-cordinate.</param>
	/// <returns>Alpha only color types return black with the appropriate alpha set. The value is undefined for <see cref="F:CodeBrix.GraphicsCore.Skia.GfxColorType.Unknown" />, if the coordinates are out of bounds, or if the bitmap does not have any pixels.</returns>
	/// <remarks>In most cases this will require unpremultiplying the color.</remarks>
	public GfxColor GetPixel (int x, int y)
	{
		var result = SkiaApi.sk_bitmap_get_pixel_color (Handle, x, y);
		GC.KeepAlive (this);
		return result;
	}

	/// <summary>Sets the color of the pixel at a specified location.</summary>
	/// <param name="x">The x-coordinate.</param>
	/// <param name="y">The y-coordinate.</param>
	/// <param name="color">The color to set.</param>
	/// <remarks>This method will set the color of the pixel on the bitmap to the specified <paramref name="color" /> performing any necessary color conversions to the format of the bitmap.</remarks>
	public void SetPixel (int x, int y, GfxColor color)
	{
		var info = Info;
		if (x < 0 || x >= info.Width)
			throw new ArgumentOutOfRangeException (nameof (x));
		if (y < 0 || y >= info.Height)
			throw new ArgumentOutOfRangeException (nameof (y));

		using var canvas = new GfxCanvas (this);
		canvas.DrawPoint (x, y, color);
	}

	// Copy

	/// <summary><see langword="true" /> if this bitmap's pixels can be converted into the requested color type, such that <see cref="M:CodeBrix.GraphicsCore.Skia.GfxBitmap.Copy" /> or <see cref="M:CodeBrix.GraphicsCore.Skia.GfxBitmap.CopyTo(CodeBrix.GraphicsCore.Skia.GfxBitmap)" /> could succeed.</summary>
	/// <param name="colorType">The color type to check with.</param>
	/// <returns><see langword="true" /> if this bitmap's pixels can be converted into the requested color type.</returns>
	/// <remarks />
	public bool CanCopyTo (GfxColorType colorType)
	{
		// TODO: optimize as this does more work that we really want

		if (colorType == GfxColorType.Unknown)
			return false;

		using var bmp = new GfxBitmap ();

		var info = Info
			.WithColorType (colorType)
			.WithSize (1, 1);
		return bmp.TryAllocPixels (info);
	}

	/// <summary>Copies the contents of the bitmap and returns the copy.</summary>
	/// <returns>The copy of the bitmap, or <see langword="null" /> on error.</returns>
	/// <remarks />
	public GfxBitmap Copy ()
	{
		return Copy (ColorType);
	}

	/// <summary>Copies the contents of the bitmap with the specified color type and returns the copy.</summary>
	/// <param name="colorType">The color type to use for the copy of the bitmap.</param>
	/// <returns>The copy of the bitmap, or <see langword="null" /> on error.</returns>
	/// <remarks />
	public GfxBitmap Copy (GfxColorType colorType)
	{
		var destination = new GfxBitmap ();
		if (!CopyTo (destination, colorType)) {
			destination.Dispose ();
			destination = null;
		}
		return destination;
	}

	/// <summary>Copies the contents of the bitmap into the specified bitmap.</summary>
	/// <param name="destination">The bitmap to received the copied contents.</param>
	/// <returns><see langword="true" /> if the copy was made.</returns>
	/// <remarks />
	public bool CopyTo (GfxBitmap destination)
	{
		if (destination == null) {
			throw new ArgumentNullException (nameof (destination));
		}
		return CopyTo (destination, ColorType);
	}

	/// <summary>Copies the contents of the bitmap into the specified bitmap.</summary>
	/// <param name="destination">The bitmap to received the copied contents.</param>
	/// <param name="colorType">The color type to use for the copy of the bitmap.</param>
	/// <returns><see langword="true" /> if the copy was made.</returns>
	/// <remarks />
	public bool CopyTo (GfxBitmap destination, GfxColorType colorType)
	{
		if (destination == null)
			throw new ArgumentNullException (nameof (destination));

		if (colorType == GfxColorType.Unknown)
			return false;

		using var srcPixmap = PeekPixels ();
		if (srcPixmap == null)
			return false;

		using var temp = new GfxBitmap ();

		var dstInfo = srcPixmap.Info.WithColorType (colorType);
		if (!temp.TryAllocPixels (dstInfo))
			return false;

		using var canvas = new GfxCanvas (temp);

		using var paint = new GfxPaint {
			Shader = ToShader (),
			BlendMode = GfxBlendMode.Src
		};

		canvas.DrawPaint (paint);

		destination.Swap (temp);
		return true;
	}

	// ExtractSubset

	/// <summary>Retrieve a subset of this bitmap.</summary>
	/// <param name="destination">The bitmap that will be set to a subset of this bitmap.</param>
	/// <param name="subset">The rectangle of pixels in this bitmap that the destination will reference.</param>
	/// <returns><see langword="true" /> if the subset was retrieved, false otherwise.</returns>
	/// <remarks>If possible, the retrieved bitmap will share the pixel memory, and just point into a subset of it. However, if the color type does not support this, a local copy will be made and associated with the destination bitmap.</remarks>
	public bool ExtractSubset (GfxBitmap destination, GfxRectI subset)
	{
		if (destination == null) {
			throw new ArgumentNullException (nameof (destination));
		}
		var result = SkiaApi.sk_bitmap_extract_subset (Handle, destination.Handle, &subset);
		GC.KeepAlive (this);
		GC.KeepAlive (destination);
		return result;
	}

	// ExtractAlpha

	/// <summary>Retrieve the alpha layer of this bitmap.</summary>
	/// <param name="destination">The bitmap to be filled with alpha layer.</param>
	/// <returns><see langword="true" /> if the alpha layer was retrieved, false otherwise.</returns>
	/// <remarks />
	public bool ExtractAlpha (GfxBitmap destination)
	{
		return ExtractAlpha (destination, null, out var offset);
	}

	/// <summary>Retrieve the alpha layer of this bitmap.</summary>
	/// <param name="destination">The bitmap to be filled with alpha layer.</param>
	/// <param name="offset">The top-left coordinate to position the retrieved bitmap so that it visually lines up with the original.</param>
	/// <returns><see langword="true" /> if the alpha layer was retrieved, false otherwise.</returns>
	/// <remarks />
	public bool ExtractAlpha (GfxBitmap destination, out GfxPointI offset)
	{
		return ExtractAlpha (destination, null, out offset);
	}

	/// <summary>Retrieve the alpha layer of this bitmap after applying the specified paint.</summary>
	/// <param name="destination">The bitmap to be filled with alpha layer.</param>
	/// <param name="paint">The paint to draw with.</param>
	/// <returns><see langword="true" /> if the alpha layer was retrieved, false otherwise.</returns>
	/// <remarks />
	public bool ExtractAlpha (GfxBitmap destination, GfxPaint paint)
	{
		return ExtractAlpha (destination, paint, out var offset);
	}

	/// <summary>Retrieve the alpha layer of this bitmap after applying the specified paint.</summary>
	/// <param name="destination">The bitmap to be filled with alpha layer.</param>
	/// <param name="paint">The paint to draw with.</param>
	/// <param name="offset">The top-left coordinate to position the retrieved bitmap so that it visually lines up with the original.</param>
	/// <returns><see langword="true" /> if the alpha layer was retrieved, false otherwise.</returns>
	/// <remarks />
	public bool ExtractAlpha (GfxBitmap destination, GfxPaint paint, out GfxPointI offset)
	{
		if (destination == null) {
			throw new ArgumentNullException (nameof (destination));
		}
		fixed (GfxPointI* o = &offset) {
			var result = SkiaApi.sk_bitmap_extract_alpha (Handle, destination.Handle, paint == null ? IntPtr.Zero : paint.Handle, o);
			GC.KeepAlive (this);
			GC.KeepAlive (destination);
			GC.KeepAlive (paint);
			return result;
		}
	}

	// properties

	/// <summary>Gets a value indicating whether or not the bitmap is valid enough to be drawn.</summary>
	/// <value><see langword="true" /> if the bitmap is valid enough to be drawn; otherwise, <see langword="false" />.</value>
	/// <remarks />
	public bool ReadyToDraw {
		get {
			var result = SkiaApi.sk_bitmap_ready_to_draw (Handle);
			GC.KeepAlive (this);
			return result;
		}
	}

	/// <summary>Gets an instance of <see cref="T:CodeBrix.GraphicsCore.Skia.GfxImageInfo" /> with all the properties of the bitmap.</summary>
	/// <value>The <see cref="T:CodeBrix.GraphicsCore.Skia.GfxImageInfo" /> with all the properties of the bitmap.</value>
	/// <remarks />
	public GfxImageInfo Info {
		get {
			GfxImageInfoNative cinfo;
			SkiaApi.sk_bitmap_get_info (Handle, &cinfo);
			GC.KeepAlive (this);
			return GfxImageInfoNative.ToManaged (ref cinfo);
		}
	}

	/// <summary>Gets the width of the bitmap.</summary>
	/// <value>The width of the bitmap.</value>
	/// <remarks />
	public int Width {
		get { return Info.Width; }
	}

	/// <summary>Gets the height of the bitmap.</summary>
	/// <value>The height of the bitmap.</value>
	/// <remarks />
	public int Height {
		get { return Info.Height; }
	}

	/// <summary>Gets the color type of the bitmap.</summary>
	/// <value>One of the enumeration values that specifies the color type of the bitmap.</value>
	/// <remarks />
	public GfxColorType ColorType {
		get { return Info.ColorType; }
	}

	/// <summary>Gets the configured <see cref="T:CodeBrix.GraphicsCore.Skia.GfxAlphaType" /> for the bitmap.</summary>
	/// <value>The configured <see cref="T:CodeBrix.GraphicsCore.Skia.GfxAlphaType" />.</value>
	/// <remarks>This determines the kind of encoding used for the alpha channel, opaque, premultiplied or unpremultiplied.</remarks>
	public GfxAlphaType AlphaType {
		get { return Info.AlphaType; }
	}

	/// <summary>Gets the color space of the bitmap.</summary>
	/// <value>The color space of the bitmap, or <see langword="null" /> if none is set.</value>
	/// <remarks />
	public GfxColorSpace ColorSpace {
		get { return Info.ColorSpace; }
	}

	/// <summary>Gets the number of bytes used per pixel.</summary>
	/// <value>The number of bytes used per pixel.</value>
	/// <remarks>This is calculated from the <see cref="P:CodeBrix.GraphicsCore.Skia.GfxBitmap.ColorType" />. If the color type is <see cref="F:CodeBrix.GraphicsCore.Skia.GfxColorType.Unknown" />, then the value will be 0.</remarks>
	public int BytesPerPixel {
		get { return Info.BytesPerPixel; }
	}

	/// <summary>The number of bytes per row.</summary>
	/// <value>The number of bytes per row.</value>
	/// <remarks>The same as <see cref="P:CodeBrix.GraphicsCore.Skia.GfxImageInfo.RowBytes" />.</remarks>
	public int RowBytes {
		get {
			var result = (int)SkiaApi.sk_bitmap_get_row_bytes (Handle);
			GC.KeepAlive (this);
			return result;
		}
	}

	/// <summary>Gets the byte size of the pixels, based on the <see cref="P:CodeBrix.GraphicsCore.Skia.GfxBitmap.Height" /> and <see cref="P:CodeBrix.GraphicsCore.Skia.GfxBitmap.RowBytes" />.</summary>
	/// <value>The byte size of the pixels.</value>
	/// <remarks>Note: this truncates the result to 32-bits.</remarks>
	public int ByteCount {
		get {
			var result = (int)SkiaApi.sk_bitmap_get_byte_count (Handle);
			GC.KeepAlive (this);
			return result;
		}
	}

	// *Pixels*

	/// <summary>Returns the address of the pixels for this bitmap.</summary>
	/// <returns>Returns a pointer to the region that contains the pixel data for this bitmap. This might return <see langword="IntPtr.Zero" /> if there is no pixel buffer associated with this bitmap.</returns>
	/// <remarks />
	public IntPtr GetPixels () =>
		GetPixels (out _);

	/// <summary>Returns a span that wraps the pixel data.</summary>
	/// <returns>Returns the span.</returns>
	/// <remarks>This span is only valid as long as the bitmap is valid</remarks>
	public Span<byte> GetPixelSpan () =>
		new Span<byte> ((void*)GetPixels (out var length), checked((int)length));

	/// <summary>Gets a span starting at the specified pixel coordinates.</summary>
	/// <param name="x">The x-coordinate.</param>
	/// <param name="y">The y-coordinate.</param>
	/// <returns>A span of pixel data starting at the specified coordinates.</returns>
	/// <remarks />
	public Span<byte> GetPixelSpan (int x, int y)
	{
		var info = Info;
		if (info.IsEmpty || info.BytesPerPixel <= 0)
			return GetPixelSpan ();

		if (x < 0 || x >= info.Width)
			throw new ArgumentOutOfRangeException (nameof (x));
		if (y < 0 || y >= info.Height)
			throw new ArgumentOutOfRangeException (nameof (y));

		return GetPixelSpan ().Slice (info.GetPixelBytesOffset (x, y, RowBytes));
	}

	/// <summary>Returns the address of the pixels for this bitmap.</summary>
	/// <param name="length">The length of the pixel buffer of the bitmap.</param>
	/// <returns>Returns a pointer to the region that contains the pixel data for this bitmap. This might return <see langword="IntPtr.Zero" /> if there is no pixel buffer associated with this bitmap.</returns>
	/// <remarks />
	public IntPtr GetPixels (out IntPtr length)
	{
		fixed (IntPtr* l = &length) {
			var result = (IntPtr)SkiaApi.sk_bitmap_get_pixels (Handle, l);
			GC.KeepAlive (this);
			return result;
		}
	}

	/// <summary>Replaces the current pixel address for the bitmap.</summary>
	/// <param name="pixels">The new pixel address.</param>
	/// <remarks />
	public void SetPixels (IntPtr pixels)
	{
		SkiaApi.sk_bitmap_set_pixels (Handle, (void*)pixels);
		GC.KeepAlive (this);
	}

	// more properties

	/// <summary>Gets a copy of all the pixel data as a byte array.</summary>
	/// <value>The pixel data.</value>
	/// <remarks />
	public byte[] Bytes {
		get {
			var array = GetPixelSpan ().ToArray ();
			GC.KeepAlive (this);
			return array;
		}
	}

	/// <summary>Gets or sets all the pixels as an array of colors.</summary>
	/// <value>The array of colors.</value>
	/// <remarks />
	public GfxColor[] Pixels {
		get {
			var info = Info;
			var pixels = new GfxColor[checked(info.Width * info.Height)];
			fixed (GfxColor* p = pixels) {
				SkiaApi.sk_bitmap_get_pixel_colors (Handle, (uint*)p);
				GC.KeepAlive (this);
			}
			return pixels;
		}
		set {
			if (value == null)
				throw new ArgumentNullException (nameof (value));

			var info = Info;
			var expected = (long)info.Width * info.Height;
			if (expected != value.Length)
				throw new ArgumentException ($"The number of pixels must equal Width x Height, or {expected}.", nameof (value));

			fixed (GfxColor* v = value) {
				var tempInfo = new GfxImageInfo (info.Width, info.Height, GfxColorType.Bgra8888, GfxAlphaType.Unpremul);
				using var temp = new GfxBitmap ();
				temp.InstallPixels (tempInfo, (IntPtr)v);

				using var shader = temp.ToShader ();

				using var canvas = new GfxCanvas (this);
				using var paint = new GfxPaint {
					Shader = shader,
					BlendMode = GfxBlendMode.Src
				};
				canvas.DrawPaint (paint);
			}
		}
	}

	/// <summary>Gets a value indicating whether the bitmap has empty dimensions.</summary>
	/// <value><see langword="true" /> if the bitmap has empty dimensions; otherwise, <see langword="false" />.</value>
	/// <remarks>In most cases, <see cref="P:CodeBrix.GraphicsCore.Skia.GfxBitmap.DrawsNothing" /> will return the desired result as it checks <see cref="P:CodeBrix.GraphicsCore.Skia.GfxBitmap.IsNull" /> as well.</remarks>
	public bool IsEmpty {
		get { return Info.IsEmpty; }
	}

	/// <summary>Gets a value indicating whether the bitmap has any pixelref.</summary>
	/// <value><see langword="true" /> if the bitmap has any pixelref; otherwise, <see langword="false" />.</value>
	/// <remarks>This can return true even if the dimensions of the bitmap are not empty. In most cases, <see cref="P:CodeBrix.GraphicsCore.Skia.GfxBitmap.DrawsNothing" /> will return the desired result as it checks <see cref="P:CodeBrix.GraphicsCore.Skia.GfxBitmap.IsEmpty" /> as well.</remarks>
	public bool IsNull {
		get {
			var result = SkiaApi.sk_bitmap_is_null (Handle);
			GC.KeepAlive (this);
			return result;
		}
	}

	/// <summary>Gets a value indicating whether drawing this bitmap has any effect.</summary>
	/// <value><see langword="true" /> if drawing this bitmap has any effect; otherwise, <see langword="false" />.</value>
	/// <remarks />
	public bool DrawsNothing {
		get { return IsEmpty || IsNull; }
	}

	/// <summary>Indicates if the bitmap contents are immutable.</summary>
	/// <value>Returns <see langword="true" /> if it is immutable, <see langword="false" /> otherwise.</value>
	/// <remarks>Immutability means that the contents of its pixels will not change for the lifetime of the bitmap.</remarks>
	public bool IsImmutable {
		get {
			var result = SkiaApi.sk_bitmap_is_immutable (Handle);
			GC.KeepAlive (this);
			return result;
		}
	}

	// DecodeBounds

	/// <summary>Decode the bitmap information using the specified stream.</summary>
	/// <param name="stream">The stream to decode.</param>
	/// <returns>The decoded bitmap information, or <see cref="F:CodeBrix.GraphicsCore.Skia.GfxImageInfo.Empty" /> if there was an error.</returns>
	/// <remarks />
	public static GfxImageInfo DecodeBounds (Stream stream)
	{
		if (stream == null) {
			throw new ArgumentNullException (nameof (stream));
		}
		using (var codec = GfxCodec.Create (stream)) {
			return codec?.Info ?? GfxImageInfo.Empty;
		}
	}

	/// <summary>Decode the bitmap information using the specified stream.</summary>
	/// <param name="stream">The stream to decode.</param>
	/// <returns>The decoded bitmap information, or <see cref="F:CodeBrix.GraphicsCore.Skia.GfxImageInfo.Empty" /> if there was an error.</returns>
	/// <remarks />
	public static GfxImageInfo DecodeBounds (GfxStream stream)
	{
		if (stream == null) {
			throw new ArgumentNullException (nameof (stream));
		}
		using (var codec = GfxCodec.Create (stream)) {
			return codec?.Info ?? GfxImageInfo.Empty;
		}
	}

	/// <summary>Decode the bitmap information using the specified data.</summary>
	/// <param name="data">The data to decode.</param>
	/// <returns>The decoded bitmap information, or <see cref="F:CodeBrix.GraphicsCore.Skia.GfxImageInfo.Empty" /> if there was an error.</returns>
	/// <remarks />
	public static GfxImageInfo DecodeBounds (GfxData data)
	{
		if (data == null) {
			throw new ArgumentNullException (nameof (data));
		}
		using (var codec = GfxCodec.Create (data)) {
			return codec?.Info ?? GfxImageInfo.Empty;
		}
	}

	/// <summary>Decode the bitmap information for the specified filename.</summary>
	/// <param name="filename">The filename of the bitmap to decode.</param>
	/// <returns>The decoded bitmap information, or <see cref="F:CodeBrix.GraphicsCore.Skia.GfxImageInfo.Empty" /> if there was an error.</returns>
	/// <remarks />
	public static GfxImageInfo DecodeBounds (string filename)
	{
		if (filename == null) {
			throw new ArgumentNullException (nameof (filename));
		}
		using (var codec = GfxCodec.Create (filename)) {
			return codec?.Info ?? GfxImageInfo.Empty;
		}
	}

	/// <summary>Decode the bitmap information using the specified byte buffer.</summary>
	/// <param name="buffer">The byte buffer to decode.</param>
	/// <returns>The decoded bitmap information, or <see cref="F:CodeBrix.GraphicsCore.Skia.GfxImageInfo.Empty" /> if there was an error.</returns>
	/// <remarks />
	public static GfxImageInfo DecodeBounds (byte[] buffer) =>
		DecodeBounds (buffer.AsSpan ());

	/// <summary>Returns the image information without fully decoding the data.</summary>
	/// <param name="buffer">The encoded image data.</param>
	/// <returns>The image information, or <see cref="F:CodeBrix.GraphicsCore.Skia.GfxImageInfo.Empty" /> on error.</returns>
	/// <remarks />
	public static GfxImageInfo DecodeBounds (ReadOnlySpan<byte> buffer)
	{
		fixed (byte* b = buffer) {
			using var skdata = GfxData.Create ((IntPtr)b, buffer.Length);
			using var codec = GfxCodec.Create (skdata);
			return codec?.Info ?? GfxImageInfo.Empty;
		}
	}

	// Decode

	/// <summary>Decode a bitmap using the specified codec.</summary>
	/// <param name="codec">The codec to decode.</param>
	/// <returns>The decoded bitmap, or <see langword="null" /> on error.</returns>
	/// <remarks />
	public static GfxBitmap Decode (GfxCodec codec)
	{
		if (codec == null) {
			throw new ArgumentNullException (nameof (codec));
		}
		var info = codec.Info;
		if (info.AlphaType == GfxAlphaType.Unpremul) {
			info.AlphaType = GfxAlphaType.Premul;
		}
		return Decode (codec, info);
	}

	/// <summary>Decode a bitmap using the specified codec and destination image information.</summary>
	/// <param name="codec">The codec to decode.</param>
	/// <param name="bitmapInfo">The destination image information.</param>
	/// <returns>The decoded bitmap, or <see langword="null" /> on error.</returns>
	/// <remarks />
	public static GfxBitmap Decode (GfxCodec codec, GfxImageInfo bitmapInfo)
	{
		if (codec == null) {
			throw new ArgumentNullException (nameof (codec));
		}

		var bitmap = new GfxBitmap (bitmapInfo);
		var result = codec.GetPixels (bitmapInfo, bitmap.GetPixels (out var length));
		if (result != GfxCodecResult.Success && result != GfxCodecResult.IncompleteInput) {
			bitmap.Dispose ();
			bitmap = null;
		}
		return bitmap;
	}

	/// <summary>Decode a bitmap using the specified stream and destination image information.</summary>
	/// <param name="stream">The stream to decode.</param>
	/// <returns>The decoded bitmap, or <see langword="null" /> on error.</returns>
	/// <remarks />
	public static GfxBitmap Decode (Stream stream)
	{
		if (stream == null) {
			throw new ArgumentNullException (nameof (stream));
		}
		using (var codec = GfxCodec.Create (stream)) {
			if (codec == null) {
				return null;
			}
			return Decode (codec);
		}
	}

	/// <summary>Decode a bitmap using the specified stream and destination image information.</summary>
	/// <param name="stream">The stream to decode.</param>
	/// <param name="bitmapInfo">The destination image information.</param>
	/// <returns>The decoded bitmap, or <see langword="null" /> on error.</returns>
	/// <remarks />
	public static GfxBitmap Decode (Stream stream, GfxImageInfo bitmapInfo)
	{
		if (stream == null) {
			throw new ArgumentNullException (nameof (stream));
		}
		using (var codec = GfxCodec.Create (stream)) {
			if (codec == null) {
				return null;
			}
			return Decode (codec, bitmapInfo);
		}
	}

	/// <summary>Decode a bitmap using the specified stream.</summary>
	/// <param name="stream">The stream to decode.</param>
	/// <returns>The decoded bitmap, or <see langword="null" /> on error.</returns>
	/// <remarks />
	public static GfxBitmap Decode (GfxStream stream)
	{
		if (stream == null) {
			throw new ArgumentNullException (nameof (stream));
		}
		using (var codec = GfxCodec.Create (stream)) {
			if (codec == null) {
				return null;
			}
			return Decode (codec);
		}
	}

	/// <summary>Decode a bitmap using the specified stream and destination image information.</summary>
	/// <param name="stream">The stream to decode.</param>
	/// <param name="bitmapInfo">The destination image information.</param>
	/// <returns>The decoded bitmap, or <see langword="null" /> on error.</returns>
	/// <remarks />
	public static GfxBitmap Decode (GfxStream stream, GfxImageInfo bitmapInfo)
	{
		if (stream == null) {
			throw new ArgumentNullException (nameof (stream));
		}
		using (var codec = GfxCodec.Create (stream)) {
			if (codec == null) {
				return null;
			}
			return Decode (codec, bitmapInfo);
		}
	}

	/// <summary>Decode a bitmap using the specified data.</summary>
	/// <param name="data">The data to decode.</param>
	/// <returns>The decoded bitmap, or <see langword="null" /> on error.</returns>
	/// <remarks />
	public static GfxBitmap Decode (GfxData data)
	{
		if (data == null) {
			throw new ArgumentNullException (nameof (data));
		}
		using (var codec = GfxCodec.Create (data)) {
			if (codec == null) {
				return null;
			}
			return Decode (codec);
		}
	}

	/// <summary>Decode a bitmap using the specified data and destination image information.</summary>
	/// <param name="data">The data to decode.</param>
	/// <param name="bitmapInfo">The destination image information.</param>
	/// <returns>The decoded bitmap, or <see langword="null" /> on error.</returns>
	/// <remarks />
	public static GfxBitmap Decode (GfxData data, GfxImageInfo bitmapInfo)
	{
		if (data == null) {
			throw new ArgumentNullException (nameof (data));
		}
		using (var codec = GfxCodec.Create (data)) {
			if (codec == null) {
				return null;
			}
			return Decode (codec, bitmapInfo);
		}
	}

	/// <summary>Decode a bitmap for the specified filename.</summary>
	/// <param name="filename">The filename of the bitmap to decode.</param>
	/// <returns>The decoded bitmap, or <see langword="null" /> on error.</returns>
	/// <remarks />
	public static GfxBitmap Decode (string filename)
	{
		if (filename == null) {
			throw new ArgumentNullException (nameof (filename));
		}
		using (var codec = GfxCodec.Create (filename)) {
			if (codec == null) {
				return null;
			}
			return Decode (codec);
		}
	}

	/// <summary>Decode a bitmap for the specified filename and destination image information.</summary>
	/// <param name="filename">The filename of the bitmap to decode.</param>
	/// <param name="bitmapInfo">The destination image information.</param>
	/// <returns>The decoded bitmap, or <see langword="null" /> on error.</returns>
	/// <remarks />
	public static GfxBitmap Decode (string filename, GfxImageInfo bitmapInfo)
	{
		if (filename == null) {
			throw new ArgumentNullException (nameof (filename));
		}
		using (var codec = GfxCodec.Create (filename)) {
			if (codec == null) {
				return null;
			}
			return Decode (codec, bitmapInfo);
		}
	}

	/// <summary>Decode a bitmap using the specified byte buffer.</summary>
	/// <param name="buffer">The byte buffer to decode.</param>
	/// <returns>The decoded bitmap, or <see langword="null" /> on error.</returns>
	/// <remarks />
	public static GfxBitmap Decode (byte[] buffer) =>
		Decode (buffer.AsSpan ());

	/// <summary>Decode a bitmap using the specified byte buffer and destination image information.</summary>
	/// <param name="buffer">The byte buffer to decode.</param>
	/// <param name="bitmapInfo">The destination image information.</param>
	/// <returns>The decoded bitmap, or <see langword="null" /> on error.</returns>
	/// <remarks />
	public static GfxBitmap Decode (byte[] buffer, GfxImageInfo bitmapInfo) =>
		Decode (buffer.AsSpan (), bitmapInfo);

	/// <summary>Decodes a bitmap from the specified encoded data.</summary>
	/// <param name="buffer">The encoded image data.</param>
	/// <returns>The decoded bitmap, or <see langword="null" /> on error.</returns>
	/// <remarks />
	public static GfxBitmap Decode (ReadOnlySpan<byte> buffer)
	{
		fixed (byte* b = buffer) {
			using var skdata = GfxData.Create ((IntPtr)b, buffer.Length);
			using var codec = GfxCodec.Create (skdata);
			return Decode (codec);
		}
	}

	/// <summary>Decodes a bitmap from the specified encoded data into the desired format.</summary>
	/// <param name="buffer">The encoded image data.</param>
	/// <param name="bitmapInfo">The desired image information for decoding.</param>
	/// <returns>The decoded bitmap, or <see langword="null" /> on error.</returns>
	/// <remarks />
	public static GfxBitmap Decode (ReadOnlySpan<byte> buffer, GfxImageInfo bitmapInfo)
	{
		fixed (byte* b = buffer) {
			using var skdata = GfxData.Create ((IntPtr)b, buffer.Length);
			using var codec = GfxCodec.Create (skdata);
			return Decode (codec, bitmapInfo);
		}
	}

	// InstallPixels

	/// <summary>Installs the specified pixels into the bitmap.</summary>
	/// <param name="info">The image information describing the pixels.</param>
	/// <param name="pixels">The pixels to install.</param>
	/// <returns><see langword="true" /> on success, or <see langword="false" /> on failure. If there was an error, the bitmap will be set to empty.</returns>
	/// <remarks />
	public bool InstallPixels (GfxImageInfo info, IntPtr pixels)
	{
		return InstallPixels (info, pixels, info.RowBytes, null, null);
	}

	/// <summary>Installs the specified pixels into the bitmap.</summary>
	/// <param name="info">The image information describing the pixels.</param>
	/// <param name="pixels">The pixels to install.</param>
	/// <param name="rowBytes">The stride of the pixels being installed.</param>
	/// <returns><see langword="true" /> on success, or <see langword="false" /> on failure. If there was an error, the bitmap will be set to empty.</returns>
	/// <remarks />
	public bool InstallPixels (GfxImageInfo info, IntPtr pixels, int rowBytes)
	{
		return InstallPixels (info, pixels, rowBytes, null, null);
	}

	/// <summary>Installs the specified pixels into the bitmap.</summary>
	/// <param name="info">The image information describing the pixels.</param>
	/// <param name="pixels">The pixels to install.</param>
	/// <param name="rowBytes">The stride of the pixels being installed.</param>
	/// <param name="releaseProc">The delegate to invoke when the pixels are no longer referenced.</param>
	/// <returns><see langword="true" /> on success, or <see langword="false" /> on failure. If there was an error, the bitmap will be set to empty.</returns>
	/// <remarks />
	public bool InstallPixels (GfxImageInfo info, IntPtr pixels, int rowBytes, GfxBitmapReleaseDelegate releaseProc)
	{
		return InstallPixels (info, pixels, rowBytes, releaseProc, null);
	}

	/// <summary>Installs the specified pixels into the bitmap.</summary>
	/// <param name="info">The image information describing the pixels.</param>
	/// <param name="pixels">The pixels to install.</param>
	/// <param name="rowBytes">The stride of the pixels being installed.</param>
	/// <param name="releaseProc">The delegate to invoke when the pixels are no longer referenced.</param>
	/// <param name="context">The user data to use when invoking the delegate.</param>
	/// <returns><see langword="true" /> on success, or <see langword="false" /> on failure. If there was an error, the bitmap will be set to empty.</returns>
	/// <remarks />
	public bool InstallPixels (GfxImageInfo info, IntPtr pixels, int rowBytes, GfxBitmapReleaseDelegate releaseProc, object context)
	{
		var cinfo = GfxImageInfoNative.FromManaged (ref info);
		var del = releaseProc != null && context != null
			? new GfxBitmapReleaseDelegate ((addr, _) => releaseProc (addr, context))
			: releaseProc;
		DelegateProxies.Create (del, out _, out var ctx);
		var proxy = del is not null ? DelegateProxies.GfxBitmapReleaseProxy : null;
		var result = SkiaApi.sk_bitmap_install_pixels (Handle, &cinfo, (void*)pixels, (IntPtr)rowBytes, proxy, (void*)ctx);
		GC.KeepAlive (this);
		return result;
	}

	/// <summary>Installs the specified pixels into the bitmap.</summary>
	/// <param name="pixmap">The pixels to install.</param>
	/// <returns><see langword="true" /> on success, or <see langword="false" /> on failure. If there was an error, the bitmap will be set to empty.</returns>
	/// <remarks>The pixels are not copied. When they belong to another bitmap, a surface or an image (the pixmap comes from its <c>PeekPixels</c>), that object is kept from being collected for as long as the pixels are used; disposing it still frees them. Pixels at an address of the application are the application's: nothing here keeps them.</remarks>
	public bool InstallPixels (GfxPixmap pixmap)
	{
		// Skia calls the delegate when the last bitmap, canvas, image or shader with these pixels is deleted, and also when
		// it does not take them. SkiaSharp does not keep the source.
		var source = pixmap.pixelSource;
		if (source != null && source != this)
			return InstallPixels (pixmap.Info, pixmap.GetPixels (), pixmap.RowBytes, (_, _) => GC.KeepAlive (source));

		var result = SkiaApi.sk_bitmap_install_pixels_with_pixmap (Handle, pixmap.Handle);
		GC.KeepAlive (this);
		GC.KeepAlive (pixmap);
		return result;
	}

	// NotifyPixelsChanged

	/// <summary>Indicates to consumers of the bitmap that the pixel data has changed.</summary>
	/// <remarks />
	public void NotifyPixelsChanged ()
	{
		SkiaApi.sk_bitmap_notify_pixels_changed (Handle);
		GC.KeepAlive (this);
	}

	// PeekPixels

	/// <summary>Returns the pixels if they are available without having to lock the bitmap.</summary>
	/// <returns>Returns the pixels if they are available, otherwise <see langword="null" />.</returns>
	/// <remarks>If the pixels are available without locking, then the pixmap is only valid until the bitmap changes in any way, in which case the pixmap becomes invalid.</remarks>
	public GfxPixmap PeekPixels ()
	{
		GfxPixmap pixmap = new GfxPixmap ();
		var result = PeekPixels (pixmap);
		if (result) {
			return pixmap;
		} else {
			pixmap.Dispose ();
			return null;
		}
	}

	/// <summary>Returns the pixmap of the bitmap.</summary>
	/// <param name="pixmap">The pixmap to receive the pixel information.</param>
	/// <returns>Returns <see langword="true" /> on success, or <see langword="false" /> if the bitmap does not have access to pixel data.</returns>
	/// <remarks />
	public bool PeekPixels (GfxPixmap pixmap)
	{
		if (pixmap == null) {
			throw new ArgumentNullException (nameof (pixmap));
		}
		var result = SkiaApi.sk_bitmap_peek_pixels (Handle, pixmap.Handle);
		GC.KeepAlive (this);
		GC.KeepAlive (pixmap);
		if (result)
			pixmap.pixelSource = this;
		return result;
	}

	// Resize

	/// <summary>Resizes the bitmap to the specified size using the sampling options.</summary>
	/// <param name="info">The destination image information.</param>
	/// <param name="sampling">The sampling options for resizing.</param>
	/// <returns>The resized bitmap, or <see langword="null" /> on error.</returns>
	/// <remarks />
	public GfxBitmap Resize (GfxImageInfo info, GfxSamplingOptions sampling)
	{
		if (info.IsEmpty)
			return null;

		var dst = new GfxBitmap (info);
		if (ScalePixels (dst, sampling)) {
			return dst;
		} else {
			dst.Dispose ();
			return null;
		}
	}

	/// <summary>Resizes the bitmap to the specified size using the sampling options.</summary>
	/// <param name="size">The destination size.</param>
	/// <param name="sampling">The sampling options for resizing.</param>
	/// <returns>The resized bitmap, or <see langword="null" /> on error.</returns>
	/// <remarks />
	public GfxBitmap Resize (GfxSizeI size, GfxSamplingOptions sampling) =>
		Resize (Info.WithSize (size), sampling);

	// ScalePixels

	/// <summary>Scales the pixels to the destination using the sampling options.</summary>
	/// <param name="destination">The destination bitmap.</param>
	/// <param name="sampling">The sampling options for resizing.</param>
	/// <returns>Returns <see langword="true" /> on success.</returns>
	/// <remarks />
	public bool ScalePixels (GfxBitmap destination, GfxSamplingOptions sampling)
	{
		if (destination == null) {
			throw new ArgumentNullException (nameof (destination));
		}

		using (var dstPix = destination.PeekPixels ()) {
			return ScalePixels (dstPix, sampling);
		}
	}

	/// <summary>Scales the pixels to the destination using the sampling options.</summary>
	/// <param name="destination">The destination pixmap.</param>
	/// <param name="sampling">The sampling options for resizing.</param>
	/// <returns>Returns <see langword="true" /> on success.</returns>
	/// <remarks />
	public bool ScalePixels (GfxPixmap destination, GfxSamplingOptions sampling)
	{
		if (destination == null) {
			throw new ArgumentNullException (nameof (destination));
		}

		using (var srcPix = PeekPixels ()) {
			return srcPix.ScalePixels (destination, sampling);
		}
	}

	// From/ToImage

	/// <summary>Creates a new bitmap from a copy of the pixel data in the specified image.</summary>
	/// <param name="image">The image to use to create a bitmap.</param>
	/// <returns>Returns a new instance of <see cref="T:CodeBrix.GraphicsCore.Skia.GfxBitmap" />, or <see langword="null" /> if the bitmap could not be created.</returns>
	/// <remarks />
	public static GfxBitmap FromImage (GfxImage image)
	{
		if (image == null) {
			throw new ArgumentNullException (nameof (image));
		}

		var info = new GfxImageInfo (image.Width, image.Height, GfxImageInfo.PlatformColorType, image.AlphaType);
		var bmp = new GfxBitmap (info);
		if (!image.ReadPixels (info, bmp.GetPixels (), info.RowBytes, 0, 0)) {
			bmp.Dispose ();
			bmp = null;
		}
		return bmp;
	}

	// Encode

	/// <summary>Encodes the bitmap using the specified format and quality.</summary>
	/// <param name="format">The file format used to encode the image.</param>
	/// <param name="quality">The quality level to use for the image. Quality range from 0-100. Higher values correspond to improved visual quality, but less compression.</param>
	/// <returns>The encoded data, or <see langword="null" /> on error.</returns>
	/// <remarks />
	public GfxData Encode (GfxEncodedImageFormat format, int quality)
	{
		using var pixmap = PeekPixels ();
		return pixmap?.Encode (format, quality);
	}

	/// <summary>Encodes the bitmap to the stream using the specified format.</summary>
	/// <param name="dst">The stream to write the encoded image to.</param>
	/// <param name="format">The file format used to encode the image.</param>
	/// <param name="quality">The quality level to use for the image. Quality range from 0-100. Higher values correspond to improved visual quality, but less compression.</param>
	/// <returns>Returns <see langword="true" /> on success.</returns>
	/// <remarks />
	public bool Encode (Stream dst, GfxEncodedImageFormat format, int quality)
	{
		using var wrapped = new GfxManagedWStream (dst);
		return Encode (wrapped, format, quality);
	}

	/// <summary>Encodes the image using the specified format.</summary>
	/// <param name="dst">The stream to write the encoded image to.</param>
	/// <param name="format">The file format used to encode the image.</param>
	/// <param name="quality">The quality level to use for the image. Quality range from 0-100. Higher values correspond to improved visual quality, but less compression.</param>
	/// <returns>Returns <see langword="true" /> on success, or <see langword="false" /> if there was an error.</returns>
	/// <remarks />
	public bool Encode (GfxWStream dst, GfxEncodedImageFormat format, int quality)
	{
		if (dst == null)
			throw new ArgumentNullException (nameof (dst));

		using var pixmap = PeekPixels ();
		return pixmap?.Encode (dst, format, quality) ?? false;
	}

	// Swap

	private void Swap (GfxBitmap other)
	{
		SkiaApi.sk_bitmap_swap (Handle, other.Handle);
		GC.KeepAlive (this);
		GC.KeepAlive (other);
	}

	// ToShader

	/// <summary>Creates a shader from this bitmap.</summary>
	/// <returns>The shader.</returns>
	/// <remarks />
	public GfxShader ToShader () =>
		ToShader (GfxShaderTileMode.Clamp, GfxShaderTileMode.Clamp, GfxSamplingOptions.Default, null);
	/// <summary>Creates a tiled shader from this bitmap.</summary>
	/// <param name="tmx">The tile mode for x axis.</param>
	/// <param name="tmy">The tile mode for y axis.</param>
	/// <returns>The shader.</returns>
	/// <remarks />
	public GfxShader ToShader (GfxShaderTileMode tmx, GfxShaderTileMode tmy) =>
		ToShader (tmx, tmy, GfxSamplingOptions.Default, null);

	/// <summary>Creates a tiled shader with the specified filtering.</summary>
	/// <param name="tmx">The tile mode for x axis.</param>
	/// <param name="tmy">The tile mode for y axis.</param>
	/// <param name="sampling">The sampling options for resizing.</param>
	/// <returns>The shader, or <see langword="null" /> when a value of a cubic resampler in <paramref name="sampling" /> is not from 0 to 1.</returns>
	/// <remarks />
	public GfxShader ToShader (GfxShaderTileMode tmx, GfxShaderTileMode tmy, GfxSamplingOptions sampling) =>
		ToShader (tmx, tmy, sampling, null);

	/// <summary>Creates a tiled shader with a local transformation matrix.</summary>
	/// <param name="tmx">The tile mode for x axis.</param>
	/// <param name="tmy">The tile mode for y axis.</param>
	/// <param name="localMatrix">The local matrix to apply to the shader.</param>
	/// <returns>The shader, or <see langword="null" /> when <paramref name="localMatrix" /> cannot be inverted.</returns>
	/// <remarks />
	public GfxShader ToShader (GfxShaderTileMode tmx, GfxShaderTileMode tmy, GfxMatrix localMatrix) =>
		ToShader (tmx, tmy, GfxSamplingOptions.Default, &localMatrix);

	/// <summary>Creates a tiled shader with the specified filtering.</summary>
	/// <param name="tmx">The tile mode for x axis.</param>
	/// <param name="tmy">The tile mode for y axis.</param>
	/// <param name="sampling">The sampling options for resizing.</param>
	/// <param name="localMatrix">The local matrix to apply to the shader.</param>
	/// <returns>The shader, or <see langword="null" /> when <paramref name="localMatrix" /> cannot be inverted or a value of a cubic resampler in <paramref name="sampling" /> is not from 0 to 1.</returns>
	/// <remarks />
	public GfxShader ToShader (GfxShaderTileMode tmx, GfxShaderTileMode tmy, GfxSamplingOptions sampling, GfxMatrix localMatrix) =>
		ToShader (tmx, tmy, sampling, &localMatrix);

	private GfxShader ToShader (GfxShaderTileMode tmx, GfxShaderTileMode tmy, GfxSamplingOptions sampling, GfxMatrix* localMatrix)
	{
		var result = GfxShader.GetObject (SkiaApi.sk_bitmap_make_shader (Handle, tmx, tmy, &sampling, localMatrix));
		GC.KeepAlive (this);
		return result;
	}
}
