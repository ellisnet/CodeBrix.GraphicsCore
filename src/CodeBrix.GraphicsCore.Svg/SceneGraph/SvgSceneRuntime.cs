using System;
using CodeBrix.GraphicsCore.Svg.Model;
using CodeBrix.GraphicsCore.Svg.Model.Services;
using CodeBrix.GraphicsCore.Svg.ShimSkia;
using CodeBrix.SvgParse;

namespace CodeBrix.GraphicsCore.Svg; //Was previously: namespace Svg.Skia;

/// <summary>
/// Provides high-level methods for compiling SVG fragments into scene documents and picture models.
/// </summary>
public static class SvgSceneRuntime
{
    /// <summary>
    /// Attempts to compile an SVG fragment into a scene document.
    /// </summary>
    /// <param name="sourceFragment">The SVG fragment to compile.</param>
    /// <param name="assetLoader">The asset loader for resolving external resources.</param>
    /// <param name="ignoreAttributes">The draw attributes to ignore during compilation.</param>
    /// <param name="sceneDocument">When this method returns, contains the compiled scene document if successful.</param>
    /// <returns><see langword="true"/> if compilation succeeded; otherwise, <see langword="false"/>.</returns>
    public static bool TryCompile(
        SvgFragment sourceFragment,
        ISvgAssetLoader assetLoader,
        DrawAttributes ignoreAttributes,
        out SvgSceneDocument sceneDocument)
    {
        return TryCompile(sourceFragment, assetLoader, ignoreAttributes, GfxRect.Empty, out sceneDocument);
    }

    /// <summary>
    /// Attempts to compile an SVG fragment into a scene document using the specified viewport.
    /// </summary>
    /// <param name="sourceFragment">The SVG fragment to compile.</param>
    /// <param name="assetLoader">The asset loader for resolving external resources.</param>
    /// <param name="ignoreAttributes">The draw attributes to ignore during compilation.</param>
    /// <param name="standaloneDocumentViewport">The viewport rectangle for standalone document rendering.</param>
    /// <param name="sceneDocument">When this method returns, contains the compiled scene document if successful.</param>
    /// <returns><see langword="true"/> if compilation succeeded; otherwise, <see langword="false"/>.</returns>
    public static bool TryCompile(
        SvgFragment sourceFragment,
        ISvgAssetLoader assetLoader,
        DrawAttributes ignoreAttributes,
        GfxRect standaloneDocumentViewport,
        out SvgSceneDocument sceneDocument)
    {
        // Every call of the application is a load of its own.
        SvgExternalResources.Begin(sourceFragment as SvgDocument ?? sourceFragment?.OwnerDocument);
        return TryCompileInLoad(sourceFragment, assetLoader, ignoreAttributes, standaloneDocumentViewport, out sceneDocument);
    }

    // For GfxSvg, which begins the load itself and may compile several times in it.
    internal static bool TryCompileInLoad(
        SvgFragment sourceFragment,
        ISvgAssetLoader assetLoader,
        DrawAttributes ignoreAttributes,
        GfxRect standaloneDocumentViewport,
        out SvgSceneDocument sceneDocument)
    {
        sceneDocument = null;

        if (sourceFragment is null)
        {
            return false;
        }

        if (sourceFragment is SvgDocument sourceDocument)
        {
            var documentViewport = GetInitialViewport(sourceDocument, standaloneDocumentViewport);
            var rootViewport = SvgService.GetRootCompilationViewport(sourceDocument, GetStandaloneViewport(sourceDocument, standaloneDocumentViewport), documentViewport);
            if (!SvgSceneCompiler.TryCompileInLoad(sourceDocument, documentViewport, rootViewport, assetLoader, ignoreAttributes, out sceneDocument) ||
                sceneDocument is null)
            {
                return false;
            }

            if (!NeedsViewportNormalization(sourceDocument, documentViewport))
            {
                return true;
            }

            var documentRenderableBounds = SvgSceneNodeBoundsService.GetPixelAlignedBounds(
                SvgSceneNodeBoundsService.GetRenderablePaintBounds(sceneDocument.Root));
            if (documentRenderableBounds.IsEmpty || documentRenderableBounds.Equals(documentViewport))
            {
                return true;
            }

            return SvgSceneCompiler.TryCompileInLoad(sourceDocument, documentRenderableBounds, assetLoader, ignoreAttributes, out sceneDocument);
        }

        var viewport = GetInitialViewport(sourceFragment, standaloneDocumentViewport);
        if (!SvgSceneCompiler.TryCompileFragment(sourceFragment, viewport, SvgService.GetRootCompilationViewport(sourceFragment, GfxRect.Empty, viewport), assetLoader, ignoreAttributes, out sceneDocument) ||
            sceneDocument is null)
        {
            return false;
        }

        if (!NeedsViewportNormalization(sourceFragment, viewport))
        {
            return true;
        }

        var renderableBounds = SvgSceneNodeBoundsService.GetPixelAlignedBounds(
            SvgSceneNodeBoundsService.GetRenderablePaintBounds(sceneDocument.Root));
        if (renderableBounds.IsEmpty || renderableBounds.Equals(viewport))
        {
            return true;
        }

        return SvgSceneCompiler.TryCompileFragment(sourceFragment, renderableBounds, renderableBounds, assetLoader, ignoreAttributes, out sceneDocument);
    }

    /// <summary>
    /// Creates a <see cref="GfxPicture"/> model from the specified SVG fragment.
    /// </summary>
    /// <param name="sourceFragment">The SVG fragment to render.</param>
    /// <param name="assetLoader">The asset loader for resolving external resources.</param>
    /// <param name="ignoreAttributes">The draw attributes to ignore during rendering.</param>
    /// <returns>A <see cref="GfxPicture"/> representing the rendered SVG, or <see langword="null"/> if compilation fails.</returns>
    public static GfxPicture CreateModel(
        SvgFragment sourceFragment,
        ISvgAssetLoader assetLoader,
        DrawAttributes ignoreAttributes = DrawAttributes.None)
    {
        return CreateModel(sourceFragment, assetLoader, ignoreAttributes, GfxRect.Empty);
    }

    /// <summary>
    /// Creates a <see cref="GfxPicture"/> model from the specified SVG fragment using the given viewport.
    /// </summary>
    /// <param name="sourceFragment">The SVG fragment to render.</param>
    /// <param name="assetLoader">The asset loader for resolving external resources.</param>
    /// <param name="ignoreAttributes">The draw attributes to ignore during rendering.</param>
    /// <param name="standaloneDocumentViewport">The viewport rectangle for standalone document rendering.</param>
    /// <returns>A <see cref="GfxPicture"/> representing the rendered SVG, or <see langword="null"/> if compilation fails.</returns>
    public static GfxPicture CreateModel(
        SvgFragment sourceFragment,
        ISvgAssetLoader assetLoader,
        DrawAttributes ignoreAttributes,
        GfxRect standaloneDocumentViewport)
    {
        return TryCompile(sourceFragment, assetLoader, ignoreAttributes, standaloneDocumentViewport, out var sceneDocument) && sceneDocument is not null
            ? sceneDocument.CreateModel()
            : null;
    }

    private static GfxRect GetInitialViewport(SvgFragment fragment, GfxRect standaloneDocumentViewport)
    {
        var standaloneViewport = GetStandaloneViewport(fragment, standaloneDocumentViewport);
        var size = fragment.Parent is null
            ? SvgService.GetDimensions(fragment, standaloneViewport)
            : SvgService.GetExactDimensions(fragment, standaloneViewport);
        var bounds = GfxRect.Create(size);
        if (!bounds.IsEmpty)
        {
            return bounds;
        }

        if (fragment.ViewBox.Width > 0f && fragment.ViewBox.Height > 0f)
        {
            return GfxRect.Create(
                fragment.ViewBox.MinX,
                fragment.ViewBox.MinY,
                fragment.ViewBox.Width,
                fragment.ViewBox.Height);
        }

        if (fragment is not SvgDocument && fragment.OwnerDocument is { } ownerDocument)
        {
            var ownerSize = SvgService.GetDimensions(ownerDocument);
            var ownerBounds = GfxRect.Create(ownerSize);
            if (!ownerBounds.IsEmpty)
            {
                return ownerBounds;
            }

            if (ownerDocument.ViewBox.Width > 0f && ownerDocument.ViewBox.Height > 0f)
            {
                return GfxRect.Create(
                    ownerDocument.ViewBox.MinX,
                    ownerDocument.ViewBox.MinY,
                    ownerDocument.ViewBox.Width,
                    ownerDocument.ViewBox.Height);
            }
        }

        return GfxRect.Create(0f, 0f, 1f, 1f);
    }

    private static GfxRect GetStandaloneViewport(SvgFragment fragment, GfxRect standaloneDocumentViewport)
    {
        if (fragment is not SvgDocument document ||
            (document.Width.Type != SvgUnitType.Percentage && document.Height.Type != SvgUnitType.Percentage) ||
            standaloneDocumentViewport.IsEmpty)
        {
            return GfxRect.Empty;
        }

        // Percentages are of its size.
        //was previously: the rectangle itself, whose left and top were added to the size
        return GfxRect.Create(0f, 0f, standaloneDocumentViewport.Width, standaloneDocumentViewport.Height);
    }

    private static bool NeedsViewportNormalization(SvgFragment fragment, GfxRect viewport)
    {
        if (viewport.Width > 1f || viewport.Height > 1f)
        {
            return false;
        }

        if (!fragment.ViewBox.Equals(SvgViewBox.Empty))
        {
            return false;
        }

        if (fragment is SvgDocument)
        {
            return fragment.Width.Type == SvgUnitType.Percentage ||
                   fragment.Height.Type == SvgUnitType.Percentage;
        }

        return true;
    }
}
