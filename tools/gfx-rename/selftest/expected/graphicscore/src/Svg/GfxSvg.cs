public partial class GfxSvg {
	public GfxSkiaModel SkiaModel { get; }
	public GfxSvg () { SkiaModel = new GfxSkiaModel (Settings); Loader = new GfxSkiaSvgAssetLoader (SkiaModel); }
	public static void Draw (GfxSkiaModel skiaModel) { }
	GfxPicture P => SkiaModel.ToGfxPicture (model);
}
