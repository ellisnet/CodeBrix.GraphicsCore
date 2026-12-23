#nullable enable
using System;

namespace CodeBrix.GraphicsCore.Skia; //was previously: SkiaSharp;

/// <summary>Represents the method that returns a Graphite-backed image for the specified source image, uploading it to the recorder if it has not been cached yet.</summary>
/// <param name="recorder">The recorder that the returned image is created for.</param>
/// <param name="image">The source image to find or upload. It is only lent for the duration of the call.</param>
/// <param name="mipmapped"><see langword="true" /> to create the texture with mipmaps; otherwise, <see langword="false" />.</param>
/// <returns>A Graphite-backed image for the source image, or <see langword="null" /> if one could not be created.</returns>
/// <remarks><format type="text/markdown"><![CDATA[
/// ## Remarks
///
/// The source image belongs to the drawing that is being recorded. When the application still has its own <xref:CodeBrix.GraphicsCore.Skia.SKImage> for it, the callback gets that object. Otherwise, for example when a picture is replayed after its images were disposed, it gets one that is valid only until the callback returns; using that one later throws an <xref:System.ObjectDisposedException>. So do not keep the source image: identify it by its <xref:CodeBrix.GraphicsCore.Skia.SKImage.UniqueId>, which no image with other content gets, and not by its handle or by the object.
///
/// The returned image is handed over to Skia, and its managed object is disposed when the callback returns. To return an image again for a later drawing, keep it in an <xref:CodeBrix.GraphicsCore.Skia.SKGraphiteImageCache>, which holds a reference of its own. Returning the source image itself does not dispose it, but Skia leaves an image that is not Graphite-backed out of the drawing.
/// ]]></format></remarks>
public delegate SKImage SKGraphiteFindOrCreateImageDelegate (SKGraphiteRecorder recorder, SKImage image, bool mipmapped);

// Internal: signature the C# proxy stores in its GCHandle. Returning IntPtr.Zero drops the draw.
internal delegate IntPtr SKGraphiteFindOrCreateImageProxy (IntPtr recorderHandle, IntPtr imageHandle, bool mipmapped);
