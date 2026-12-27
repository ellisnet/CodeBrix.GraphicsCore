================================================================================
AGENT-README: CodeBrix.GraphicsCore.Svg
A Guide for AI Coding Agents - CONSUMING the
CodeBrix.GraphicsCore.Svg.ApacheLicenseForever NuGet package
================================================================================

OVERVIEW
========
CodeBrix.GraphicsCore.Svg is an SVG loading and rendering library for .NET 10
or later, built on CodeBrix.GraphicsCore's Skia API (namespace
CodeBrix.GraphicsCore.Skia). It loads SVG documents (and Android
VectorDrawable XML) and renders them to Skia pictures, canvases, bitmaps and
documents - on the CPU (raster surfaces) or on the GPU (any Skia canvas,
including a Graphite surface on a WebGPU device). On top of plain rendering
it provides hit testing, a retained scene graph with incremental mutation,
SMIL animation playback, layer-based native composition, pointer-event
dispatch, an editing/inspection API over the intermediate drawing model, and
export to raster and vector formats.

It is CodeBrix.SkiaSvg (CodeBrix.SkiaSvg.MitLicenseForever, the same library
on SkiaSharp) moved onto CodeBrix.GraphicsCore: the same members, in other
namespaces and with other type names. Code written against CodeBrix.SkiaSvg
ports with these ordered replacements, whole words only. Namespaces:

    CodeBrix.SkiaSvg.ShimSkiaSharp  -> CodeBrix.GraphicsCore.Svg.ShimSkia
    CodeBrix.SkiaSvg                -> CodeBrix.GraphicsCore.Svg
    SkiaSharp.HarfBuzz, HarfBuzzSharp -> CodeBrix.GraphicsCore.HarfBuzz
    SkiaSharp                       -> CodeBrix.GraphicsCore.Skia

then types and methods, here and in the Skia API alike:

    SkiaSvgAssetLoader, SkiaModel (the type)    -> GfxSkiaSvgAssetLoader, GfxSkiaModel
    SK... types                                 -> Gfx...
        SKSvg, SKSvgSettings, SKPicture         -> GfxSvg, GfxSvgSettings, GfxPicture
    SK inside a method name                     -> Gfx
        ToSKPaint                               -> ToGfxPaint

Types without the prefix (SvgSceneDocument, ISvgAssetLoader, DrawAttributes,
...) and the property svg.SkiaModel keep their names. The complete rules for
the Skia API are in CodeBrix.GraphicsCore's AGENT-README, SWITCHING FROM
SKIASHARP.

CodeBrix.SkiaSvg is itself a fork of the Svg.Skia project (Wiesław Šoltés,
MIT), consolidating several companion packages of that ecosystem into a
single library. Upstream namespaces map like this:

    Svg.Skia                    -> CodeBrix.GraphicsCore.Svg
    Svg.Model                   -> CodeBrix.GraphicsCore.Svg.Model
    Svg.Model.Services          -> CodeBrix.GraphicsCore.Svg.Model.Services
    Svg.Model.Editing           -> CodeBrix.GraphicsCore.Svg.Model.Editing
    ShimSkiaSharp               -> CodeBrix.GraphicsCore.Svg.ShimSkia
    ShimSkiaSharp.Editing       -> CodeBrix.GraphicsCore.Svg.ShimSkia.Editing
    Svg.Skia.TypefaceProviders  -> CodeBrix.GraphicsCore.Svg.TypefaceProviders

Do NOT use the upstream namespaces, the CodeBrix.SkiaSvg namespaces or
SkiaSharp's - none of them exist in this package.

The SVG DOM itself (SvgDocument, SvgElement, SvgVisualElement, SvgPath,
SvgRectangle, SvgColorServer, SvgUnit and the rest of the parsed object
model) is not defined here: it comes from the CodeBrix.SvgParse package,
which this package depends on and re-exposes through its API surface.


INSTALLATION
============
    dotnet add package CodeBrix.GraphicsCore.Svg.ApacheLicenseForever

A library stops here. An application also adds, for each platform it runs on,
the CodeBrix.GraphicsCore platform package, which carries the native libraries
and the assembly that calls them (nothing pulls it in):

    Linux x64:   dotnet add package CodeBrix.GraphicsCore.LinuxX64.ApacheLicenseForever

IMPORTANT: the NuGet package id is CodeBrix.GraphicsCore.Svg.
ApacheLicenseForever (NOT "CodeBrix.GraphicsCore.Svg" - that suffix exists
only to make the package license obvious forever). The primary namespace is
CodeBrix.GraphicsCore.Svg.

  Package id:        CodeBrix.GraphicsCore.Svg.ApacheLicenseForever
  Assembly:          CodeBrix.GraphicsCore.Svg.dll
  Target framework:  net10.0
  License:           Apache-2.0 AND BSD-3-Clause
  Dependencies (added by NuGet, no version pinning needed):
    - CodeBrix.GraphicsCore.ApacheLicenseForever  (Skia, HarfBuzz - the
                                                   rendering engine and text
                                                   shaping)
    - CodeBrix.SvgParse.MsplLicenseForever        (the SVG DOM / parser;
                                                   Microsoft Public License)

Requirements: .NET 10 or later, and in the application the
CodeBrix.GraphicsCore platform package for the platform. There are no SkiaSharp or
HarfBuzzSharp packages involved, and this package can be used in the same
application as SkiaSharp: the native libraries have their own names and
exported symbols.

NATIVE ASSETS: without the platform package the project still compiles, and
the first drawing call fails at run time with a
CodeBrix.GraphicsCore.GraphicsCoreNativeLibraryException naming the platform
package to add.

SEE ALSO: the SVG DOM types used throughout this API are documented in the
CodeBrix.SvgParse package (PackageId CodeBrix.SvgParse.MsplLicenseForever);
read that package's own AGENT-README for the element/attribute model. The
Skia API (GfxCanvas, GfxPicture, GfxSurface, Graphite) is documented in
CodeBrix.GraphicsCore's AGENT-README.


KEY NAMESPACES / USINGS
=======================
    using CodeBrix.GraphicsCore.Svg;                 // GfxSvg + the entire
                                                     //   scene-graph,
                                                     //   animation and
                                                     //   interaction surface
    using CodeBrix.GraphicsCore.Svg.Model;           // ISvgAssetLoader,
                                                     //   SvgParameters,
                                                     //   DrawAttributes,
                                                     //   GradientMesh, text seam
    using CodeBrix.GraphicsCore.Svg.Model.Services;  // SvgService,
                                                     //   GradientMeshService
    using CodeBrix.GraphicsCore.Svg.Model.Editing;   // SvgDocumentEditingExtensions
    using CodeBrix.GraphicsCore.Svg.ShimSkia;        // the intermediate drawing
                                                     //   model: GfxPoint, GfxRect,
                                                     //   GfxMatrix, GfxPicture,
                                                     //   GfxPaint, GfxPath, ...
    using CodeBrix.GraphicsCore.Svg.ShimSkia.Editing; // editing extensions +
                                                     //   EditMode
    using CodeBrix.GraphicsCore.Svg.TypefaceProviders; // font resolution
    using CodeBrix.SvgParse;                         // SvgDocument, SvgElement
    using CodeBrix.GraphicsCore.Skia;                // the real Skia types

THERE IS NO "CodeBrix.GraphicsCore.Svg.Interaction" NAMESPACE. Interaction/
is only a source folder: SvgInteractionDispatcher,
SvgInteractionDispatchResult, SvgPointerInput, SvgPointerEventArgs,
SvgPointerDeviceType, SvgMouseButton and SvgPointerEventRoutePhase are all
declared in the plain CodeBrix.GraphicsCore.Svg namespace. The same is true
of the scene-graph and animation types: despite living in SceneGraph/ and
Animation/ folders, they are in CodeBrix.GraphicsCore.Svg.

TWO KINDS OF GfxPoint / GfxRect / GfxMatrix / GfxPicture / GfxPaint / GfxPath
EXIST, and mixing them up is the single most common compile error against
this library:
  * CodeBrix.GraphicsCore.Svg.ShimSkia.*  - the intermediate, immutable-ish
    drawing model this library builds and inspects.
  * CodeBrix.GraphicsCore.Skia.*          - the real rendering types.
There is no implicit conversion between them. Hit testing, the scene graph
and the editing API speak the ShimSkia types; GfxSvg.Picture, GfxSvg.Draw and
the export extension methods speak the CodeBrix.GraphicsCore.Skia types. See
the pitfalls section.


================================================================================

CORE API REFERENCE
==================

GfxSvg CLASS - MAIN ENTRY POINT
------------------------------
The GfxSvg class is the primary public API for loading and rendering SVGs.
It implements IDisposable - always use a 'using' pattern.

Static factory methods (preferred):
    static GfxSvg CreateFromFile(string path, SvgParameters? parameters = null)
    static GfxSvg CreateFromFile(string path)
    static GfxSvg CreateFromStream(Stream stream, SvgParameters? parameters = null)
    static GfxSvg CreateFromStream(Stream stream)
    static GfxSvg CreateFromXmlReader(XmlReader reader)
    static GfxSvg CreateFromSvg(string svg)
    static GfxSvg CreateFromSvgDocument(SvgDocument svgDocument)
    static GfxSvg CreateFromVectorDrawable(string path,
                                          SvgParameters? parameters = null)
    static GfxSvg CreateFromVectorDrawable(Stream stream,
                                          SvgParameters? parameters = null)
    static GfxSvg CreateFromVectorDrawable(XmlReader reader)

Static one-shot helpers (no GfxSvg instance retained):
    static CodeBrix.GraphicsCore.Skia.GfxPicture ToPicture(SvgFragment svgFragment,
                                         GfxSkiaModel skiaModel,
                                         ISvgAssetLoader assetLoader)
    static void Draw(CodeBrix.GraphicsCore.Skia.GfxCanvas skCanvas, SvgFragment svgFragment,
                     GfxSkiaModel skiaModel, ISvgAssetLoader assetLoader)
    static void Draw(CodeBrix.GraphicsCore.Skia.GfxCanvas skCanvas, string path,
                     GfxSkiaModel skiaModel, ISvgAssetLoader assetLoader)

Static configuration:
    static bool CacheOriginalStream { get; set; }
        When true, the stream a document was loaded from is retained so that
        ReLoad() can re-parse it.

Constructor:
    GfxSvg()                                // then call one of the Load /
                                            //   From... instance methods

Key properties:
    GfxSvgSettings Settings { get; }        // configuration (see below)
    SvgDocument SourceDocument { get; }     // the loaded SVG DOM
    CodeBrix.GraphicsCore.Skia.GfxPicture Picture { get; }   // the rendered Skia picture
    ShimSkia.GfxPicture Model { get; }  // the intermediate drawing model
    ISvgAssetLoader AssetLoader { get; }    // image/font/text-metric loading
    GfxSkiaModel SkiaModel { get; }         // model-to-Skia converter
    SvgParameters? Parameters { get; }      // parameters of the last load
    DrawAttributes IgnoreAttributes { get; set; }
    object Sync { get; }                    // the instance's lock object

Instance loading methods (each returns the rendered CodeBrix.GraphicsCore.Skia.GfxPicture):
    CodeBrix.GraphicsCore.Skia.GfxPicture Load(string path, SvgParameters? parameters = null)
    CodeBrix.GraphicsCore.Skia.GfxPicture Load(string path)
    CodeBrix.GraphicsCore.Skia.GfxPicture Load(Stream stream, SvgParameters? parameters = null)
    CodeBrix.GraphicsCore.Skia.GfxPicture Load(Stream stream)
    CodeBrix.GraphicsCore.Skia.GfxPicture Load(Stream stream, SvgParameters? parameters,
                             Uri baseUri)
    CodeBrix.GraphicsCore.Skia.GfxPicture Load(XmlReader reader)
    CodeBrix.GraphicsCore.Skia.GfxPicture LoadVectorDrawable(string path,
                                           SvgParameters? parameters = null)
    CodeBrix.GraphicsCore.Skia.GfxPicture LoadVectorDrawable(Stream stream,
                                           SvgParameters? parameters = null)
    CodeBrix.GraphicsCore.Skia.GfxPicture LoadVectorDrawable(XmlReader reader)
    CodeBrix.GraphicsCore.Skia.GfxPicture FromSvg(string svg)
    CodeBrix.GraphicsCore.Skia.GfxPicture FromVectorDrawable(string xml)
    CodeBrix.GraphicsCore.Skia.GfxPicture FromSvgDocument(SvgDocument svgDocument)
    CodeBrix.GraphicsCore.Skia.GfxPicture ReLoad(SvgParameters? parameters)
        NOTE: ReLoad has NO default argument - pass null explicitly to
        re-load with the original parameters.

Drawing and rebuilding:
    void Draw(CodeBrix.GraphicsCore.Skia.GfxCanvas canvas)
    CodeBrix.GraphicsCore.Skia.GfxPicture RebuildFromModel()
        Re-renders Picture from the current intermediate Model - use it
        after editing the Model in place (see EDITING THE DRAWING MODEL).

Events:
    event EventHandler<GfxSvgDrawEventArgs> OnDraw
        Raised after each Draw(canvas) completes. GfxSvgDrawEventArgs exposes
        one member, CodeBrix.GraphicsCore.Skia.GfxCanvas Canvas { get; } - the canvas that was
        drawn on. The event-args type has no public constructor; consumers
        only subscribe.
    event EventHandler<SvgAnimationFrameChangedEventArgs> AnimationInvalidated
        Raised when an animation frame invalidates the rendering.
        SvgAnimationFrameChangedEventArgs exposes TimeSpan Time { get; }.

Cloning and wireframe debugging:
    GfxSvg Clone()
    bool Wireframe { get; set; }
    CodeBrix.GraphicsCore.Skia.GfxPicture WireframePicture { get; protected set; }
    void ClearWireframePicture()

SvgParameters (namespace CodeBrix.GraphicsCore.Svg.Model) is a readonly record struct:
    public readonly record struct SvgParameters(
        Dictionary<string, string> Entities, string Css);
Pass it to any load method to inject XML entity values and an extra CSS
stylesheet applied to the document.

DrawAttributes (namespace CodeBrix.GraphicsCore.Svg.Model) is a [Flags] enum used by
IgnoreAttributes to skip SVG features during rendering:
    None = 0, Display = 1, Visibility = 2, Opacity = 4, Filter = 8,
    ClipPath = 16, Mask = 32, RequiredFeatures = 64,
    RequiredExtensions = 128, SystemLanguage = 256


SAVING AND EXPORT
-----------------
Direct save methods on GfxSvg (background, format, quality and scale all have
defaults):
    bool Save(Stream stream, CodeBrix.GraphicsCore.Skia.GfxColor background,
              CodeBrix.GraphicsCore.Skia.GfxEncodedImageFormat format
                  = CodeBrix.GraphicsCore.Skia.GfxEncodedImageFormat.Png,
              int quality = 100, float scaleX = 1f, float scaleY = 1f)
    bool Save(string path, CodeBrix.GraphicsCore.Skia.GfxColor background,
              CodeBrix.GraphicsCore.Skia.GfxEncodedImageFormat format
                  = CodeBrix.GraphicsCore.Skia.GfxEncodedImageFormat.Png,
              int quality = 100, float scaleX = 1f, float scaleY = 1f)

Extension methods on CodeBrix.GraphicsCore.Skia.GfxPicture (GfxPictureExtensions, namespace
CodeBrix.GraphicsCore.Svg) - note these extend the REAL CodeBrix.GraphicsCore.Skia.GfxPicture, so they
apply to svg.Picture:
    void Draw(this CodeBrix.GraphicsCore.Skia.GfxPicture skPicture,
              CodeBrix.GraphicsCore.Skia.GfxColor background, float scaleX, float scaleY,
              CodeBrix.GraphicsCore.Skia.GfxCanvas skCanvas)
    CodeBrix.GraphicsCore.Skia.GfxBitmap ToBitmap(this CodeBrix.GraphicsCore.Skia.GfxPicture skPicture,
              CodeBrix.GraphicsCore.Skia.GfxColor background, float scaleX, float scaleY,
              CodeBrix.GraphicsCore.Skia.GfxColorType skColorType,
              CodeBrix.GraphicsCore.Skia.GfxAlphaType skAlphaType,
              CodeBrix.GraphicsCore.Skia.GfxColorSpace skColorSpace)
    bool ToImage(this CodeBrix.GraphicsCore.Skia.GfxPicture skPicture, Stream stream,
              CodeBrix.GraphicsCore.Skia.GfxColor background,
              CodeBrix.GraphicsCore.Skia.GfxEncodedImageFormat format, int quality,
              float scaleX, float scaleY, CodeBrix.GraphicsCore.Skia.GfxColorType skColorType,
              CodeBrix.GraphicsCore.Skia.GfxAlphaType skAlphaType,
              CodeBrix.GraphicsCore.Skia.GfxColorSpace skColorSpace)
    bool ToSvg(this CodeBrix.GraphicsCore.Skia.GfxPicture skPicture, string path,
              CodeBrix.GraphicsCore.Skia.GfxColor background, float scaleX, float scaleY)
    bool ToSvg(this CodeBrix.GraphicsCore.Skia.GfxPicture skPicture, Stream stream,
              CodeBrix.GraphicsCore.Skia.GfxColor background, float scaleX, float scaleY)
    bool ToPdf(this CodeBrix.GraphicsCore.Skia.GfxPicture skPicture, string path,
              CodeBrix.GraphicsCore.Skia.GfxColor background, float scaleX, float scaleY)
    bool ToPdf(this CodeBrix.GraphicsCore.Skia.GfxPicture skPicture, Stream stream,
              CodeBrix.GraphicsCore.Skia.GfxColor background, float scaleX, float scaleY)
    bool ToXps(this CodeBrix.GraphicsCore.Skia.GfxPicture skPicture, string path,
              CodeBrix.GraphicsCore.Skia.GfxColor background, float scaleX, float scaleY)
    bool ToXps(this CodeBrix.GraphicsCore.Skia.GfxPicture skPicture, Stream stream,
              CodeBrix.GraphicsCore.Skia.GfxColor background, float scaleX, float scaleY)

Supported export formats:
    Raster: PNG, JPEG and WEBP. Skia has encoders for those three
            only; any other GfxEncodedImageFormat value (Bmp, Gif, Ico, ...)
            makes ToImage/Save return false and write nothing (there is no
            TIFF value at all). Save(string path, ...) encodes in memory
            first, so on failure it creates no file and leaves an existing
            file at that path untouched.
    Vector/document: SVG, PDF, XPS (via the extension methods above).
            XPS needs Skia's XPS backend, which exists on Windows only:
            elsewhere (Linux x64 today) ToXps returns false and writes
            nothing (the path overload creates no file).


================================================================================

HIT TESTING
===========
Hit test SVG elements or scene nodes by point or rectangle, optionally
through a canvas transform. All of these take the ShimSkia GfxPoint /
GfxRect / GfxMatrix types (using CodeBrix.GraphicsCore.Svg.ShimSkia;).

Element hit testing:
    IEnumerable<SvgElement> HitTestElements(GfxPoint point)
    IEnumerable<SvgElement> HitTestElements(GfxRect rect)
    IEnumerable<SvgElement> HitTestElements(GfxPoint point,
                                            GfxMatrix canvasMatrix)
    IEnumerable<SvgElement> HitTestElements(GfxRect rect,
                                            GfxMatrix canvasMatrix)
    SvgElement HitTestTopmostElement(GfxPoint point)
    SvgElement HitTestTopmostElement(GfxPoint point, GfxMatrix canvasMatrix)

Scene-node hit testing (retained mode):
    IEnumerable<SvgSceneNode> HitTestSceneNodes(GfxPoint point)
    IEnumerable<SvgSceneNode> HitTestSceneNodes(GfxRect rect)
    IEnumerable<SvgSceneNode> HitTestSceneNodes(GfxPoint point,
                                                GfxMatrix canvasMatrix)
    IEnumerable<SvgSceneNode> HitTestSceneNodes(GfxRect rect,
                                                GfxMatrix canvasMatrix)
    SvgSceneNode HitTestTopmostSceneNode(GfxPoint point)
    SvgSceneNode HitTestTopmostSceneNode(GfxPoint point,
                                         GfxMatrix canvasMatrix)

Coordinate conversion:
    bool TryGetPicturePoint(GfxPoint point, GfxMatrix canvasMatrix,
                            out GfxPoint picturePoint)
    bool TryGetPictureRect(GfxRect rect, GfxMatrix canvasMatrix,
                           out GfxRect pictureRect)

The canvasMatrix overloads map a point that is in CANVAS space back into
PICTURE space before testing. Build that matrix from the same transform you
applied to the canvas, using the ShimSkia factory methods:

    using CodeBrix.GraphicsCore.Svg.ShimSkia;

    // the app drew the SVG at 2x, offset by (30, 15)
    var canvasMatrix = GfxMatrix.CreateScale(2f, 2f)
                               .PostConcat(GfxMatrix.CreateTranslation(30f, 15f));
    var hit = svg.HitTestTopmostElement(new GfxPoint(mouseX, mouseY),
                                        canvasMatrix);

ShimSkia.GfxMatrix also offers CreateIdentity(), CreateTranslation(x, y),
CreateScale(x, y), CreateScale(x, y, pivotX, pivotY), CreateRotation(radians)
(+ pivot overload), CreateRotationDegrees(degrees) (+ pivot overload),
CreateSkew(x, y), a nine-float constructor
GfxMatrix(scaleX, skewX, transX, skewY, scaleY, transY, persp0, persp1,
persp2), PreConcat / PostConcat, MapPoint, MapRect and
bool TryInvert(out GfxMatrix inverse).

Example:
    using CodeBrix.GraphicsCore.Svg;
    using CodeBrix.GraphicsCore.Svg.ShimSkia;
    using CodeBrix.SvgParse;

    using var svg = GfxSvg.CreateFromFile("interactive.svg");

    var element = svg.HitTestTopmostElement(new GfxPoint(100, 50));
    if (element != null)
    {
        // SvgElement.ElementName is protected internal in CodeBrix.SvgParse
        // and is NOT reachable from a consumer assembly; identify the element
        // by its CLR type instead.
        Console.WriteLine($"Hit: {element.GetType().Name} (ID: {element.ID})");
    }

Hit results come back in rendering order; HitTestTopmostElement returns the
frontmost (last-rendered) element, honoring pointer-events, clip paths and
masks.


================================================================================

RETAINED SCENE GRAPH
====================
The retained scene graph is a compiled, queryable representation of the
rendered SVG. It enables efficient partial updates (mutations) without
re-rendering the entire document.

Access on GfxSvg:
    SvgSceneDocument RetainedSceneGraph { get; }  // compiles on first read
    bool HasRetainedSceneGraph { get; }
    bool TryEnsureRetainedSceneGraph(out SvgSceneDocument sceneDocument)

Node lookup:
    bool TryGetRetainedSceneNode(string addressKey, out SvgSceneNode node)
    bool TryGetRetainedSceneNode(SvgElement element, out SvgSceneNode node)
    bool TryGetRetainedSceneNodes(string addressKey,
                                  out IReadOnlyList<SvgSceneNode> nodes)
    bool TryGetRetainedSceneNodes(SvgElement element,
                                  out IReadOnlyList<SvgSceneNode> nodes)
    bool TryGetRetainedSceneNodeById(string id, out SvgSceneNode node)

Resource lookup:
    bool TryGetRetainedSceneResource(string addressKey,
                                     out SvgSceneResource resource)
    bool TryGetRetainedSceneResourceById(string id,
                                         out SvgSceneResource resource)

Rendering from the scene graph (Model = ShimSkia.GfxPicture,
Picture = CodeBrix.GraphicsCore.Skia.GfxPicture):
    ShimSkia.GfxPicture CreateRetainedSceneGraphModel()
    CodeBrix.GraphicsCore.Skia.GfxPicture    CreateRetainedSceneGraphPicture()
    ShimSkia.GfxPicture CreateRetainedSceneNodeModel(SvgSceneNode node,
                                                         GfxRect? clip = null)
    CodeBrix.GraphicsCore.Skia.GfxPicture    CreateRetainedSceneNodePicture(SvgSceneNode node,
                                                         GfxRect? clip = null)
    ShimSkia.GfxPicture CreateRetainedSceneModel(SvgElement element,
                                                         GfxRect? clip = null)
    CodeBrix.GraphicsCore.Skia.GfxPicture    CreateRetainedScenePicture(SvgElement element,
                                                         GfxRect? clip = null)

Scene mutation (dynamic updates):
    SvgSceneMutationResult ApplyRetainedSceneMutation(
        SvgElement element,
        IReadOnlyCollection<string> changedAttributes = null)
    SvgSceneMutationResult ApplyRetainedSceneMutation(
        string addressKey,
        IReadOnlyCollection<string> changedAttributes = null)
    SvgSceneMutationResult ApplyRetainedSceneMutationById(
        string id,
        IReadOnlyCollection<string> changedAttributes = null)

SvgSceneMutationResult:
    bool Succeeded { get; }
    int CompilationRootCount { get; }     // subtrees that were recompiled
    int ResourceCount { get; }            // resources that were recompiled

SvgSceneDocument (namespace CodeBrix.GraphicsCore.Svg):
    SvgDocument SourceDocument { get; }
    SvgSceneNode Root { get; }
    GfxRect CullRect { get; }
    long Revision { get; }
    IReadOnlyDictionary<string, SvgSceneNode> NodesById { get; }
    IReadOnlyDictionary<string, SvgSceneResource> ResourcesById { get; }
    IEnumerable<SvgSceneNode> Traverse()
    bool TryGetNode(string addressKey, out SvgSceneNode node)
    bool TryGetNode(SvgElement element, out SvgSceneNode node)
    bool TryGetNodes(string addressKey, out IReadOnlyList<SvgSceneNode> nodes)
    bool TryGetNodeById(string id, out SvgSceneNode node)
    bool TryGetResource(string addressKey, out SvgSceneResource resource)
    bool TryGetResourceById(string id, out SvgSceneResource resource)
    bool TryGetElement(string addressKey, out SvgElement element)
    bool TryGetElementById(string id, out SvgElement element)
    int MarkDirty(string addressKey, bool includeDescendants = false)
    SvgSceneMutationResult ApplyMutation(SvgElement element,
        IReadOnlyCollection<string> changedAttributes = null)
    SvgSceneMutationResult ApplyMutation(string addressKey,
        IReadOnlyCollection<string> changedAttributes = null)
    SvgSceneMutationResult ApplyMutationById(string id,
        IReadOnlyCollection<string> changedAttributes = null)
    void ClearDirty()
    IEnumerable<SvgSceneNode> HitTest(GfxPoint point)
    IEnumerable<SvgSceneNode> HitTest(GfxRect rect)
    SvgSceneNode HitTestTopmostNode(GfxPoint point)
    ShimSkia.GfxPicture CreateModel()
    ShimSkia.GfxPicture CreateNodeModel(SvgSceneNode node,
                                            GfxRect? clip = null)

SvgSceneNode (all setters are internal - read-only to consumers):
    SvgSceneNodeKind Kind
    SvgElement Element
    SvgElement HitTestTargetElement
    string ElementAddressKey / ElementId / ElementTypeName
    SvgPointerEvents PointerEvents
    bool IsVisible / bool IsDisplayNone
    string Cursor
    bool CreatesBackgroundLayer
    GfxRect? BackgroundClip
    string ClipResourceKey / MaskResourceKey / FilterResourceKey
    string CompilationRootKey
    bool IsCompilationRootBoundary
    SvgSceneCompilationStrategy CompilationStrategy
    SvgSceneNode Parent / MaskNode
    IReadOnlyList<SvgSceneNode> Children
    ShimSkia.GfxPicture LocalModel
    ShimSkia.GfxPath HitTestPath
    GfxRect GeometryBounds / TransformedBounds
    GfxMatrix Transform / TotalTransform
    GfxRect? Overflow / GfxRect? Clip

SvgSceneNodeKind enum:
    Unknown, Fragment, Group, Anchor, Use, Switch, Image, Text, Marker,
    Path, Shape, Mask, Container

SvgSceneResource:
    string Key { get; }
    SvgSceneResourceKind Kind { get; }
    SvgElement SourceElement { get; }
    string AddressKey { get; }
    string Id { get; }
    IReadOnlyCollection<string> SubtreeAddresses { get; }
    IReadOnlyCollection<string> DependencyKeys { get; }
    IReadOnlyCollection<string> ReverseDependencyKeys { get; }
    IReadOnlyCollection<string> DependentCompilationRoots { get; }

SvgSceneResourceKind enum:
    Unknown, ClipPath, Mask, Filter, Gradient, Pattern, Marker, Symbol,
    PaintServer


SCENE COMPILATION AND RENDERING WITHOUT AN GfxSvg
------------------------------------------------
GfxSvg drives these for you, but they are public so a host can compile and
render a scene on its own schedule. All three are static classes in the
CodeBrix.GraphicsCore.Svg namespace.

SvgSceneCompiler - compiles an SVG document into a scene document against an
explicit cull rectangle:
    static bool TryCompile(SvgDocument sourceDocument,
                           GfxRect cullRect,
                           ISvgAssetLoader assetLoader,
                           DrawAttributes ignoreAttributes,
                           out SvgSceneDocument sceneDocument)

SvgSceneRuntime - the same, deriving the viewport from the fragment, plus
one-call model creation:
    static bool TryCompile(SvgFragment sourceFragment,
                           ISvgAssetLoader assetLoader,
                           DrawAttributes ignoreAttributes,
                           out SvgSceneDocument sceneDocument)
    static bool TryCompile(SvgFragment sourceFragment,
                           ISvgAssetLoader assetLoader,
                           DrawAttributes ignoreAttributes,
                           GfxRect standaloneDocumentViewport,
                           out SvgSceneDocument sceneDocument)
    static ShimSkia.GfxPicture CreateModel(SvgFragment sourceFragment,
                           ISvgAssetLoader assetLoader,
                           DrawAttributes ignoreAttributes
                               = DrawAttributes.None)
    static ShimSkia.GfxPicture CreateModel(SvgFragment sourceFragment,
                           ISvgAssetLoader assetLoader,
                           DrawAttributes ignoreAttributes,
                           GfxRect standaloneDocumentViewport)

SvgSceneRenderer - flattens a compiled scene into a drawing model:
    static ShimSkia.GfxPicture Render(SvgSceneDocument sceneDocument)

SvgSceneCompilationStrategy enum - the strategy recorded on each scene node;
currently one value:
    DirectRetained


================================================================================

ANIMATION
=========
SVG SMIL animation with an explicit, caller-driven clock.

GfxSvg properties:
    SvgAnimationController AnimationController { get; }
    bool HasAnimations { get; }
    TimeSpan AnimationTime { get; }
    TimeSpan AnimationMinimumRenderInterval { get; set; }  // negative values
                                                           //   clamp to zero
    bool HasPendingAnimationFrame { get; }
    int LastAnimationDirtyTargetCount { get; }
    bool UsesAnimationLayerCaching { get; }

GfxSvg control methods:
    void SetAnimationTime(TimeSpan time)
    void AdvanceAnimation(TimeSpan delta)
    void ResetAnimation()
    bool FlushPendingAnimationFrame()
    bool NotifyPointerEvent(SvgElement element, SvgPointerEventType eventType)

SvgAnimationController (namespace CodeBrix.GraphicsCore.Svg; IDisposable):
    SvgAnimationController(SvgDocument sourceDocument)
    SvgDocument SourceDocument { get; }
    SvgAnimationClock Clock { get; }
    bool HasAnimations { get; }
    event EventHandler<SvgAnimationFrameChangedEventArgs> FrameChanged
    SvgDocument CreateAnimatedDocument()
    SvgDocument CreateAnimatedDocument(TimeSpan time)
    bool RecordPointerEvent(SvgElement element, SvgPointerEventType eventType)
    void Reset()
    void Dispose()

SvgAnimationClock (namespace CodeBrix.GraphicsCore.Svg) - the timeline itself:
    TimeSpan CurrentTime { get; }
    event EventHandler<SvgAnimationClockChangedEventArgs> TimeChanged
    void Reset()
    void Seek(TimeSpan time)
    void AdvanceBy(TimeSpan delta)

SvgAnimationClockChangedEventArgs:
    TimeSpan Time { get; }

SvgPointerEventType enum - the event kinds SMIL begin/end conditions react
to, and the argument to NotifyPointerEvent / RecordPointerEvent:
    Move, Press, Release, Enter, Leave, Wheel, Click

SvgAnimationInvalidation (static, namespace CodeBrix.GraphicsCore.Svg) - the helper
that decides how far an attribute change propagates:
    static bool AffectsDescendantSubtree(string attributeName)
        True for inheritable presentation attributes (fill, stroke,
        font-family, visibility, opacity-family, text-anchor and the rest of
        the inherited set), meaning a change invalidates the whole subtree
        rather than just the element.


ANIMATION HOST BACKENDS
-----------------------
These types let a UI host declare what it can do and be told which playback
strategy to use. They make no decisions on their own - the host still calls
SetAnimationTime / AdvanceAnimation.

SvgAnimationHostBackend enum:
    Default, Manual, DispatcherTimer, RenderLoop, NativeComposition

SvgAnimationHostBackendCapabilities:
    SvgAnimationHostBackendCapabilities(bool isHostReady,
                                        bool supportsDispatcherTimer,
                                        bool supportsRenderLoop,
                                        bool supportsNativeComposition)
    bool IsHostReady { get; }
    bool SupportsDispatcherTimer { get; }
    bool SupportsRenderLoop { get; }
    bool SupportsNativeComposition { get; }

SvgAnimationHostBackendResolution:
    SvgAnimationHostBackendResolution(
        SvgAnimationHostBackend requestedBackend,
        SvgAnimationHostBackend actualBackend,
        string fallbackReason)
    SvgAnimationHostBackend RequestedBackend { get; }
    SvgAnimationHostBackend ActualBackend { get; }
    string FallbackReason { get; }        // null when nothing fell back
    bool IsFallback { get; }

SvgAnimationHostBackendResolver (static):
    static SvgAnimationHostBackendResolution Resolve(
        SvgAnimationHostBackend requestedBackend,
        SvgAnimationHostBackendCapabilities capabilities,
        bool hasAnimations)

Example:
    var caps = new SvgAnimationHostBackendCapabilities(
        isHostReady: true,
        supportsDispatcherTimer: true,
        supportsRenderLoop: false,
        supportsNativeComposition: false);

    var resolution = SvgAnimationHostBackendResolver.Resolve(
        SvgAnimationHostBackend.Default, caps, svg.HasAnimations);

    if (resolution.IsFallback)
    {
        Console.WriteLine($"Falling back: {resolution.FallbackReason}");
    }
    // resolution.ActualBackend now says how to drive the clock


================================================================================

NATIVE COMPOSITION
==================
Layer-based decomposition for optimized animation rendering. Instead of
re-rendering the entire SVG each frame, a host composites the layers and
re-renders only the animated ones.

    bool SupportsNativeComposition { get; }
    bool TryCreateNativeCompositionScene(out SvgNativeCompositionScene scene)
    bool TryCreateNativeCompositionFrame(out SvgNativeCompositionFrame frame)

SvgNativeCompositionScene / SvgNativeCompositionFrame:
    GfxRect SourceBounds { get; }
    IReadOnlyList<SvgNativeCompositionLayer> Layers { get; }

SvgNativeCompositionLayer:
    int DocumentChildIndex { get; }
    bool IsAnimated { get; }
    CodeBrix.GraphicsCore.Skia.GfxPicture Picture { get; }
    CodeBrix.GraphicsCore.Skia.GfxPoint Offset { get; }
    CodeBrix.GraphicsCore.Skia.GfxSize Size { get; }
    float Opacity { get; }
    bool IsVisible { get; }


================================================================================

INTERACTION
===========
Pointer/mouse event dispatch for interactive SVGs, with tunneling, targeting
and bubbling phases, hover/press/capture tracking and CSS cursor resolution.
Everything here lives in the CodeBrix.GraphicsCore.Svg namespace.

SvgInteractionDispatcher - THE ENTRY POINT for pointer input. Create one per
interactive view and keep it alive across events (it holds hover, press and
capture state):
    SvgInteractionDispatcher()            // implicit parameterless ctor
    bool RaiseSvgElementEvents { get; set; }   // default true
    SvgElement HoveredElement { get; }
    SvgElement PressedElement { get; }
    SvgElement CapturedElement { get; }
    string CurrentCursor { get; }
    event EventHandler<SvgPointerEventArgs> Dispatched

    SvgElement HitTestTopmostElement(GfxSvg svg, GfxPoint picturePoint)

    // fire-and-forget forms
    void HandlePointerMoved(GfxSvg svg, SvgPointerInput input)
    void HandlePointerPressed(GfxSvg svg, SvgPointerInput input)
    void HandlePointerReleased(GfxSvg svg, SvgPointerInput input)
    void HandlePointerWheelChanged(GfxSvg svg, SvgPointerInput input)
    void HandlePointerExited(SvgPointerInput input)

    // result-returning forms
    SvgInteractionDispatchResult DispatchPointerMoved(GfxSvg svg,
                                                      SvgPointerInput input)
    SvgInteractionDispatchResult DispatchPointerPressed(GfxSvg svg,
                                                      SvgPointerInput input)
    SvgInteractionDispatchResult DispatchPointerReleased(GfxSvg svg,
                                                      SvgPointerInput input)
    SvgInteractionDispatchResult DispatchPointerWheelChanged(GfxSvg svg,
                                                      SvgPointerInput input)
    SvgInteractionDispatchResult DispatchPointerExited(SvgPointerInput input)
    SvgInteractionDispatchResult DispatchPointerExited(GfxSvg svg,
                                                      SvgPointerInput input)

    void Reset()      // clears hover/press/capture and event registrations

SvgInteractionDispatchResult:
    SvgElement TargetElement { get; }
    string Cursor { get; }
    bool Handled { get; }

SvgPointerInput - the input state you construct per event. The point is in
PICTURE coordinates (convert first with TryGetPicturePoint if your canvas is
transformed), and it is a ShimSkia.GfxPoint:
    SvgPointerInput(GfxPoint picturePoint,
                    SvgPointerDeviceType pointerDeviceType,
                    SvgMouseButton button,
                    int clickCount,
                    int wheelDelta,
                    bool altKey,
                    bool shiftKey,
                    bool ctrlKey,
                    string sessionId)
    GfxPoint PicturePoint { get; }
    SvgPointerDeviceType PointerDeviceType { get; }
    SvgMouseButton Button { get; }
    int ClickCount { get; }
    int WheelDelta { get; }
    bool AltKey / ShiftKey / CtrlKey { get; }
    string SessionId { get; }      // null becomes string.Empty

SvgPointerEventArgs (the payload of the Dispatched event):
    SvgPointerEventType EventType { get; }
    SvgElement Element { get; }            // element for the current phase
    SvgElement TargetElement { get; }      // original target
    SvgElement RelatedElement { get; }     // element entered/left
    SvgPointerEventRoutePhase RoutePhase { get; }
    SvgPointerInput Input { get; }
    string Cursor { get; }
    bool Handled { get; set; }             // set true to stop routing
    GfxPoint PicturePoint { get; }         // shortcut for Input.PicturePoint

Enums:
    SvgPointerDeviceType    Unknown, Mouse, Touch, Pen
    SvgMouseButton          None, Left, Middle, Right, XButton1, XButton2
    SvgPointerEventRoutePhase   Tunnel, Target, Bubble
    SvgPointerEventType     Move, Press, Release, Enter, Leave, Wheel, Click

Example:
    using CodeBrix.GraphicsCore.Svg;
    using CodeBrix.GraphicsCore.Svg.ShimSkia;

    var dispatcher = new SvgInteractionDispatcher();
    dispatcher.Dispatched += (_, e) =>
    {
        if (e.RoutePhase == SvgPointerEventRoutePhase.Target &&
            e.EventType == SvgPointerEventType.Press)
        {
            Console.WriteLine($"pressed {e.TargetElement?.ID}");
            e.Handled = true;
        }
    };

    var input = new SvgPointerInput(
        new GfxPoint(30, 30),
        SvgPointerDeviceType.Mouse,
        SvgMouseButton.Left,
        clickCount: 1,
        wheelDelta: 0,
        altKey: false,
        shiftKey: false,
        ctrlKey: false,
        sessionId: "mouse");

    var result = dispatcher.DispatchPointerPressed(svg, input);
    // result.TargetElement / result.Cursor / result.Handled

GfxSvg.NotifyPointerEvent(element, eventType) is the lower-level hook that
feeds a pointer event to the SMIL animation controller only; the dispatcher
is what routes events to elements.


================================================================================

CONFIGURATION: GfxSvgSettings
============================
    CodeBrix.GraphicsCore.Skia.GfxAlphaType AlphaType { get; set; }  // default Unpremul
    CodeBrix.GraphicsCore.Skia.GfxColorType ColorType { get; set; }  // default
                                                    //   GfxImageInfo
                                                    //   .PlatformColorType
    CodeBrix.GraphicsCore.Skia.GfxColorSpace SrgbLinear { get; set; }
    CodeBrix.GraphicsCore.Skia.GfxColorSpace Srgb { get; set; }
    IList<ITypefaceProvider> TypefaceProviders { get; set; }
    CodeBrix.GraphicsCore.Skia.GfxRect? StandaloneViewport { get; set; }  // default null
    bool EnableSvgFonts { get; set; }               // default true
    bool EnableTextReferences { get; set; }         // default true (<tref>)

Default typeface provider chain, in order:
    1. FontManagerTypefaceProvider()   // system fonts via GfxFontManager
    2. DefaultTypefaceProvider()       // Skia default typeface

Example:
    var svg = new GfxSvg();
    svg.Settings.TypefaceProviders.Insert(0,
        new CustomTypefaceProvider("/opt/fonts/Brand-Regular.ttf"));
    svg.Settings.EnableSvgFonts = true;
    svg.Load("fonts.svg");


TYPEFACE PROVIDERS
------------------
Namespace CodeBrix.GraphicsCore.Svg.TypefaceProviders.

    public interface ITypefaceProvider
    {
        CodeBrix.GraphicsCore.Skia.GfxTypeface FromFamilyName(
            string fontFamily,
            CodeBrix.GraphicsCore.Skia.GfxFontStyleWeight fontWeight,
            CodeBrix.GraphicsCore.Skia.GfxFontStyleWidth fontWidth,
            CodeBrix.GraphicsCore.Skia.GfxFontStyleSlant fontStyle);
    }

FontManagerTypefaceProvider : ITypefaceProvider
    FontManagerTypefaceProvider()
    CodeBrix.GraphicsCore.Skia.GfxFontManager FontManager { get; set; }
    CodeBrix.GraphicsCore.Skia.GfxTypeface CreateTypeface(Stream stream, int index = 0)
    CodeBrix.GraphicsCore.Skia.GfxTypeface CreateTypeface(CodeBrix.GraphicsCore.Skia.GfxStreamAsset stream,
                                        int index = 0)
    CodeBrix.GraphicsCore.Skia.GfxTypeface CreateTypeface(string path, int index = 0)
    CodeBrix.GraphicsCore.Skia.GfxTypeface CreateTypeface(CodeBrix.GraphicsCore.Skia.GfxData data, int index = 0)

DefaultTypefaceProvider : ITypefaceProvider
    Parameterless; resolves through the Skia default typeface.

CustomTypefaceProvider : ITypefaceProvider, IDisposable
    Serves exactly ONE font face, loaded up front. THERE IS NO
    PARAMETERLESS CONSTRUCTOR:
        CustomTypefaceProvider(Stream stream, int index = 0)
        CustomTypefaceProvider(CodeBrix.GraphicsCore.Skia.GfxStreamAsset stream, int index = 0)
        CustomTypefaceProvider(string path, int index = 0)
        CustomTypefaceProvider(CodeBrix.GraphicsCore.Skia.GfxData data, int index = 0)
        CodeBrix.GraphicsCore.Skia.GfxTypeface Typeface { get; set; }
        string FamilyName { get; set; }   // initialized from the loaded face
        void Dispose()
    It answers FromFamilyName only when one of the comma-separated requested
    family names equals FamilyName EXACTLY (after trimming quotes) AND the
    requested weight, width and slant all match the loaded face. Register one
    provider per face you want available, or override FamilyName to make a
    face answer to the name the SVG asks for.


TEXT SHAPING AND ASSET LOADING SEAM
-----------------------------------
Namespace CodeBrix.GraphicsCore.Svg.Model. These interfaces are the seam a host can
implement to take over image loading, font metrics and glyph shaping. The
built-in implementation, GfxSkiaSvgAssetLoader (namespace CodeBrix.GraphicsCore.Svg),
implements all of them on top of Skia and HarfBuzz.

    public interface ISvgAssetLoader
    {
        GfxImage LoadImage(Stream stream);
        List<TypefaceSpan> FindTypefaces(string text,
                                         GfxPaint paintPreferredTypeface);
        GfxFontMetrics GetFontMetrics(GfxPaint paint);
        float MeasureText(string text, GfxPaint paint, ref GfxRect bounds);
        GfxPath GetTextPath(string text, GfxPaint paint, float x, float y);
    }

    public interface ISvgTextReferenceRenderingOptions
    {
        bool EnableTextReferences { get; }
    }

    public interface ISvgTextRunTypefaceResolver
    {
        GfxTypeface FindRunTypeface(string text,
                                   GfxPaint paintPreferredTypeface);
    }

    public interface ISvgTextGlyphRunResolver
    {
        bool TryShapeGlyphRun(string text, GfxPaint paint,
                              out ShapedGlyphRun shapedRun);
    }

    public interface ISvgTextDirectedGlyphRunResolver
    {
        bool TryShapeGlyphRun(string text, GfxPaint paint, bool rightToLeft,
                              out ShapedGlyphRun shapedRun);
    }

(The GfxImage / GfxPaint / GfxPath / GfxRect / GfxFontMetrics / GfxTypeface in
those signatures are the ShimSkia ones.)

Value types carried across the seam:
    public record struct TypefaceSpan(string Text, float Advance,
                                      GfxTypeface Typeface);
    public readonly record struct ShapedGlyphRun(ushort[] Glyphs,
                                                 GfxPoint[] Points,
                                                 int[] Clusters,
                                                 float Advance);

GfxSkiaSvgAssetLoader (namespace CodeBrix.GraphicsCore.Svg) implements ISvgAssetLoader,
ISvgTextReferenceRenderingOptions, ISvgTextRunTypefaceResolver,
ISvgTextGlyphRunResolver and ISvgTextDirectedGlyphRunResolver:
    GfxSkiaSvgAssetLoader(GfxSkiaModel skiaModel)
    bool EnableSvgFonts { get; }
    bool EnableTextReferences { get; }
It caches resolved typefaces, paints and shaped runs, so reuse one instance
rather than creating one per render.

GfxSkiaModel (namespace CodeBrix.GraphicsCore.Svg) converts the intermediate drawing
model into real Skia objects. GfxSvg owns one (svg.SkiaModel), and you
only need it directly when calling the static GfxSvg.ToPicture / GfxSvg.Draw
helpers or converting model values by hand:
    GfxSkiaModel(GfxSvgSettings settings)
    GfxSvgSettings Settings { get; }
    CodeBrix.GraphicsCore.Skia.GfxPoint ToGfxPoint(GfxPoint point)
    CodeBrix.GraphicsCore.Skia.GfxPoint[] ToGfxPoints(IList<GfxPoint> points)
    CodeBrix.GraphicsCore.Skia.GfxPoint3 ToGfxPoint3(GfxPoint3 point3)
    CodeBrix.GraphicsCore.Skia.GfxPointI ToGfxPointI(GfxPointI pointI)
    CodeBrix.GraphicsCore.Skia.GfxSize ToGfxSize(GfxSize size)
    CodeBrix.GraphicsCore.Skia.GfxSizeI ToGfxSizeI(GfxSizeI sizeI)
    CodeBrix.GraphicsCore.Skia.GfxRect ToGfxRect(GfxRect rect)
    CodeBrix.GraphicsCore.Skia.GfxMatrix ToGfxMatrix(GfxMatrix matrix)
    CodeBrix.GraphicsCore.Skia.GfxImage ToGfxImage(GfxImage image)
    CodeBrix.GraphicsCore.Skia.GfxTypeface ToGfxTypeface(GfxTypeface typeface)
    CodeBrix.GraphicsCore.Skia.GfxColor ToGfxColor(GfxColor color)
    CodeBrix.GraphicsCore.Skia.GfxColorF ToGfxColor(GfxColorF color)
    CodeBrix.GraphicsCore.Skia.GfxShader ToGfxShader(GfxShader shader)
    CodeBrix.GraphicsCore.Skia.GfxColorFilter ToGfxColorFilter(GfxColorFilter colorFilter)
    ... plus the matching enum converters (ToGfxPaintStyle, ToGfxStrokeCap,
    ToGfxStrokeJoin, ToGfxTextAlign, ToGfxTextEncoding, ToGfxFontStyleWeight,
    ToGfxFontStyleWidth, ToGfxFontStyleSlant, ToGfxShaderTileMode,
    ToGfxColorChannel).
The conversion is one-way: model -> Skia. There is no Skia ->
model converter.


DOCUMENT SERVICES
-----------------
SvgService (static, namespace CodeBrix.GraphicsCore.Svg.Model.Services) opens SVG
sources into an SvgDocument without constructing a GfxSvg, and measures a
fragment:
    static SvgDocument Open(string path, SvgParameters? parameters = null)
    static SvgDocument Open(Stream stream, SvgParameters? parameters = null)
    static SvgDocument Open(XmlReader reader)
    static SvgDocument OpenSvg(string path, SvgParameters? parameters = null)
    static SvgDocument OpenSvgz(string path, SvgParameters? parameters = null)
    static SvgDocument FromSvg(string svg)
    static SvgDocument OpenVectorDrawable(string path,
                                          SvgParameters? parameters = null)
    static SvgDocument OpenVectorDrawable(Stream stream,
                                          SvgParameters? parameters = null)
    static SvgDocument OpenVectorDrawable(XmlReader reader)
    static SvgDocument FromVectorDrawable(string xml)
    static GfxSize GetDimensions(SvgFragment svgFragment,
                                GfxRect skViewport = default)
Open(path) dispatches on the file extension, so it reads both .svg and
gzip-compressed .svgz.


================================================================================

EDITING THE DRAWING MODEL
=========================
This library renders SVGs; it is not an SVG editor. What it does offer is
programmatic inspection and mutation of two things: the parsed SVG DOM
(through CodeBrix.SvgParse types) and the intermediate ShimSkia drawing
model. After editing the drawing model, call svg.RebuildFromModel() to
re-render.

SvgDocumentEditingExtensions (static, namespace
CodeBrix.GraphicsCore.Svg.Model.Editing) - extension methods on SvgDocument:
    static IEnumerable<SvgElement> TraverseElements(this SvgDocument document)
    static int UpdateStyleAttributes(this SvgDocument document,
                                     Func<SvgVisualElement, bool> predicate,
                                     Action<SvgVisualElement> update)
        Returns the number of elements updated.

EditMode enum (namespace CodeBrix.GraphicsCore.Svg.ShimSkia.Editing):
    InPlace         // modify the object in place (default)
    CloneOnWrite    // clone the object before modifying it

GfxPictureEditingExtensions (static, namespace
CodeBrix.GraphicsCore.Svg.ShimSkia.Editing) - extension methods on the
ShimSkia GfxPicture, recursing into nested pictures:
    static IEnumerable<TCommand> FindCommands<TCommand>(this GfxPicture picture)
        where TCommand : CanvasCommand
    static int ReplaceCommands(this GfxPicture picture,
                               Func<CanvasCommand, CanvasCommand> replace)
    static int UpdatePaints(this GfxPicture picture,
                            Func<GfxPaint, bool> predicate,
                            Action<GfxPaint> update,
                            EditMode mode = EditMode.InPlace)
    static int UpdatePaths(this GfxPicture picture,
                           Func<GfxPath, bool> predicate,
                           Action<GfxPath> update,
                           EditMode mode = EditMode.InPlace)

GfxPathEditingExtensions (same namespace):
    static int UpdateCommands(this GfxPath path,
                              Func<PathCommand, bool> predicate,
                              Func<PathCommand, PathCommand> replace)
    static void Transform(this GfxPath path, GfxMatrix matrix)

GfxPaintEditingExtensions (same namespace):
    static void ApplyColorTransform(this GfxPaint paint,
                                    Func<GfxColor, GfxColor> transform)
    static void ApplyShaderTransform(this GfxPaint paint,
                                     Func<GfxShader, GfxShader> transform)

CanvasCommandVisitorExtensions (same namespace):
    static void Accept(this CanvasCommand command,
                       ICanvasCommandVisitor visitor)

All of these throw ArgumentNullException on a null receiver, predicate or
callback.

Example - recolor every red fill in the drawing model and re-render:
    using CodeBrix.GraphicsCore.Svg;
    using CodeBrix.GraphicsCore.Svg.ShimSkia;
    using CodeBrix.GraphicsCore.Svg.ShimSkia.Editing;

    using var svg = GfxSvg.CreateFromFile("chart.svg");

    int changed = svg.Model.UpdatePaints(
        p => p.Color.HasValue && p.Color.Value.Red == 255,
        p => p.Color = new GfxColor(0, 128, 0, 255));

    if (changed > 0)
    {
        svg.RebuildFromModel();
    }


GRADIENT MESH
-------------
A mesh of colored points that can be turned into a shader (namespace
CodeBrix.GraphicsCore.Svg.Model / .Services):
    public sealed class GradientMesh
    {
        List<GradientMeshPoint> Points { get; }
    }
    public sealed record GradientMeshPoint(GfxPoint Position, GfxColor Color);

    public static class GradientMeshService
    {
        static GfxShader ToShader(GradientMesh mesh);
    }
(GfxPoint / GfxColor / GfxShader here are the ShimSkia types.)


================================================================================

SHIMSKIASHARP: THE INTERMEDIATE DRAWING MODEL
=============================================
Namespace CodeBrix.GraphicsCore.Svg.ShimSkia. This is a self-contained,
inspectable description of what to draw - a picture is a list of canvas
commands, a path is a list of path commands - which GfxSkiaModel later replays
onto a real Skia canvas. Consumers touch it for hit testing (GfxPoint,
GfxRect, GfxMatrix), for the scene graph, and for model editing.

Value types:
    GfxPoint, GfxPointI, GfxPoint3, GfxSize, GfxSizeI, GfxRect, GfxMatrix,
    GfxColor, GfxColorF, GfxFontMetrics

Drawing objects:
    GfxPicture (a record: GfxPicture(GfxRect CullRect,
                                   IList<CanvasCommand> Commands))
    GfxCanvas, GfxPictureRecorder, GfxPaint, GfxPath, GfxDrawable, GfxImage,
    GfxTypeface, GfxTextBlob, ClipPath, PathClip

Canvas commands (abstract record CanvasCommand, all records):
    ClipPathCanvasCommand(ClipPath ClipPath, GfxClipOperation Operation,
                          bool Antialias)
    ClipRectCanvasCommand(GfxRect Rect, GfxClipOperation Operation,
                          bool Antialias)
    DrawImageCanvasCommand(GfxImage Image, GfxRect Source, GfxRect Dest,
                           GfxPaint Paint = null)
    DrawPathCanvasCommand(GfxPath Path, GfxPaint Paint)
    DrawPictureCanvasCommand(GfxPicture Picture)
    DrawTextCanvasCommand(string Text, float X, float Y, GfxPaint Paint)
    DrawTextBlobCanvasCommand(GfxTextBlob TextBlob, float X, float Y,
                              GfxPaint Paint)
    DrawTextOnPathCanvasCommand(string Text, GfxPath Path, float HOffset,
                                float VOffset, GfxPaint Paint)
    SaveCanvasCommand(int Count), RestoreCanvasCommand(int Count),
    SaveLayerCanvasCommand(int Count, GfxPaint Paint = null)
    SetMatrixCanvasCommand(GfxMatrix DeltaMatrix, GfxMatrix TotalMatrix)

Path commands (abstract record PathCommand, all records):
    MoveToPathCommand(float X, float Y)
    LineToPathCommand(float X, float Y)
    QuadToPathCommand(float X0, float Y0, float X1, float Y1)
    CubicToPathCommand(float X0, float Y0, float X1, float Y1,
                       float X2, float Y2)
    ArcToPathCommand(float Rx, float Ry, float XAxisRotate,
                     GfxPathArcSize LargeArc, GfxPathDirection Sweep, ...)
    ClosePathCommand
    AddRectPathCommand(GfxRect Rect)
    AddRoundRectPathCommand(GfxRect Rect, float Rx, float Ry)
    AddOvalPathCommand(GfxRect Rect)
    AddCirclePathCommand(float X, float Y, float Radius)
    AddPolyPathCommand(IList<GfxPoint> Points, bool Close)

Shaders (abstract record GfxShader):
    ColorShader, LinearGradientShader, RadialGradientShader,
    TwoPointConicalGradientShader, PictureShader,
    PerlinNoiseFractalNoiseShader, PerlinNoiseTurbulenceShader

Color filters (abstract record GfxColorFilter):
    BlendModeColorFilter(GfxColor Color, GfxBlendMode Mode),
    ColorMatrixColorFilter(float[] Matrix), LumaColorColorFilter,
    TableColorFilter(byte[] TableA, byte[] TableR, byte[] TableG,
                     byte[] TableB)

Image filters (abstract record GfxImageFilter) - the SVG filter-primitive
model:
    ArithmeticImageFilter, BlendModeImageFilter, BlurImageFilter,
    ColorFilterImageFilter, DilateImageFilter, ErodeImageFilter,
    DisplacementMapEffectImageFilter, DistantLitDiffuseImageFilter,
    DistantLitSpecularImageFilter, PointLitDiffuseImageFilter,
    PointLitSpecularImageFilter, SpotLitDiffuseImageFilter,
    SpotLitSpecularImageFilter, ImageImageFilter,
    MatrixConvolutionImageFilter, MergeImageFilter, OffsetImageFilter,
    PaintImageFilter, PictureImageFilter, ShaderImageFilter,
    TileImageFilter

What the filter compiler records, for a backend that reads the model:
    - DilateImageFilter / ErodeImageFilter RadiusX, RadiusY are floats in
      user units, fractions kept (feMorphology radius="0.5"). The Skia
      renderer rounds them at device scale.
    - feTurbulence stitchTiles="stitch" sets the Perlin-noise shader's
      TileSize to the primitive subregion (whole user units); noStitch
      leaves it empty. The Skia renderer stitches with Skia's own
      noise, which tiles seamlessly at that size.
    - The lighting filters' LightColor is already in the colour space the
      primitive works in: with color-interpolation-filters linearRGB (the
      default) the lighting-color is converted to linearRGB, like the
      primitive's inputs; with sRGB it is kept as written.
    - MatrixConvolutionImageFilter and every lighting filter carry
      `GfxSize? KernelUnitLength { get; init; }` - feConvolveMatrix /
      feDiffuseLighting / feSpecularLighting kernelUnitLength in user units,
      or null when the attribute is absent or not a positive pair (one
      device pixel per kernel step). The Skia renderer does not apply
      it (Skia's filters have no such parameter); it is carried for other
      backends.

Path effects (abstract record GfxPathEffect):
    DashPathEffect(float[] Intervals, float Phase)

Enumerations:
    GfxBlendMode, GfxClipOperation, GfxColorChannel, GfxColorSpace,
    GfxFilterQuality, GfxFontStyleSlant, GfxFontStyleWeight, GfxFontStyleWidth,
    GfxPaintStyle, GfxPathArcSize, GfxPathDirection, GfxPathFillType, GfxPathOp,
    GfxShaderTileMode, GfxStrokeCap, GfxStrokeJoin, GfxTextAlign, GfxTextEncoding

Interfaces:
    IDeepCloneable<out T>       // T Clone() deep-copy contract implemented
                                //   by the commands, paints, paths,
                                //   pictures, shaders and filters
    ICanvasCommandVisitor       // visitor over the canvas-command records;
                                //   pair it with
                                //   CanvasCommandVisitorExtensions.Accept

Helper:
    GfxPathBoundsHelper         // path bounds computation over the command
                                //   list


================================================================================

COMPLETE EXAMPLES
=================

Example 1: Load and render an SVG to a canvas
---------------------------------------------
    using CodeBrix.GraphicsCore.Svg;
    using CodeBrix.GraphicsCore.Skia;

    using var svg = GfxSvg.CreateFromFile("logo.svg");

    canvas.Clear(GfxColors.White);
    canvas.DrawPicture(svg.Picture);


Example 2: Convert an SVG to PNG
--------------------------------
    using CodeBrix.GraphicsCore.Svg;
    using CodeBrix.GraphicsCore.Skia;

    using var svg = GfxSvg.CreateFromFile("icon.svg");

    // save as PNG at 2x scale
    svg.Save("icon.png", GfxColors.Transparent,
             GfxEncodedImageFormat.Png, 100, 2f, 2f);


Example 3: Convert an SVG to PDF
--------------------------------
    using CodeBrix.GraphicsCore.Svg;
    using CodeBrix.GraphicsCore.Skia;

    using var svg = GfxSvg.CreateFromFile("document.svg");
    svg.Picture.ToPdf("document.pdf", GfxColors.White, 1f, 1f);


Example 4: Hit testing
----------------------
    using CodeBrix.GraphicsCore.Svg;
    using CodeBrix.GraphicsCore.Svg.ShimSkia;   // for GfxPoint
    using CodeBrix.SvgParse;                // for SvgVisualElement

    using var svg = GfxSvg.CreateFromFile("map.svg");

    foreach (var el in svg.HitTestElements(new GfxPoint(150, 75)))
    {
        Console.WriteLine($"Element: {el.GetType().Name}");
        if (el is SvgVisualElement visual)
        {
            Console.WriteLine($"  Fill: {visual.Fill}");
        }
    }

    var top = svg.HitTestTopmostElement(new GfxPoint(150, 75));
    Console.WriteLine($"Topmost: {top?.GetType().Name}");


Example 5: Animation playback
-----------------------------
    using CodeBrix.GraphicsCore.Svg;
    using CodeBrix.GraphicsCore.Skia;

    using var svg = GfxSvg.CreateFromFile("animation.svg");

    if (svg.HasAnimations)
    {
        // render frames at 30fps for 5 seconds
        var frameDuration = TimeSpan.FromMilliseconds(1000.0 / 30);

        for (int frame = 0; frame < 150; frame++)
        {
            svg.SetAnimationTime(frameDuration * frame);
            canvas.Clear(GfxColors.White);
            canvas.DrawPicture(svg.Picture);
            // ... present the frame
        }
    }


Example 6: Retained scene graph with mutation
---------------------------------------------
    using CodeBrix.GraphicsCore.Svg;
    using CodeBrix.SvgParse;
    using CodeBrix.GraphicsCore.Skia;

    using var svg = GfxSvg.CreateFromFile("dashboard.svg");

    if (svg.TryEnsureRetainedSceneGraph(out var scene))
    {
        // modify an element in the DOM
        var bar = svg.SourceDocument.GetElementById<SvgRectangle>("bar1");
        bar.Height = new SvgUnit(SvgUnitType.Pixel, 150);
        bar.Fill = new SvgColorServer(SvgColor.Green);

        // recompile only the affected subtree
        var mutation = svg.ApplyRetainedSceneMutationById("bar1");
        Console.WriteLine($"recompiled {mutation.CompilationRootCount} roots");

        canvas.DrawPicture(svg.Picture);
    }


Example 7: Load an Android VectorDrawable
-----------------------------------------
    using CodeBrix.GraphicsCore.Svg;
    using CodeBrix.GraphicsCore.Skia;

    using var svg = GfxSvg.CreateFromVectorDrawable("ic_launcher.xml");
    canvas.DrawPicture(svg.Picture);


Example 8: Register an application font (headless / container safe)
-------------------------------------------------------------------
    using CodeBrix.GraphicsCore.Svg;
    using CodeBrix.GraphicsCore.Svg.TypefaceProviders;
    using CodeBrix.GraphicsCore.Skia;

    var svg = new GfxSvg();

    // one provider per face; highest priority goes first
    var regular = new CustomTypefaceProvider("/app/fonts/Brand-Regular.ttf");
    var bold = new CustomTypefaceProvider("/app/fonts/Brand-Bold.ttf");
    svg.Settings.TypefaceProviders.Insert(0, bold);
    svg.Settings.TypefaceProviders.Insert(0, regular);

    svg.Load("text-heavy.svg");
    canvas.DrawPicture(svg.Picture);

    // CustomTypefaceProvider is IDisposable - dispose with the GfxSvg


Example 9: Export to multiple formats
-------------------------------------
    using CodeBrix.GraphicsCore.Svg;
    using CodeBrix.GraphicsCore.Skia;

    using var svg = GfxSvg.CreateFromFile("diagram.svg");
    var bg = GfxColors.White;

    // raster
    svg.Save("output.png", bg, GfxEncodedImageFormat.Png, 100, 1f, 1f);
    svg.Save("output.jpg", bg, GfxEncodedImageFormat.Jpeg, 90, 1f, 1f);

    // vector / document
    svg.Picture.ToPdf("output.pdf", bg, 1f, 1f);
    svg.Picture.ToSvg("output.svg", bg, 1f, 1f);
    svg.Picture.ToXps("output.xps", bg, 1f, 1f);


Example 10: Interactive view - hover cursor and click
-----------------------------------------------------
    using CodeBrix.GraphicsCore.Svg;
    using CodeBrix.GraphicsCore.Svg.ShimSkia;

    using var svg = GfxSvg.CreateFromFile("floorplan.svg");
    var dispatcher = new SvgInteractionDispatcher();

    static SvgPointerInput Input(float x, float y, SvgMouseButton button,
                                 int clicks) =>
        new SvgPointerInput(new GfxPoint(x, y), SvgPointerDeviceType.Mouse,
                            button, clicks, 0, false, false, false, "mouse");

    // pointer moved -> update the cursor
    var moved = dispatcher.DispatchPointerMoved(
        svg, Input(120, 80, SvgMouseButton.None, 0));
    string cursor = moved.Cursor;              // e.g. "pointer"

    // pointer pressed -> which room was clicked
    var pressed = dispatcher.DispatchPointerPressed(
        svg, Input(120, 80, SvgMouseButton.Left, 1));
    Console.WriteLine($"clicked: {pressed.TargetElement?.ID}");


Example 11: Rasterize an SVG whose content does not start at (0,0)
------------------------------------------------------------------
    using CodeBrix.GraphicsCore.Svg;
    using CodeBrix.GraphicsCore.Skia;

    using var svg = GfxSvg.CreateFromFile("offset-art.svg");
    var cull = svg.Picture.CullRect;
    const float scale = 2f;

    var info = new GfxImageInfo(
        (int)Math.Ceiling(cull.Width * scale),
        (int)Math.Ceiling(cull.Height * scale));

    using var bitmap = new GfxBitmap(info);
    using (var canvas = new GfxCanvas(bitmap))
    {
        canvas.Clear(GfxColors.Transparent);
        canvas.Scale(scale);
        canvas.Translate(-cull.Left, -cull.Top);
        canvas.DrawPicture(svg.Picture);
    }

    using var image = GfxImage.FromBitmap(bitmap);
    using var data = image.Encode(GfxEncodedImageFormat.Png, 100);
    using var file = File.OpenWrite("offset-art.png");
    data.SaveTo(file);


================================================================================

MINIMUM VIABLE PROJECT
======================
A console application that turns an SVG file into a PNG.

MySvgTool.csproj:
    <Project Sdk="Microsoft.NET.Sdk">
      <PropertyGroup>
        <OutputType>Exe</OutputType>
        <TargetFramework>net10.0</TargetFramework>
        <Nullable>disable</Nullable>
      </PropertyGroup>
      <ItemGroup>
        <PackageReference Include="CodeBrix.GraphicsCore.Svg.ApacheLicenseForever" />
        <!-- the native libraries for Linux x64 (one platform package per platform) -->
        <PackageReference Include="CodeBrix.GraphicsCore.LinuxX64.ApacheLicenseForever" />
      </ItemGroup>
    </Project>

(Add the packages with `dotnet add package <id>` so the current versions are
written into the csproj.)

Program.cs:
    using System;
    using CodeBrix.GraphicsCore.Svg;
    using CodeBrix.GraphicsCore.Skia;

    if (args.Length < 2)
    {
        Console.Error.WriteLine("usage: MySvgTool <in.svg> <out.png>");
        return 1;
    }

    try
    {
        using var svg = GfxSvg.CreateFromFile(args[0]);
        bool ok = svg.Save(args[1], GfxColors.Transparent,
                           GfxEncodedImageFormat.Png, 100, 1f, 1f);
        Console.WriteLine(ok ? "written" : "nothing to write");
        return ok ? 0 : 2;
    }
    catch (Exception ex)
    {
        Console.Error.WriteLine($"failed: {ex.Message}");
        return 3;
    }


================================================================================

PERFORMANCE TIPS
================

1.  Use the static factory methods (GfxSvg.CreateFromFile and friends) for
    the simplest case - they load and render in one call.

2.  Reuse GfxSvg instances when rendering the same SVG repeatedly. The parsed
    DOM, the intermediate model and the rendered picture are all cached on
    the instance.

3.  Use the retained scene graph for interactive or frequently updated SVGs.
    ApplyRetainedSceneMutation() recompiles only the affected compilation
    roots and resources (the returned SvgSceneMutationResult tells you how
    many) instead of re-rendering the whole document.

4.  For animation, prefer native composition
    (TryCreateNativeCompositionScene) when SupportsNativeComposition is
    true: the SVG is decomposed into layers and only the animated ones need
    re-rendering.

5.  Set AnimationMinimumRenderInterval to throttle animation frame rates
    (negative values clamp to zero).

6.  Dispose GfxSvg instances when done - they hold unmanaged Skia
    resources. CustomTypefaceProvider is IDisposable too.

7.  Reuse a single GfxSkiaSvgAssetLoader / GfxSkiaModel pair when you call the
    static GfxSvg.ToPicture / GfxSvg.Draw helpers in a loop; both cache
    typefaces, paints and shaped text runs.

8.  Use ToBitmap() with the GfxColorType your platform actually uses to avoid
    an extra color-format conversion.
    SHARP EDGE (verified 2026-07-29): ToBitmap()/Draw() scale by
    CullRect.Width/Height but do NOT translate by CullRect.Left/Top - an SVG
    whose content bounds do not start at (0,0) comes out clipped or offset.
    For such files rasterize by hand as in Example 11. Also note that
    ToBitmap truncates (int)(Width * scale) rather than rounding.
    SHARP EDGE: CreateFromStream()/Load() on non-SVG bytes throws (for
    example System.Xml.XmlException) rather than returning null - wrap the
    load in try/catch when the input is untrusted (user files, zip entries).

9.  For batch export, load the SVG once and call Save() or the export
    extension methods several times.

10. Insert custom ITypefaceProviders at index 0 for highest priority; the
    chain is consulted in order and the first non-null answer wins.

11. For headless, container or CI environments with no system fonts,
    register the fonts explicitly with CustomTypefaceProvider instead of
    relying on FontManagerTypefaceProvider.

12. Turn off SVG features you do not need with IgnoreAttributes (for
    example DrawAttributes.Filter | DrawAttributes.Mask) when rendering
    thumbnails at speed.


================================================================================

COMMON PITFALLS TO AVOID
========================

1.  DO NOT confuse the NuGet package id with the namespace.
      Package:   CodeBrix.GraphicsCore.Svg.ApacheLicenseForever
      Namespace: CodeBrix.GraphicsCore.Svg

2.  DO NOT use the upstream Svg.Skia, Svg.Model or ShimSkiaSharp namespaces,
    CodeBrix.SkiaSvg's, or SkiaSharp's. Everything is rooted at
    CodeBrix.GraphicsCore.Svg, and the real Skia types are in
    CodeBrix.GraphicsCore.Skia (see OVERVIEW for the mapping).

3.  DO NOT write `using CodeBrix.GraphicsCore.Svg.Interaction;` - that namespace does
    not exist. The pointer types are in CodeBrix.GraphicsCore.Svg. The same goes for
    scene-graph and animation types: folder names are not namespaces here.

4.  DO NOT mix up the two GfxPoint / GfxRect / GfxMatrix / GfxPicture / GfxPaint
    / GfxPath families. Hit testing, SvgPointerInput, the scene graph and the
    editing extensions take CodeBrix.GraphicsCore.Svg.ShimSkia types; svg.Picture,
    svg.Draw(canvas) and the export extension methods take Skia types.
    There is NO implicit conversion - `new GfxPoint(x, y)` under `using
    CodeBrix.GraphicsCore.Skia;` will not bind to HitTestElements. Add
    `using CodeBrix.GraphicsCore.Svg.ShimSkia;` for hit testing, and if both
    usings are in scope, disambiguate with an alias:
        using ShimPoint = CodeBrix.GraphicsCore.Svg.ShimSkia.GfxPoint;
    GfxSkiaModel converts model -> Skia only; going the other way means
    building the model value yourself (see the GfxMatrix factories under HIT
    TESTING).

5.  DO NOT target .NET versions below 10.

6.  DO NOT forget to dispose GfxSvg instances - they implement IDisposable
    and hold unmanaged Skia resources.

7.  DO NOT confuse svg.Model (ShimSkia.GfxPicture, the intermediate
    drawing model) with svg.Picture (CodeBrix.GraphicsCore.Skia.GfxPicture, the rendered
    result). Edit Model, then call RebuildFromModel() to refresh Picture.

8.  DO NOT assume thread safety. Skia objects are not thread-safe, and
    neither is a GfxSvg instance. Every GfxSvg method that touches the
    picture takes the instance's own lock, which is exposed as the public
    `object Sync { get; }` property - take `lock (svg.Sync)` around any
    multi-step sequence you perform from another thread.

9.  DO NOT call ApplyRetainedSceneMutation without a retained scene graph.
    Reading svg.RetainedSceneGraph or calling TryEnsureRetainedSceneGraph
    compiles it; if compilation fails, both report null/false rather than
    throwing.

10. DO NOT expect animation to run by itself. There is no internal timer:
    you must drive the clock with SetAnimationTime or AdvanceAnimation, and
    call FlushPendingAnimationFrame when HasPendingAnimationFrame is true.

11. DO NOT expect the SvgPointerEventType members to be named
    PointerDown/PointerUp. They are Move, Press, Release, Enter, Leave,
    Wheel and Click.

12. DO NOT call `new CustomTypefaceProvider()` - there is no parameterless
    constructor, and one instance serves exactly one face, matching only on
    an exact family name plus exact weight/width/slant. Register one
    provider per face (or set FamilyName to the name the SVG asks for).

13. DO NOT assume system fonts exist in Docker/CI images. Register fonts
    with CustomTypefaceProvider.

14. DO NOT forget that ReLoad(parameters) has no default argument - pass
    null explicitly.

15. DO NOT forget that VectorDrawable support is for Android vector
    drawable XML, not compiled Android binary resources.

16. DO NOT forget the background-color argument on Save() and the export
    extension methods. Use GfxColors.Transparent for transparency (PNG and
    other alpha-capable formats only) or an opaque color otherwise; JPEG
    with a transparent background produces a black background.

17. DO NOT ship the package without the CodeBrix.GraphicsCore platform
    package for the platform (CodeBrix.GraphicsCore.LinuxX64.
    ApacheLicenseForever on Linux x64) in the application project - it
    compiles and then fails at run time with a
    GraphicsCoreNativeLibraryException that names the package to add.

18. DO NOT author an feImage map in place when the feImage references an
    element of the same document. The element is drawn like a use element
    in the filtered element's user space, translated by the primitive
    subregion's origin (as browsers and the resvg test suite do), then
    cropped to the subregion. A map meant to fill a filter region at
    x="130" y="10" is authored at 0 0; authored at 130 10 it lands at
    260 20, outside the region, and the feImage result is empty.

19. DO NOT expect anything inside a reference cycle to be drawn. A pattern
    painted inside its own content (directly or through other patterns,
    masks, markers or use elements) is an invalid paint reference there - the
    fallback colour of the paint applies, otherwise none; a marker inside its
    own content is not drawn; a gradient whose xlink:href chain loops back
    uses what the chain provides up to the repeat. Such documents load and
    render; they never overflow the stack.


================================================================================

WHAT THIS PACKAGE DOES NOT DO
=============================
Do NOT reach for this library for:

  - Authoring SVG markup from scratch or serializing a DOM back to an .svg
    file. It renders and inspects; for building or editing the SVG DOM,
    the document object model comes from the CodeBrix.SvgParse package
    (PackageId CodeBrix.SvgParse.MsplLicenseForever) - that is where
    SvgDocument, SvgElement and the element types are defined and where
    DOM-level manipulation belongs. This package adds only the
    render-oriented editing helpers described under EDITING THE DRAWING
    MODEL. (The upstream "Svg.Skia.Custom" companion does not exist here.)
  - SVG optimization or minification.
  - Converting HTML/CSS documents to SVG.
  - 3D rendering or WebGL-style effects.
  - Video or animated-GIF export - it renders individual frames; encoding
    them into a movie is your job.
  - Browser-identical SVG rendering. It rasterizes with Skia, not with
    a browser engine, and it implements SVG 1.1 plus SMIL, not the whole of
    SVG 2.
  - PDF/XPS text extraction or reflow. ToPdf/ToXps write the rendering, not
    a structured document.
  - Validating an SVG against the specification, or reporting parse
    diagnostics.
  - Font shaping configuration beyond typeface resolution (HarfBuzz is used
    internally; there is no public feature/variation-axis API).

CodeBrix.GraphicsCore.Svg IS for: loading SVG documents and Android VectorDrawables,
rendering them to Skia surfaces, exporting to raster and vector
formats, hit testing elements, driving SMIL animations, and building
interactive SVG views with the retained scene graph and pointer dispatch.


================================================================================

WORKING EXAMPLES ON GITHUB
==========================
The test project is the executable documentation for this package. Browse it
at:

    https://github.com/ellisnet/CodeBrix.GraphicsCore/tree/main/tests/CodeBrix.GraphicsCore.Svg.Tests

Feature-to-test-file map:

  Core SVG loading and rendering:
    https://github.com/ellisnet/CodeBrix.GraphicsCore/blob/main/tests/CodeBrix.GraphicsCore.Svg.Tests/GfxSvgTests.cs

  GfxSvg settings and configuration:
    https://github.com/ellisnet/CodeBrix.GraphicsCore/blob/main/tests/CodeBrix.GraphicsCore.Svg.Tests/GfxSvgSettingsTests.cs

  Hit testing (point, rect, pointer-events, clips and masks):
    https://github.com/ellisnet/CodeBrix.GraphicsCore/blob/main/tests/CodeBrix.GraphicsCore.Svg.Tests/HitTestTests.cs

  Retained scene graph and mutation:
    https://github.com/ellisnet/CodeBrix.GraphicsCore/blob/main/tests/CodeBrix.GraphicsCore.Svg.Tests/SvgRetainedSceneGraphTests.cs

  Rebuild from the intermediate model:
    https://github.com/ellisnet/CodeBrix.GraphicsCore/blob/main/tests/CodeBrix.GraphicsCore.Svg.Tests/GfxSvgRebuildFromModelTests.cs

  Animation clock:
    https://github.com/ellisnet/CodeBrix.GraphicsCore/blob/main/tests/CodeBrix.GraphicsCore.Svg.Tests/SvgAnimationClockTests.cs

  Animation controller (SMIL bindings, begin/end, pointer conditions):
    https://github.com/ellisnet/CodeBrix.GraphicsCore/blob/main/tests/CodeBrix.GraphicsCore.Svg.Tests/SvgAnimationControllerTests.cs

  Animation smoke tests:
    https://github.com/ellisnet/CodeBrix.GraphicsCore/blob/main/tests/CodeBrix.GraphicsCore.Svg.Tests/AnimationSmokeTests.cs

  Animation host backend resolution:
    https://github.com/ellisnet/CodeBrix.GraphicsCore/blob/main/tests/CodeBrix.GraphicsCore.Svg.Tests/SvgAnimationHostBackendResolverTests.cs

  Native composition:
    https://github.com/ellisnet/CodeBrix.GraphicsCore/blob/main/tests/CodeBrix.GraphicsCore.Svg.Tests/GfxSvgNativeCompositionTests.cs

  Pointer dispatch (SvgInteractionDispatcher, routing phases, cursors):
    https://github.com/ellisnet/CodeBrix.GraphicsCore/blob/main/tests/CodeBrix.GraphicsCore.Svg.Tests/SvgInteractionDispatcherTests.cs

  pointer-events attribute handling:
    https://github.com/ellisnet/CodeBrix.GraphicsCore/blob/main/tests/CodeBrix.GraphicsCore.Svg.Tests/Model/PointerEventsTests.cs

  Editing extensions (pictures, paths, paints, EditMode):
    https://github.com/ellisnet/CodeBrix.GraphicsCore/blob/main/tests/CodeBrix.GraphicsCore.Svg.Tests/ShimSkia/EditingHelpersTests.cs

  Deep cloning of the drawing model:
    https://github.com/ellisnet/CodeBrix.GraphicsCore/blob/main/tests/CodeBrix.GraphicsCore.Svg.Tests/ShimSkia/CloneCoreTests.cs

  ShimSkia value types (GfxPoint, GfxRect, GfxMatrix, GfxPath, GfxCanvas):
    https://github.com/ellisnet/CodeBrix.GraphicsCore/tree/main/tests/CodeBrix.GraphicsCore.Svg.Tests/ShimSkia

  VectorDrawable loading (and the Android spec cases):
    https://github.com/ellisnet/CodeBrix.GraphicsCore/blob/main/tests/CodeBrix.GraphicsCore.Svg.Tests/VectorDrawableTests.cs
    https://github.com/ellisnet/CodeBrix.GraphicsCore/blob/main/tests/CodeBrix.GraphicsCore.Svg.Tests/Model/VectorDrawableAndroidSpecTests.cs

  SVG document compatibility loading:
    https://github.com/ellisnet/CodeBrix.GraphicsCore/blob/main/tests/CodeBrix.GraphicsCore.Svg.Tests/SvgDocumentCompatibilityLoaderTests.cs

  Marker parsing:
    https://github.com/ellisnet/CodeBrix.GraphicsCore/blob/main/tests/CodeBrix.GraphicsCore.Svg.Tests/SvgMarkerParsingTests.cs

  Opacity and fragment rendering:
    https://github.com/ellisnet/CodeBrix.GraphicsCore/blob/main/tests/CodeBrix.GraphicsCore.Svg.Tests/OpacityRenderingTests.cs
    https://github.com/ellisnet/CodeBrix.GraphicsCore/blob/main/tests/CodeBrix.GraphicsCore.Svg.Tests/StructFragmentRenderingTests.cs

  Painting service and pattern paint resolution:
    https://github.com/ellisnet/CodeBrix.GraphicsCore/blob/main/tests/CodeBrix.GraphicsCore.Svg.Tests/Model/PaintingServiceTests.cs
    https://github.com/ellisnet/CodeBrix.GraphicsCore/blob/main/tests/CodeBrix.GraphicsCore.Svg.Tests/Model/SvgPatternPaintStateResolverTests.cs

  Conditional processing (requiredFeatures / systemLanguage):
    https://github.com/ellisnet/CodeBrix.GraphicsCore/blob/main/tests/CodeBrix.GraphicsCore.Svg.Tests/Model/SvgConditionalProcessingTests.cs

  GfxSkiaModel text/font API and canvas-command handling:
    https://github.com/ellisnet/CodeBrix.GraphicsCore/blob/main/tests/CodeBrix.GraphicsCore.Svg.Tests/GfxSkiaModelTextApiTests.cs
    https://github.com/ellisnet/CodeBrix.GraphicsCore/blob/main/tests/CodeBrix.GraphicsCore.Svg.Tests/GfxSkiaModelDrawTests.cs

  Typeface resolution and fake-bold adjustment:
    https://github.com/ellisnet/CodeBrix.GraphicsCore/blob/main/tests/CodeBrix.GraphicsCore.Svg.Tests/Issue405Tests.cs

  Rendering-conformance suite (resvg):
    https://github.com/ellisnet/CodeBrix.GraphicsCore/blob/main/tests/CodeBrix.GraphicsCore.Svg.Tests/resvgTests.cs

  Missing external SVG font documents (text falls back):
    https://github.com/ellisnet/CodeBrix.GraphicsCore/blob/main/tests/CodeBrix.GraphicsCore.Svg.Tests/SvgFontTextRendererTests.cs

  SVG documents drawn through Graphite onto a 3D frame on the GPU (the svg
  scene of the repository's sample application):
    https://github.com/ellisnet/CodeBrix.GraphicsCore/blob/main/samples/GraphicsCoreDemo/GraphicsCoreDemo.Core/Scenes/SvgScene.cs

To read a file's source directly, fetch the raw URL:
    https://raw.githubusercontent.com/ellisnet/CodeBrix.GraphicsCore/main/tests/CodeBrix.GraphicsCore.Svg.Tests/GfxSvgTests.cs


================================================================================

QUICK REFERENCE CARD
====================

--- Install ---
dotnet add package CodeBrix.GraphicsCore.Svg.ApacheLicenseForever
dotnet add package CodeBrix.GraphicsCore.LinuxX64.ApacheLicenseForever   (per-platform natives)

--- Namespaces ---
using CodeBrix.GraphicsCore.Svg;                    // GfxSvg + everything core
using CodeBrix.GraphicsCore.Svg.ShimSkia;           // GfxPoint/GfxRect/GfxMatrix/...
using CodeBrix.GraphicsCore.Svg.ShimSkia.Editing;   // editing extensions
using CodeBrix.GraphicsCore.Svg.Model;              // ISvgAssetLoader, SvgParameters
using CodeBrix.GraphicsCore.Svg.Model.Services;     // SvgService
using CodeBrix.GraphicsCore.Svg.Model.Editing;      // SvgDocumentEditingExtensions
using CodeBrix.GraphicsCore.Svg.TypefaceProviders;  // font resolution
using CodeBrix.SvgParse;                      // SvgDocument, SvgElement
using CodeBrix.GraphicsCore.Skia;                              // real Skia types

--- Load ---
From file:          GfxSvg.CreateFromFile("path.svg")
From stream:        GfxSvg.CreateFromStream(stream)
From string:        GfxSvg.CreateFromSvg(svgText)
From XmlReader:     GfxSvg.CreateFromXmlReader(reader)
From document:      GfxSvg.CreateFromSvgDocument(doc)
VectorDrawable:     GfxSvg.CreateFromVectorDrawable("path.xml")
Reload:             svg.ReLoad(null)

--- Render ---
Draw to canvas:     canvas.DrawPicture(svg.Picture)
Draw via GfxSvg:    svg.Draw(canvas)
Get picture:        svg.Picture           (CodeBrix.GraphicsCore.Skia.GfxPicture)
Get model:          svg.Model             (ShimSkia.GfxPicture)
Rebuild:            svg.RebuildFromModel()
Wireframe:          svg.Wireframe = true
Skip features:      svg.IgnoreAttributes = DrawAttributes.Filter

--- Export ---
Save raster:        svg.Save("out.png", bg, GfxEncodedImageFormat.Png, 100, 1f, 1f)
To bitmap:          svg.Picture.ToBitmap(bg, sx, sy, colorType, alphaType, cs)
To PDF:             svg.Picture.ToPdf("out.pdf", bg, 1f, 1f)
To SVG:             svg.Picture.ToSvg("out.svg", bg, 1f, 1f)
To XPS:             svg.Picture.ToXps("out.xps", bg, 1f, 1f)

--- Hit Testing (ShimSkia GfxPoint/GfxRect/GfxMatrix) ---
All elements:       svg.HitTestElements(point)
Topmost element:    svg.HitTestTopmostElement(point)
With transform:     svg.HitTestElements(point, canvasMatrix)
Scene nodes:        svg.HitTestSceneNodes(point)
Topmost node:       svg.HitTestTopmostSceneNode(point)
Convert coords:     svg.TryGetPicturePoint(point, matrix, out result)

--- Scene Graph ---
Ensure scene:       svg.TryEnsureRetainedSceneGraph(out scene)
Find node by ID:    svg.TryGetRetainedSceneNodeById("id", out node)
Find node:          svg.TryGetRetainedSceneNode(element, out node)
Render node:        svg.CreateRetainedSceneNodePicture(node)
Mutate:             svg.ApplyRetainedSceneMutationById("id")
Compile by hand:    SvgSceneRuntime.TryCompile(fragment, loader, attrs, out doc)
Flatten:            SvgSceneRenderer.Render(sceneDocument)

--- Animation ---
Has animations:     svg.HasAnimations
Set time:           svg.SetAnimationTime(TimeSpan.FromSeconds(2))
Advance:            svg.AdvanceAnimation(TimeSpan.FromMilliseconds(100))
Reset:              svg.ResetAnimation()
Flush frame:        svg.FlushPendingAnimationFrame()
Pending:            svg.HasPendingAnimationFrame
Clock:              svg.AnimationController.Clock.Seek(time)
Backend choice:     SvgAnimationHostBackendResolver.Resolve(req, caps, hasAnim)

--- Native Composition ---
Supported:          svg.SupportsNativeComposition
Full scene:         svg.TryCreateNativeCompositionScene(out scene)
Frame only:         svg.TryCreateNativeCompositionFrame(out frame)

--- Interaction ---
Create once:        var d = new SvgInteractionDispatcher();
Move/press/release: d.DispatchPointerMoved/Pressed/Released(svg, input)
Wheel/exit:         d.DispatchPointerWheelChanged/Exited(svg, input)
Result:             result.TargetElement / result.Cursor / result.Handled
Observe routing:    d.Dispatched += (s, e) => { e.Handled = true; }
State:              d.HoveredElement / d.PressedElement / d.CapturedElement

--- Editing the model ---
Find commands:      svg.Model.FindCommands<DrawPathCanvasCommand>()
Update paints:      svg.Model.UpdatePaints(pred, upd, EditMode.InPlace)
Update paths:       svg.Model.UpdatePaths(pred, upd)
Walk the DOM:       svg.SourceDocument.TraverseElements()
Restyle the DOM:    svg.SourceDocument.UpdateStyleAttributes(pred, upd)
Then:               svg.RebuildFromModel()

--- Settings ---
Custom fonts:       svg.Settings.TypefaceProviders.Insert(0, provider)
SVG fonts:          svg.Settings.EnableSvgFonts = true
Text references:    svg.Settings.EnableTextReferences = true
Viewport:           svg.Settings.StandaloneViewport = rect

--- Cleanup ---
Dispose:            svg.Dispose()   // or a 'using' declaration
Clone:              var copy = svg.Clone()
Lock:               lock (svg.Sync) { ... }

Target: .NET 10 or later
License: Apache-2.0 AND BSD-3-Clause


================================================================================
END OF AGENT-README
