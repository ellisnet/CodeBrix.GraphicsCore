# CodeBrix.GraphicsCore.Svg

An SVG loading and rendering library for .NET, built on CodeBrix.GraphicsCore (Skia, with the Graphite GPU renderer on WebGPU).
CodeBrix.GraphicsCore.Svg is provided as a .NET 10 library and associated `CodeBrix.GraphicsCore.Svg.ApacheLicenseForever` NuGet package.

CodeBrix.GraphicsCore.Svg supports applications and assemblies that target Microsoft .NET version 10.0 and later.
Microsoft .NET version 10.0 is a Long-Term Supported (LTS) version of .NET, and was released on Nov 11, 2025; and will be actively supported by Microsoft until Nov 14, 2028.
Please update your C#/.NET code and projects to the latest LTS version of Microsoft .NET.

It has the API of the CodeBrix.SkiaSvg library: the same members, in the `CodeBrix.GraphicsCore.Svg` namespaces, with the `SK` types renamed (`SKSvg` -> `GfxSvg`; `AGENT-README.txt` has the rules).

## Installation

```
dotnet add package CodeBrix.GraphicsCore.Svg.ApacheLicenseForever
```

A library needs only this package. An application also adds the CodeBrix.GraphicsCore platform package for each platform it runs on (LinuxX64, LinuxArm64, LinuxRiscv64, MacOSArm64, MacOSX64, WindowsX64, WindowsArm64), for example for Linux x64:

```
dotnet add package CodeBrix.GraphicsCore.LinuxX64.ApacheLicenseForever
```

Without it the project compiles, and the first drawing call fails at run time with an exception naming the package to add.

Note that the NuGet package ID and the namespace are different:

* NuGet package ID: `CodeBrix.GraphicsCore.Svg.ApacheLicenseForever`
* Assembly and primary namespace: `CodeBrix.GraphicsCore.Svg` - i.e. `using CodeBrix.GraphicsCore.Svg;`

XML documentation (IntelliSense) ships alongside the assembly.

The package pulls in the following automatically:

* `CodeBrix.GraphicsCore.ApacheLicenseForever` - the rendering engine (Skia) and text shaping (HarfBuzz)
* `CodeBrix.SvgParse.MsplLicenseForever` - the SVG document object model and parser. Note that this package is licensed under the Microsoft Public License (Ms-PL).

No SkiaSharp or HarfBuzzSharp package is involved, and an application can use this package and SkiaSharp side by side.

## CodeBrix.GraphicsCore.Svg supports:

* SVG loading from files, streams, strings, and XmlReaders
* SVG rendering to Skia pictures and canvases - raster, or on the GPU through Graphite
* Android VectorDrawable loading and rendering
* Export to PNG, JPEG, WEBP, SVG and PDF (and XPS where Skia has an XPS backend - Windows)
* Hit testing (point and rectangle) on SVG elements
* Retained scene graph for efficient rendering and mutation
* SVG (SMIL) animation support with time-based control
* Native composition layer decomposition for optimized animation
* Pointer/mouse interaction dispatching
* Custom typeface/font provider support
* The same fonts on every machine: an application that registers fonts gets only these, and none of the system unless it asks for them (`GfxSvgSettings.EnableSystemFonts`)
* A setting that keeps documents from fetching what they link to (`GfxSvgSettings.EnableExternalResources`), for SVGs from people the application does not know
* Text shaping via HarfBuzz
* Wireframe debug rendering
* Many more...

## Sample Code

### Load and Render an SVG

```csharp
using CodeBrix.GraphicsCore.Svg;

using var svg = GfxSvg.CreateFromFile("image.svg");
canvas.DrawPicture(svg.Picture);
```

### Save SVG as a PNG

```csharp
using CodeBrix.GraphicsCore.Skia;
using CodeBrix.GraphicsCore.Svg;

using var svg = GfxSvg.CreateFromFile("image.svg");
svg.Save("output.png", GfxColors.White, GfxEncodedImageFormat.Png, 100, 1f, 1f);
```

### Hit Test an SVG Element

```csharp
using CodeBrix.GraphicsCore.Svg;
using CodeBrix.GraphicsCore.Svg.ShimSkia; // hit testing uses this GfxPoint, not CodeBrix.GraphicsCore.Skia's

using var svg = GfxSvg.CreateFromFile("interactive.svg");

var point = new GfxPoint(100, 100);
var element = svg.HitTestTopmostElement(point);
if (element != null)
{
    // There is no public element.ElementName; identify elements by CLR type.
    Console.WriteLine($"Hit: {element.GetType().Name} (ID: {element.ID})");
}
```

Note that the hit-testing, coordinate-conversion and scene-graph APIs take the `CodeBrix.GraphicsCore.Svg.ShimSkia` `GfxPoint`, `GfxRect` and `GfxMatrix` types, while `GfxSvg.Picture` and the drawing calls take the real `CodeBrix.GraphicsCore.Skia` types. Both namespaces declare a type named `GfxPoint`, so importing the wrong one produces a confusing conversion error.

### Load from SVG String

```csharp
using CodeBrix.GraphicsCore.Svg;

var svgContent = "<svg xmlns='http://www.w3.org/2000/svg' width='100' height='100'>" +
                 "<circle cx='50' cy='50' r='40' fill='blue'/></svg>";

using var svg = GfxSvg.CreateFromSvg(svgContent);
canvas.DrawPicture(svg.Picture);
```

### Animate a document's SMIL animation

```csharp
svg.SetAnimationTime(TimeSpan.FromSeconds(seconds));
svg.FlushPendingAnimationFrame();
svg.Draw(canvas); // any Skia canvas - including a Graphite surface's
```

## Documentation

The NuGet package includes `AGENT-README.txt`, a complete API reference and usage guide written for AI coding agents - point your agent at that file when it is writing code against this library.

This library renders and inspects SVG; it does not author it. The SVG document object model - `SvgDocument`, `SvgElement` and the element types - comes from the `CodeBrix.SvgParse.MsplLicenseForever` package, and DOM-level manipulation belongs there. Read that package's own `AGENT-README.txt` for the element and attribute model.

Additional sample code and usage examples are available in the `CodeBrix.GraphicsCore.Svg.Tests` project:
https://github.com/ellisnet/CodeBrix.GraphicsCore/tree/main/tests/CodeBrix.GraphicsCore.Svg.Tests

and the `svg` scene of the repository's sample application draws SVG documents through Graphite onto a 3D frame:
https://github.com/ellisnet/CodeBrix.GraphicsCore/blob/main/samples/GraphicsCoreDemo/GraphicsCoreDemo.Core/Scenes/SvgScene.cs

## License

CodeBrix.GraphicsCore.Svg is licensed under the Apache License, Version 2.0 - see the
[LICENSE](https://github.com/ellisnet/CodeBrix.GraphicsCore/blob/main/LICENSE) file.

Much of its code comes from the Svg.Skia project (MIT). For licensing and provenance information about the open source
code included in this package, see
[THIRD-PARTY-NOTICES.txt](https://github.com/ellisnet/CodeBrix.GraphicsCore/blob/main/THIRD-PARTY-NOTICES.txt).
