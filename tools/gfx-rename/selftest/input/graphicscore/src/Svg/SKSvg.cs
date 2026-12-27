public partial class SKSvg {
	public SkiaModel SkiaModel { get; }
	public SKSvg () { SkiaModel = new SkiaModel (Settings); Loader = new SkiaSvgAssetLoader (SkiaModel); }
	public static void Draw (SkiaModel skiaModel) { }
	SKPicture P => SkiaModel.ToSKPicture (model);
}
