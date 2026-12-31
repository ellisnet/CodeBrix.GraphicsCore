// Copyright (c) Wiesław Šoltés. All rights reserved.
// Licensed under the MIT license. See LICENSE file in the project root for details.

using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.IO;
using System.Threading;
using System.Xml;
using CodeBrix.GraphicsCore.Svg.Model;
using CodeBrix.GraphicsCore.Svg.Model.Services;
using CodeBrix.GraphicsCore.Svg.ShimSkia;
using CodeBrix.SvgParse;

namespace CodeBrix.GraphicsCore.Svg; //Was previously: namespace Svg.Skia;

/// <summary>Provides SVG loading, rendering, and animation support using CodeBrix.GraphicsCore.Skia.</summary>
public partial class GfxSvg : IDisposable
{
    private enum SourceFormat
    {
        Svg,
        VectorDrawable
    }

    /// <summary>Gets or sets a value indicating whether to cache the original stream for reload support.</summary>
    public static bool CacheOriginalStream { get; set; }

    /// <summary>Creates a <see cref="GfxSvg"/> instance from a stream.</summary>
    /// <param name="stream">The stream containing SVG data.</param>
    /// <param name="parameters">Optional SVG parameters.</param>
    /// <returns>A new <see cref="GfxSvg"/> instance.</returns>
    [RequiresUnreferencedCode("SVG document parsing may use trim-unsafe runtime discovery paths.")]
    public static GfxSvg CreateFromStream(System.IO.Stream stream, SvgParameters? parameters = null)
    {
        var skSvg = new GfxSvg();
        skSvg.Load(stream, parameters);
        return skSvg;
    }

    /// <summary>Creates a <see cref="GfxSvg"/> instance from a stream.</summary>
    /// <param name="stream">The stream containing SVG data.</param>
    /// <returns>A new <see cref="GfxSvg"/> instance.</returns>
    [RequiresUnreferencedCode("SVG document parsing may use trim-unsafe runtime discovery paths.")]
    public static GfxSvg CreateFromStream(System.IO.Stream stream) => CreateFromStream(stream, null);

    /// <summary>Creates a <see cref="GfxSvg"/> instance from a file path.</summary>
    /// <param name="path">The path to the SVG file.</param>
    /// <param name="parameters">Optional SVG parameters.</param>
    /// <returns>A new <see cref="GfxSvg"/> instance.</returns>
    [RequiresUnreferencedCode("SVG document parsing may use trim-unsafe runtime discovery paths.")]
    public static GfxSvg CreateFromFile(string path, SvgParameters? parameters = null)
    {
        var skSvg = new GfxSvg();
        skSvg.Load(path, parameters);
        return skSvg;
    }

    /// <summary>Creates a <see cref="GfxSvg"/> instance from a file path.</summary>
    /// <param name="path">The path to the SVG file.</param>
    /// <returns>A new <see cref="GfxSvg"/> instance.</returns>
    [RequiresUnreferencedCode("SVG document parsing may use trim-unsafe runtime discovery paths.")]
    public static GfxSvg CreateFromFile(string path) => CreateFromFile(path, null);

    /// <summary>Creates a <see cref="GfxSvg"/> instance from a VectorDrawable file.</summary>
    /// <param name="path">The path to the VectorDrawable file.</param>
    /// <param name="parameters">Optional SVG parameters.</param>
    /// <returns>A new <see cref="GfxSvg"/> instance.</returns>
    [RequiresUnreferencedCode("VectorDrawable parsing may use trim-unsafe runtime discovery paths.")]
    public static GfxSvg CreateFromVectorDrawable(string path, SvgParameters? parameters = null)
    {
        var skSvg = new GfxSvg();
        skSvg.LoadVectorDrawable(path, parameters);
        return skSvg;
    }

    /// <summary>Creates a <see cref="GfxSvg"/> instance from a VectorDrawable stream.</summary>
    /// <param name="stream">The stream containing VectorDrawable data.</param>
    /// <param name="parameters">Optional SVG parameters.</param>
    /// <returns>A new <see cref="GfxSvg"/> instance.</returns>
    [RequiresUnreferencedCode("VectorDrawable parsing may use trim-unsafe runtime discovery paths.")]
    public static GfxSvg CreateFromVectorDrawable(System.IO.Stream stream, SvgParameters? parameters = null)
    {
        var skSvg = new GfxSvg();
        skSvg.LoadVectorDrawable(stream, parameters);
        return skSvg;
    }

    /// <summary>Creates a <see cref="GfxSvg"/> instance from a VectorDrawable XML reader.</summary>
    /// <param name="reader">The XML reader containing VectorDrawable data.</param>
    /// <returns>A new <see cref="GfxSvg"/> instance.</returns>
    [RequiresUnreferencedCode("VectorDrawable parsing may use trim-unsafe runtime discovery paths.")]
    public static GfxSvg CreateFromVectorDrawable(XmlReader reader)
    {
        var skSvg = new GfxSvg();
        skSvg.LoadVectorDrawable(reader);
        return skSvg;
    }

    /// <summary>Creates a <see cref="GfxSvg"/> instance from an XML reader.</summary>
    /// <param name="reader">The XML reader containing SVG data.</param>
    /// <returns>A new <see cref="GfxSvg"/> instance.</returns>
    [RequiresUnreferencedCode("SVG document parsing may use trim-unsafe runtime discovery paths.")]
    public static GfxSvg CreateFromXmlReader(XmlReader reader)
    {
        var skSvg = new GfxSvg();
        skSvg.Load(reader);
        return skSvg;
    }

    /// <summary>Creates a <see cref="GfxSvg"/> instance from an SVG string.</summary>
    /// <param name="svg">The SVG markup string.</param>
    /// <returns>A new <see cref="GfxSvg"/> instance.</returns>
    [RequiresUnreferencedCode("SVG document parsing may use trim-unsafe runtime discovery paths.")]
    public static GfxSvg CreateFromSvg(string svg)
    {
        var skSvg = new GfxSvg();
        skSvg.FromSvg(svg);
        return skSvg;
    }

    /// <summary>Creates a <see cref="GfxSvg"/> instance from an SVG document.</summary>
    /// <param name="svgDocument">The SVG document.</param>
    /// <returns>A new <see cref="GfxSvg"/> instance.</returns>
    [RequiresUnreferencedCode("Rendering from an SVG document may use trim-unsafe runtime discovery paths.")]
    public static GfxSvg CreateFromSvgDocument(SvgDocument svgDocument)
    {
        var skSvg = new GfxSvg();
        skSvg.FromSvgDocument(svgDocument);
        return skSvg;
    }

    /// <summary>Creates a Skia picture from an SVG fragment.</summary>
    /// <param name="svgFragment">The SVG fragment to render.</param>
    /// <param name="skiaModel">The Skia model for type conversion.</param>
    /// <param name="assetLoader">The asset loader for resources.</param>
    /// <returns>The rendered Skia picture.</returns>
    public static CodeBrix.GraphicsCore.Skia.GfxPicture ToPicture(SvgFragment svgFragment, GfxSkiaModel skiaModel, ISvgAssetLoader assetLoader)
    {
        var picture = SvgSceneRuntime.CreateModel(
            svgFragment,
            assetLoader,
            DrawAttributes.None,
            GetStandaloneViewport(skiaModel.Settings));
        return skiaModel.ToGfxPicture(picture);
    }

    /// <summary>Draws an SVG fragment directly to a Skia canvas.</summary>
    /// <param name="skCanvas">The target Skia canvas.</param>
    /// <param name="svgFragment">The SVG fragment to draw.</param>
    /// <param name="skiaModel">The Skia model for type conversion.</param>
    /// <param name="assetLoader">The asset loader for resources.</param>
    public static void Draw(CodeBrix.GraphicsCore.Skia.GfxCanvas skCanvas, SvgFragment svgFragment, GfxSkiaModel skiaModel, ISvgAssetLoader assetLoader)
    {
        var picture = SvgSceneRuntime.CreateModel(
            svgFragment,
            assetLoader,
            DrawAttributes.None,
            GetStandaloneViewport(skiaModel.Settings));
        if (picture is { })
        {
            skiaModel.Draw(picture, skCanvas);
        }
    }

    /// <summary>Draws an SVG file directly to a Skia canvas.</summary>
    /// <param name="skCanvas">The target Skia canvas.</param>
    /// <param name="path">The path to the SVG file.</param>
    /// <param name="skiaModel">The Skia model for type conversion.</param>
    /// <param name="assetLoader">The asset loader for resources.</param>
    public static void Draw(CodeBrix.GraphicsCore.Skia.GfxCanvas skCanvas, string path, GfxSkiaModel skiaModel, ISvgAssetLoader assetLoader)
    {
        var svgDocument = SvgService.Open(path, null, SvgExternalResources.IsEnabled(assetLoader));
        if (svgDocument is { })
        {
            Draw(skCanvas, svgDocument, skiaModel, assetLoader);
        }
    }

    private SvgParameters? _originalParameters;
    private string _originalPath;
    private System.IO.Stream _originalStream;
    private Uri _originalBaseUri;
    private SourceFormat _originalSourceFormat;
    private int _activeDraws;
    private SvgDocument _animatedDocument;
    private SvgAnimationFrameState _lastRenderedAnimationFrameState;
    private SvgAnimationFrameState _pendingAnimationFrameState;
    private TimeSpan _lastRenderedAnimationTime = TimeSpan.MinValue;
    private TimeSpan _animationMinimumRenderInterval;

    /// <summary>Gets the synchronization object for thread-safe operations.</summary>
    public object Sync { get; } = new();

    /// <summary>Gets the SVG rendering settings.</summary>
    public GfxSvgSettings Settings { get; }

    /// <summary>Gets the asset loader used for SVG resources.</summary>
    public ISvgAssetLoader AssetLoader { get; }

    /// <summary>Gets the Skia model for type conversions.</summary>
    public GfxSkiaModel SkiaModel { get; }

    /// <summary>Gets the current shim picture model.</summary>
    public GfxPicture Model { get; private set; }

    /// <summary>Gets the loaded SVG document.</summary>
    public SvgDocument SourceDocument { get; private set; }

    /// <summary>Gets the animation controller for SVG animations.</summary>
    public SvgAnimationController AnimationController { get; private set; }

    /// <summary>Gets a value indicating whether the loaded SVG has animations.</summary>
    public bool HasAnimations => AnimationController?.HasAnimations == true;

    /// <summary>Gets the current animation time.</summary>
    public TimeSpan AnimationTime => AnimationController?.Clock.CurrentTime ?? TimeSpan.Zero;

    /// <summary>Gets or sets the minimum interval between animation frame renders.</summary>
    public TimeSpan AnimationMinimumRenderInterval
    {
        get => _animationMinimumRenderInterval;
        set => _animationMinimumRenderInterval = value < TimeSpan.Zero ? TimeSpan.Zero : value;
    }

    /// <summary>Gets a value indicating whether there is a pending animation frame.</summary>
    public bool HasPendingAnimationFrame => _pendingAnimationFrameState is not null;

    /// <summary>Gets the number of dirty animation targets in the last render.</summary>
    public int LastAnimationDirtyTargetCount { get; private set; }

    private CodeBrix.GraphicsCore.Skia.GfxPicture _picture;
    /// <summary>Gets the rendered Skia picture.</summary>
    public virtual CodeBrix.GraphicsCore.Skia.GfxPicture Picture
    {
        get
        {
            CodeBrix.GraphicsCore.Skia.GfxPicture picture;
            GfxPicture model;
            lock (Sync)
            {
                picture = _picture;
                if (picture is { })
                {
                    return picture;
                }

                model = Model;
                if (model is null)
                {
                    return null;
                }
            }

            var newPicture = SkiaModel.ToGfxPicture(model);
            if (newPicture is null)
            {
                return null;
            }

            lock (Sync)
            {
                if (!ReferenceEquals(Model, model))
                {
                    newPicture.Dispose();
                    return _picture;
                }

                if (_picture is { } existing)
                {
                    newPicture.Dispose();
                    return existing;
                }

                _picture = newPicture;
                return newPicture;
            }
        }
        protected set => _picture = value;
    }

    /// <summary>Gets or sets the wireframe rendering picture.</summary>
    public CodeBrix.GraphicsCore.Skia.GfxPicture WireframePicture { get; protected set; }

    private bool _wireframe;
    /// <summary>Gets or sets a value indicating whether to render in wireframe mode.</summary>
    public bool Wireframe
    {
        get => _wireframe;
        set
        {
            _wireframe = value;
            ClearWireframePicture();
        }
    }

    private DrawAttributes _ignoreAttributes;
    /// <summary>Gets or sets which drawing attributes to ignore during rendering.</summary>
    public DrawAttributes IgnoreAttributes
    {
        get => _ignoreAttributes;
        set => _ignoreAttributes = value;
    }

    /// <summary>Clears the cached wireframe picture.</summary>
    public void ClearWireframePicture()
    {
        lock (Sync)
        {
            WaitForDrawsLocked();
            WireframePicture?.Dispose();
            WireframePicture = null;
        }
    }

    /// <summary>Occurs after a draw operation completes.</summary>
    public event EventHandler<GfxSvgDrawEventArgs> OnDraw;

    /// <summary>Occurs when an animation frame changes and the display should be refreshed.</summary>
    public event EventHandler<SvgAnimationFrameChangedEventArgs> AnimationInvalidated;

    /// <summary>Raises the <see cref="OnDraw"/> event.</summary>
    /// <param name="e">The event arguments.</param>
    protected virtual void RaiseOnDraw(GfxSvgDrawEventArgs e)
    {
        OnDraw?.Invoke(this, e);
    }

    /// <summary>Raises the <see cref="AnimationInvalidated"/> event.</summary>
    /// <param name="e">The event arguments.</param>
    protected virtual void RaiseAnimationInvalidated(SvgAnimationFrameChangedEventArgs e)
    {
        AnimationInvalidated?.Invoke(this, e);
    }

    /// <summary>Gets the original SVG parameters used for loading.</summary>
    public SvgParameters? Parameters => _originalParameters;

    /// <summary>Initializes a new instance of the <see cref="GfxSvg"/> class with default settings.</summary>
    public GfxSvg()
    {
        Settings = new GfxSvgSettings();
        SkiaModel = new GfxSkiaModel(Settings);
        AssetLoader = new GfxSkiaSvgAssetLoader(SkiaModel);
    }

    /// <summary>
    /// Rebuilds the Skia picture from the current model.
    /// </summary>
    /// <returns>The rebuilt Skia picture, or null when no model exists.</returns>
    public CodeBrix.GraphicsCore.Skia.GfxPicture RebuildFromModel()
    {
        var model = Model;
        if (model is null)
        {
            lock (Sync)
            {
                WaitForDrawsLocked();
                _picture?.Dispose();
                _picture = null;
                WireframePicture?.Dispose();
                WireframePicture = null;
            }
            return null;
        }

        var rebuilt = SkiaModel.ToGfxPicture(model);
        lock (Sync)
        {
            WaitForDrawsLocked();
            if (!ReferenceEquals(Model, model))
            {
                rebuilt?.Dispose();
                return _picture;
            }

            _picture?.Dispose();
            _picture = rebuilt;
            WireframePicture?.Dispose();
            WireframePicture = null;
        }
        return rebuilt;
    }

    /// <summary>
    /// Creates a deep clone of the current <see cref="GfxSvg"/>, including model and reload data.
    /// </summary>
    /// <returns>A new <see cref="GfxSvg"/> instance with independent state.</returns>
    [RequiresUnreferencedCode("Clone may recreate retained scene and animation state that use TypeDescriptor-based converters.")]
    public GfxSvg Clone()
    {
        var clone = new GfxSvg();

        clone.Settings.AlphaType = Settings.AlphaType;
        clone.Settings.ColorType = Settings.ColorType;
        clone.Settings.SrgbLinear = Settings.SrgbLinear;
        clone.Settings.Srgb = Settings.Srgb;
        clone.Settings.StandaloneViewport = Settings.StandaloneViewport;
        clone.Settings.EnableSvgFonts = Settings.EnableSvgFonts;
        clone.Settings.EnableTextReferences = Settings.EnableTextReferences;
        clone.Settings.EnableExternalResources = Settings.EnableExternalResources;
        clone.Settings.EnableSystemFonts = Settings.EnableSystemFonts;
        clone.Settings.TypefaceProviders = Settings.TypefaceProviders is null
            ? null
            : new List<TypefaceProviders.ITypefaceProvider>(Settings.TypefaceProviders);

        clone.Wireframe = Wireframe;
        clone.IgnoreAttributes = IgnoreAttributes;
        clone.AnimationMinimumRenderInterval = AnimationMinimumRenderInterval;

        clone._originalParameters = _originalParameters;
        clone._originalPath = _originalPath;
        clone._originalBaseUri = _originalBaseUri;
        clone._originalSourceFormat = _originalSourceFormat;

        if (_originalStream is { } originalStream)
        {
            clone._originalStream = new MemoryStream();
            var position = originalStream.Position;
            originalStream.Position = 0;
            originalStream.CopyTo(clone._originalStream);
            clone._originalStream.Position = 0;
            originalStream.Position = position;
        }

        if (Model is { } model)
        {
            clone.Model = model.DeepClone();
        }

        if (SourceDocument?.DeepCopy() is SvgDocument sourceDocumentClone)
        {
            clone.SourceDocument = sourceDocumentClone;
            SvgExternalResources.Share(SourceDocument, sourceDocumentClone);

            if (HasAnimations)
            {
                clone.ReplaceAnimationController(new SvgAnimationController(sourceDocumentClone));
                clone.SetAnimationTime(AnimationTime);
            }
        }

        clone.InvalidateRetainedSceneGraph();
        return clone;
    }

    /// <summary>Loads an SVG document from a stream.</summary>
    /// <param name="stream">The stream containing SVG data.</param>
    /// <param name="parameters">Optional SVG parameters.</param>
    /// <returns>The rendered Skia picture.</returns>
    [RequiresUnreferencedCode("SVG document parsing may use trim-unsafe runtime discovery paths.")]
    public CodeBrix.GraphicsCore.Skia.GfxPicture Load(System.IO.Stream stream, SvgParameters? parameters = null)
    {
        return LoadInternal(stream, parameters, null, SourceFormat.Svg, SvgService.Open);
    }

    /// <summary>Loads an SVG document from a stream.</summary>
    /// <param name="stream">The stream containing SVG data.</param>
    /// <returns>The rendered Skia picture.</returns>
    [RequiresUnreferencedCode("SVG document parsing may use trim-unsafe runtime discovery paths.")]
    public CodeBrix.GraphicsCore.Skia.GfxPicture Load(System.IO.Stream stream) => Load(stream, null);

    /// <summary>Loads an SVG document from a stream with a base URI.</summary>
    /// <param name="stream">The stream containing SVG data.</param>
    /// <param name="parameters">Optional SVG parameters.</param>
    /// <param name="baseUri">The base URI for resolving relative references: an absolute one, or a path that begins at the root.</param>
    /// <returns>The rendered Skia picture.</returns>
    [RequiresUnreferencedCode("SVG document parsing may use trim-unsafe runtime discovery paths.")]
    public CodeBrix.GraphicsCore.Skia.GfxPicture Load(System.IO.Stream stream, SvgParameters? parameters, Uri baseUri)
    {
        return LoadInternal(stream, parameters, baseUri, SourceFormat.Svg, SvgService.Open);
    }

    /// <summary>Loads an SVG document from a file path.</summary>
    /// <param name="path">The path to the SVG file.</param>
    /// <param name="parameters">Optional SVG parameters.</param>
    /// <returns>The rendered Skia picture.</returns>
    [RequiresUnreferencedCode("SVG document parsing may use trim-unsafe runtime discovery paths.")]
    public CodeBrix.GraphicsCore.Skia.GfxPicture Load(string path, SvgParameters? parameters = null)
    {
        return LoadPath(path, parameters, SourceFormat.Svg, (p, q) => SvgService.Open(p, q, Settings.EnableExternalResources));
    }

    /// <summary>Loads an SVG document from a file path.</summary>
    /// <param name="path">The path to the SVG file.</param>
    /// <returns>The rendered Skia picture.</returns>
    [RequiresUnreferencedCode("SVG document parsing may use trim-unsafe runtime discovery paths.")]
    public CodeBrix.GraphicsCore.Skia.GfxPicture Load(string path) => Load(path, null);

    /// <summary>Loads an SVG document from an XML reader.</summary>
    /// <param name="reader">The XML reader containing SVG data.</param>
    /// <returns>The rendered Skia picture.</returns>
    [RequiresUnreferencedCode("SVG document parsing may use trim-unsafe runtime discovery paths.")]
    public CodeBrix.GraphicsCore.Skia.GfxPicture Load(XmlReader reader)
    {
        return LoadReader(reader, SourceFormat.Svg, r => SvgService.Open(r, Settings.EnableExternalResources));
    }

    /// <summary>Loads a VectorDrawable from a stream.</summary>
    /// <param name="stream">The stream containing VectorDrawable data.</param>
    /// <param name="parameters">Optional SVG parameters.</param>
    /// <returns>The rendered Skia picture.</returns>
    [RequiresUnreferencedCode("VectorDrawable parsing may use trim-unsafe runtime discovery paths.")]
    public CodeBrix.GraphicsCore.Skia.GfxPicture LoadVectorDrawable(System.IO.Stream stream, SvgParameters? parameters = null)
    {
        return LoadInternal(stream, parameters, null, SourceFormat.VectorDrawable, SvgService.OpenVectorDrawable);
    }

    /// <summary>Loads a VectorDrawable from a file path.</summary>
    /// <param name="path">The path to the VectorDrawable file.</param>
    /// <param name="parameters">Optional SVG parameters.</param>
    /// <returns>The rendered Skia picture.</returns>
    [RequiresUnreferencedCode("VectorDrawable parsing may use trim-unsafe runtime discovery paths.")]
    public CodeBrix.GraphicsCore.Skia.GfxPicture LoadVectorDrawable(string path, SvgParameters? parameters = null)
    {
        return LoadPath(path, parameters, SourceFormat.VectorDrawable, SvgService.OpenVectorDrawable);
    }

    /// <summary>Loads a VectorDrawable from an XML reader.</summary>
    /// <param name="reader">The XML reader containing VectorDrawable data.</param>
    /// <returns>The rendered Skia picture.</returns>
    [RequiresUnreferencedCode("VectorDrawable parsing may use trim-unsafe runtime discovery paths.")]
    public CodeBrix.GraphicsCore.Skia.GfxPicture LoadVectorDrawable(XmlReader reader)
    {
        return LoadReader(reader, SourceFormat.VectorDrawable, SvgService.OpenVectorDrawable);
    }

    [RequiresUnreferencedCode("Calls Svg.Skia.GfxSvg.LoadSvgDocument(SvgDocument, Uri)")]
    private CodeBrix.GraphicsCore.Skia.GfxPicture LoadInternal(
        System.IO.Stream stream,
        SvgParameters? parameters,
        Uri baseUri,
        SourceFormat sourceFormat,
        Func<System.IO.Stream, SvgParameters?, SvgDocument> loader)
    {
        SvgDocument svgDocument;

        if (CacheOriginalStream)
        {
            if (_originalStream != stream)
            {
                _originalStream?.Dispose();
                _originalStream = new System.IO.MemoryStream();
                stream.CopyTo(_originalStream);
            }

            _originalPath = null;
            _originalParameters = parameters;
            _originalBaseUri = baseUri;
            _originalSourceFormat = sourceFormat;
            _originalStream.Position = 0;

            svgDocument = loader(_originalStream, parameters);
        }
        else
        {
            _originalPath = null;
            _originalParameters = parameters;
            _originalBaseUri = baseUri;
            _originalSourceFormat = sourceFormat;
            _originalStream?.Dispose();
            _originalStream = null;
            svgDocument = loader(stream, parameters);
        }

        return LoadSvgDocument(svgDocument, baseUri);
    }

    [RequiresUnreferencedCode("Calls Svg.Skia.GfxSvg.LoadSvgDocument(SvgDocument, Uri)")]
    private CodeBrix.GraphicsCore.Skia.GfxPicture LoadPath(
        string path,
        SvgParameters? parameters,
        SourceFormat sourceFormat,
        Func<string, SvgParameters?, SvgDocument> loader)
    {
        if (path is null)
        {
            return null;
        }

        _originalPath = path;
        _originalParameters = parameters;
        _originalBaseUri = null;
        _originalSourceFormat = sourceFormat;
        _originalStream?.Dispose();
        _originalStream = null;

        return LoadSvgDocument(loader(path, parameters));
    }

    [RequiresUnreferencedCode("Calls Svg.Skia.GfxSvg.LoadSvgDocument(SvgDocument, Uri)")]
    private CodeBrix.GraphicsCore.Skia.GfxPicture LoadReader(
        XmlReader reader,
        SourceFormat sourceFormat,
        Func<XmlReader, SvgDocument> loader)
    {
        _originalPath = null;
        _originalParameters = null;
        _originalBaseUri = null;
        _originalSourceFormat = sourceFormat;
        _originalStream?.Dispose();
        _originalStream = null;

        return LoadSvgDocument(loader(reader));
    }

    [RequiresUnreferencedCode("Calls Svg.Skia.SvgAnimationController.SvgAnimationController(SvgDocument)")]
    private CodeBrix.GraphicsCore.Skia.GfxPicture LoadSvgDocument(SvgDocument svgDocument, Uri baseUri = null)
    {
        if (svgDocument is null)
        {
            return null;
        }

        if (baseUri is { })
        {
            svgDocument.BaseUri = baseUri;
        }

        SvgExternalResources.Begin(svgDocument);
        SvgExternalResources.Use(svgDocument, AssetLoader);

        SourceDocument = svgDocument;
        ClearAnimationRenderState();
        InvalidateRetainedSceneGraph();

        var animationController = new SvgAnimationController(svgDocument);
        if (animationController.HasAnimations)
        {
            ReplaceAnimationController(animationController);
            _ = RenderAnimationFrame(animationController.EvaluateFrameState(TimeSpan.Zero), raiseInvalidation: false, bypassThrottle: true);
            return Picture;
        }

        animationController.Dispose();
        ReplaceAnimationController(null);

        return RenderSvgDocument(svgDocument);
    }

    /// <summary>Reloads the SVG from the originally cached stream or path with new parameters.</summary>
    /// <param name="parameters">The new SVG parameters to apply.</param>
    /// <returns>The rendered Skia picture, or <c>null</c> if reloading fails.</returns>
    [RequiresUnreferencedCode("Reloading may reparse cached SVG or VectorDrawable content through trim-unsafe runtime discovery paths.")]
    public CodeBrix.GraphicsCore.Skia.GfxPicture ReLoad(SvgParameters? parameters)
    {
        if (!CacheOriginalStream)
        {
            throw new ArgumentException($"Enable {nameof(CacheOriginalStream)} feature toggle to enable reload feature.");
        }

        string originalPath;
        System.IO.Stream originalStream;
        Uri originalBaseUri;
        SourceFormat originalSourceFormat;

        lock (Sync)
        {
            _originalParameters = parameters;
            originalPath = _originalPath;
            originalStream = _originalStream;
            originalBaseUri = _originalBaseUri;
            originalSourceFormat = _originalSourceFormat;
        }

        Reset();

        if (originalStream == null)
        {
            return originalSourceFormat == SourceFormat.VectorDrawable
                ? LoadVectorDrawable(originalPath, parameters)
                : Load(originalPath, parameters);
        }

        originalStream.Position = 0;

        return originalSourceFormat == SourceFormat.VectorDrawable
            ? LoadInternal(originalStream, parameters, originalBaseUri, SourceFormat.VectorDrawable, SvgService.OpenVectorDrawable)
            : LoadInternal(originalStream, parameters, originalBaseUri, SourceFormat.Svg, SvgService.Open);
    }

    /// <summary>Loads and renders an SVG from an SVG markup string.</summary>
    /// <param name="svg">The SVG markup string.</param>
    /// <returns>The rendered Skia picture, or <c>null</c> on failure.</returns>
    [RequiresUnreferencedCode("SVG document parsing may use trim-unsafe runtime discovery paths.")]
    public CodeBrix.GraphicsCore.Skia.GfxPicture FromSvg(string svg)
    {
        var svgDocument = SvgService.FromSvg(svg);
        return LoadSvgDocument(svgDocument);
    }

    /// <summary>Loads and renders a VectorDrawable from an XML markup string.</summary>
    /// <param name="xml">The VectorDrawable XML markup string.</param>
    /// <returns>The rendered Skia picture, or <c>null</c> on failure.</returns>
    [RequiresUnreferencedCode("VectorDrawable parsing may use trim-unsafe runtime discovery paths.")]
    public CodeBrix.GraphicsCore.Skia.GfxPicture FromVectorDrawable(string xml)
    {
        var svgDocument = SvgService.FromVectorDrawable(xml);
        return LoadSvgDocument(svgDocument);
    }

    /// <summary>Renders an already-parsed SVG document.</summary>
    /// <param name="svgDocument">The SVG document to render.</param>
    /// <returns>The rendered Skia picture, or <c>null</c> on failure.</returns>
    [RequiresUnreferencedCode("Rendering from an SVG document may use trim-unsafe runtime discovery paths.")]
    public CodeBrix.GraphicsCore.Skia.GfxPicture FromSvgDocument(SvgDocument svgDocument)
    {
        return LoadSvgDocument(svgDocument);
    }

    /// <summary>Seeks the animation to the specified time.</summary>
    /// <param name="time">The time to seek to.</param>
    public void SetAnimationTime(TimeSpan time)
    {
        AnimationController?.Clock.Seek(time);
    }

    /// <summary>Advances the animation by the specified time delta.</summary>
    /// <param name="delta">The time delta to advance by.</param>
    public void AdvanceAnimation(TimeSpan delta)
    {
        AnimationController?.Clock.AdvanceBy(delta);
    }

    /// <summary>Resets the animation to its initial state.</summary>
    public void ResetAnimation()
    {
        AnimationController?.Reset();
    }

    /// <summary>Notifies the animation controller of a pointer event and refreshes the current frame.</summary>
    /// <param name="element">The SVG element that received the pointer event.</param>
    /// <param name="eventType">The type of pointer event.</param>
    /// <returns><c>true</c> if the event was recorded and the frame refreshed; otherwise, <c>false</c>.</returns>
    public bool NotifyPointerEvent(SvgElement element, SvgPointerEventType eventType)
    {
        if (!RecordAnimationPointerEvent(element, eventType))
        {
            return false;
        }

        RefreshCurrentAnimationFrame(bypassThrottle: true);
        return true;
    }

    /// <summary>Flushes the pending animation frame if one exists, rendering it immediately.</summary>
    /// <returns><c>true</c> if a pending frame was rendered; otherwise, <c>false</c>.</returns>
    public bool FlushPendingAnimationFrame()
    {
        if (_pendingAnimationFrameState is not { } pendingFrameState)
        {
            return false;
        }

        return RenderAnimationFrame(pendingFrameState, raiseInvalidation: true, bypassThrottle: true);
    }

    /// <summary>Saves the current picture as an encoded image to the specified stream.</summary>
    /// <param name="stream">The stream to write the image to.</param>
    /// <param name="background">The background color for the image.</param>
    /// <param name="format">The image encoding format.</param>
    /// <param name="quality">The encoding quality (0-100).</param>
    /// <param name="scaleX">The horizontal scale factor.</param>
    /// <param name="scaleY">The vertical scale factor.</param>
    /// <returns><c>true</c> if the image was saved successfully; otherwise, <c>false</c>.</returns>
    public bool Save(System.IO.Stream stream, CodeBrix.GraphicsCore.Skia.GfxColor background, CodeBrix.GraphicsCore.Skia.GfxEncodedImageFormat format = CodeBrix.GraphicsCore.Skia.GfxEncodedImageFormat.Png, int quality = 100, float scaleX = 1f, float scaleY = 1f)
    {
        if (Picture is { })
        {
            if (Picture.ToImage(stream, background, format, quality, scaleX, scaleY, CodeBrix.GraphicsCore.Skia.GfxColorType.Rgba8888, CodeBrix.GraphicsCore.Skia.GfxAlphaType.Premul, Settings.Srgb))
            {
                return true;
            }
        }

        return TrySaveBlankModelImage(stream, background, format, quality, scaleX, scaleY);
    }

    /// <summary>Saves the current picture as an encoded image to the specified file path.</summary>
    /// <param name="path">The file path to write the image to.</param>
    /// <param name="background">The background color for the image.</param>
    /// <param name="format">The image encoding format.</param>
    /// <param name="quality">The encoding quality (0-100).</param>
    /// <param name="scaleX">The horizontal scale factor.</param>
    /// <param name="scaleY">The vertical scale factor.</param>
    /// <returns><c>true</c> if the image was saved successfully; otherwise, <c>false</c>.</returns>
    /// <remarks>
    /// The image is encoded in memory first and the file is created only when encoding succeeds, so a
    /// failure (for example an encoding format Skia cannot write) creates no file and leaves an
    /// existing file at <paramref name="path"/> untouched.
    /// </remarks>
    public bool Save(string path, CodeBrix.GraphicsCore.Skia.GfxColor background, CodeBrix.GraphicsCore.Skia.GfxEncodedImageFormat format = CodeBrix.GraphicsCore.Skia.GfxEncodedImageFormat.Png, int quality = 100, float scaleX = 1f, float scaleY = 1f)
    {
        using var encoded = new System.IO.MemoryStream();
        if (!Save(encoded, background, format, quality, scaleX, scaleY))
        {
            return false;
        }

        using var stream = System.IO.File.Open(path, System.IO.FileMode.Create, System.IO.FileAccess.Write, System.IO.FileShare.None);
        encoded.WriteTo(stream);
        return true;
    }

    private bool TrySaveBlankModelImage(System.IO.Stream stream, CodeBrix.GraphicsCore.Skia.GfxColor background, CodeBrix.GraphicsCore.Skia.GfxEncodedImageFormat format, int quality, float scaleX, float scaleY)
    {
        GfxPicture model;
        lock (Sync)
        {
            model = Model;
        }

        if (model is null)
        {
            return false;
        }

        var cullRect = model.CullRect;
        var (width, height) = GfxPictureExtensions.GetSize(new CodeBrix.GraphicsCore.Skia.GfxRect(cullRect.Left, cullRect.Top, cullRect.Right, cullRect.Bottom), scaleX, scaleY);
        if (!(width > 0) || !(height > 0))
        {
            return false;
        }

        var imageInfo = new CodeBrix.GraphicsCore.Skia.GfxImageInfo((int)width, (int)height, CodeBrix.GraphicsCore.Skia.GfxColorType.Rgba8888, CodeBrix.GraphicsCore.Skia.GfxAlphaType.Premul, Settings.Srgb);
        using var bitmap = new CodeBrix.GraphicsCore.Skia.GfxBitmap(imageInfo);
        using var canvas = new CodeBrix.GraphicsCore.Skia.GfxCanvas(bitmap);
        canvas.Clear(background);

        using var image = CodeBrix.GraphicsCore.Skia.GfxImage.FromBitmap(bitmap);
        using var data = image.Encode(format, quality);
        if (data is null)
        {
            return false;
        }

        data.SaveTo(stream);
        return true;
    }

    /// <summary>Draws the SVG picture onto the specified canvas.</summary>
    /// <param name="canvas">The canvas to draw on.</param>
    public void Draw(CodeBrix.GraphicsCore.Skia.GfxCanvas canvas)
    {
        BeginDraw();
        try
        {
            canvas.Save();
            if (Wireframe && Model is { })
            {
                var wireframePicture = WireframePicture;
                if (wireframePicture is null && Model is { } model)
                {
                    var newWireframe = SkiaModel.ToWireframePicture(model);
                    lock (Sync)
                    {
                        if (WireframePicture is null)
                        {
                            WireframePicture = newWireframe;
                        }
                        else
                        {
                            newWireframe?.Dispose();
                        }
                        wireframePicture = WireframePicture;
                    }
                }

                if (wireframePicture is { })
                {
                    canvas.DrawPicture(wireframePicture);
                }
            }
            else if (!TryDrawAnimationLayers(canvas))
            {
                var picture = Picture;
                if (picture is null)
                {
                    canvas.Restore();
                    return;
                }

                canvas.DrawPicture(picture);
            }
            canvas.Restore();
        }
        finally
        {
            EndDraw();
        }

        RaiseOnDraw(new GfxSvgDrawEventArgs(canvas));
    }

    private void Reset()
    {
        ReplaceAnimationController(null);
        SourceDocument = null;
        ClearAnimationRenderState();

        lock (Sync)
        {
            WaitForDrawsLocked();
            Model = null;

            _picture?.Dispose();
            _picture = null;

            WireframePicture?.Dispose();
            WireframePicture = null;
        }

        InvalidateRetainedSceneGraph();
    }

    /// <summary>Releases all resources used by this <see cref="GfxSvg"/> instance.</summary>
    public void Dispose()
    {
        Reset();
        _originalStream?.Dispose();
    }

    private void BeginDraw()
    {
        lock (Sync)
        {
            _activeDraws++;
        }
    }

    private void EndDraw()
    {
        lock (Sync)
        {
            if (_activeDraws > 0 && --_activeDraws == 0)
            {
                Monitor.PulseAll(Sync);
            }
        }
    }

    private void WaitForDrawsLocked()
    {
        while (_activeDraws > 0)
        {
            Monitor.Wait(Sync);
        }
    }

    private CodeBrix.GraphicsCore.Skia.GfxPicture RenderSvgDocument(SvgDocument svgDocument, bool invalidateRetainedSceneGraph = true)
    {
        DisableAnimationLayerCaching();

        if (!SvgSceneRuntime.TryCompileInLoad(svgDocument, AssetLoader, _ignoreAttributes, GetStandaloneViewport(), out var sceneDocument) ||
            sceneDocument is null)
        {
            return null;
        }

        if (invalidateRetainedSceneGraph)
        {
            lock (Sync)
            {
                _retainedSceneGraph = sceneDocument;
                _retainedSceneGraphDirty = false;
            }
        }

        return RenderRetainedSceneDocument(sceneDocument) ? Picture : null;
    }

    private bool RenderRetainedSceneDocument(SvgSceneDocument sceneDocument)
    {
        var model = sceneDocument.CreateModel();
        if (model is null)
        {
            return false;
        }

        var picture = SkiaModel.ToGfxPicture(model);
        if (picture is null)
        {
            return false;
        }

        lock (Sync)
        {
            WaitForDrawsLocked();

            Model = model;

            _picture?.Dispose();
            _picture = picture;

            WireframePicture?.Dispose();
            WireframePicture = null;
        }

        return true;
    }

    private bool TryRenderCurrentAnimatedDocumentRetained()
    {
        SvgDocument currentDocument;

        lock (Sync)
        {
            currentDocument = _animatedDocument ?? SourceDocument;
        }

        if (currentDocument is null)
        {
            return false;
        }

        if (!SvgSceneRuntime.TryCompileInLoad(currentDocument, AssetLoader, IgnoreAttributes, GetStandaloneViewport(), out var sceneDocument) ||
            sceneDocument is null)
        {
            return false;
        }

        lock (Sync)
        {
            _retainedSceneGraph = sceneDocument;
            _retainedSceneGraphDirty = false;
        }

        return RenderRetainedSceneDocument(sceneDocument);
    }

    private void ReplaceAnimationController(SvgAnimationController controller)
    {
        if (AnimationController is { } existing)
        {
            existing.FrameChanged -= OnAnimationFrameChanged;
            existing.Dispose();
        }

        AnimationController = controller;

        if (controller is { })
        {
            controller.FrameChanged += OnAnimationFrameChanged;
        }
    }

    private void OnAnimationFrameChanged(object sender, SvgAnimationFrameChangedEventArgs e)
    {
        if (!ReferenceEquals(sender, AnimationController) || SourceDocument is null || AnimationController is null)
        {
            return;
        }

        _ = RenderAnimationFrame(e.Time, raiseInvalidation: true, bypassThrottle: false);
    }

    internal bool RecordAnimationPointerEvent(SvgElement element, SvgPointerEventType eventType)
    {
        return AnimationController?.RecordPointerEvent(element, eventType) == true;
    }

    internal void RefreshCurrentAnimationFrame(bool bypassThrottle = false)
    {
        _ = RenderAnimationFrame(AnimationTime, raiseInvalidation: true, bypassThrottle: bypassThrottle);
    }

    private void ClearAnimationRenderState()
    {
        DisableAnimationLayerCaching();
        InvalidateNativeCompositionState();
        _animatedDocument = null;
        _lastRenderedAnimationFrameState = null;
        _pendingAnimationFrameState = null;
        _lastRenderedAnimationTime = TimeSpan.MinValue;
        LastAnimationDirtyTargetCount = 0;
    }

    private bool RenderAnimationFrame(TimeSpan time, bool raiseInvalidation, bool bypassThrottle)
    {
        if (SourceDocument is null || AnimationController is null)
        {
            return false;
        }

        return RenderAnimationFrame(AnimationController.EvaluateFrameState(time), raiseInvalidation, bypassThrottle);
    }

    private bool RenderAnimationFrame(SvgAnimationFrameState frameState, bool raiseInvalidation, bool bypassThrottle)
    {
        if (SourceDocument is null || AnimationController is null)
        {
            return false;
        }

        if (_lastRenderedAnimationFrameState is { } lastRenderedFrameState &&
            frameState.IsEquivalentTo(lastRenderedFrameState))
        {
            _pendingAnimationFrameState = null;
            LastAnimationDirtyTargetCount = 0;
            return false;
        }

        if (!bypassThrottle &&
            AnimationMinimumRenderInterval > TimeSpan.Zero &&
            _lastRenderedAnimationFrameState is not null &&
            _lastRenderedAnimationTime != TimeSpan.MinValue &&
            (frameState.Time - _lastRenderedAnimationTime).Duration() < AnimationMinimumRenderInterval)
        {
            _pendingAnimationFrameState = frameState;
            LastAnimationDirtyTargetCount = frameState.GetDirtyTargetCount(_lastRenderedAnimationFrameState);
            return false;
        }

        if (_animatedDocument is null)
        {
            _animatedDocument = AnimationController.CreateAnimatedDocument(frameState);
            LastAnimationDirtyTargetCount = frameState.Count;
        }
        else
        {
            LastAnimationDirtyTargetCount = frameState.GetDirtyTargetCount(_lastRenderedAnimationFrameState);
            AnimationController.ApplyFrameState(_animatedDocument, frameState, _lastRenderedAnimationFrameState);
        }

        var retainedSceneReady = TryPrepareRetainedSceneGraphForAnimationFrame(frameState, _lastRenderedAnimationFrameState, out var retainedSceneDocument);
        var rendered = false;
        if (retainedSceneReady &&
            retainedSceneDocument is not null &&
            (UsesAnimationLayerCaching || TryInitializeAnimationLayerCaching(retainedSceneDocument)))
        {
            rendered = TryRenderAnimationLayerFrame(retainedSceneDocument, frameState, _lastRenderedAnimationFrameState);
            if (!rendered)
            {
                DisableAnimationLayerCaching();
            }
        }

        if (!rendered)
        {
            rendered = retainedSceneReady &&
                       retainedSceneDocument is not null &&
                       RenderRetainedSceneDocument(retainedSceneDocument);
        }

        if (!rendered)
        {
            rendered = TryRenderCurrentAnimatedDocumentRetained();
        }

        if (!rendered)
        {
            return false;
        }

        _lastRenderedAnimationFrameState = frameState;
        _lastRenderedAnimationTime = frameState.Time;
        _pendingAnimationFrameState = null;

        if (raiseInvalidation)
        {
            RaiseAnimationInvalidated(new SvgAnimationFrameChangedEventArgs(frameState.Time));
        }

        return true;
    }

    private GfxRect GetStandaloneViewport()
    {
        return GetStandaloneViewport(Settings);
    }

    private static GfxRect GetStandaloneViewport(GfxSvgSettings settings)
    {
        var standaloneViewport = settings.StandaloneViewport;
        if (standaloneViewport is null || standaloneViewport.Value.Width <= 0f || standaloneViewport.Value.Height <= 0f)
        {
            return GfxRect.Empty;
        }

        return GfxRect.Create(
            standaloneViewport.Value.Left,
            standaloneViewport.Value.Top,
            standaloneViewport.Value.Width,
            standaloneViewport.Value.Height);
    }
}
