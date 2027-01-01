# CodeBrix.GraphicsCore.Graphics3D

A small, friendly 2D and 3D graphics layer for .NET over the WebGPU API of CodeBrix.GraphicsCore (Dawn): one context object that owns (or shares) the GPU device, typed buffers and textures, WGSL shaders with readable compile errors, pipeline builders that derive vertex layouts from your structs, a batched 2D sprite and shape renderer, a lit 3D mesh renderer with cameras, depth and instancing, image files and animated images as textures, glTF 2.0 models loaded onto the GPU with physically based shading and image-based lighting (HDR environments, a procedural sky, a skybox and tone mapping), and presentation to any texture view, a headless render target or a window you created with any toolkit. CodeBrix.GraphicsCore.Graphics3D is provided as a .NET library and associated `CodeBrix.GraphicsCore.Graphics3D.ApacheLicenseForever` NuGet package.

CodeBrix.GraphicsCore.Graphics3D supports applications and assemblies that target Microsoft .NET version 10.0 and later.
Microsoft .NET version 10.0 is a Long-Term Supported (LTS) version of .NET, and was released on Nov 11, 2025; and will be actively supported by Microsoft until Nov 14, 2028.
Please update your C#/.NET code and projects to the latest LTS version of Microsoft .NET.

## Installation

```
dotnet add package CodeBrix.GraphicsCore.Graphics3D.ApacheLicenseForever
```

Note that the NuGet package ID and the namespace are different - there is no package named plain `CodeBrix.GraphicsCore.Graphics3D`:

* NuGet package ID: `CodeBrix.GraphicsCore.Graphics3D.ApacheLicenseForever`
* Assembly and primary namespace: `CodeBrix.GraphicsCore.Graphics3D` - i.e. `using CodeBrix.GraphicsCore.Graphics3D;`

XML documentation (IntelliSense) ships alongside the assembly.

CodeBrix.GraphicsCore.Graphics3D depends on CodeBrix.GraphicsCore (`CodeBrix.GraphicsCore.ApacheLicenseForever`, whose `CodeBrix.GraphicsCore.WebGpu.Native` namespace is the WebGPU binding), CodeBrix.Imaging (`CodeBrix.Imaging.ApacheLicenseForever`, fully managed image decoding and encoding, Apache-2.0) and CodeBrix.Graphics3D.Gltf2 (`CodeBrix.Graphics3D.Gltf2.MitLicenseForever`, the glTF 2.0 reader), all installed automatically. A library needs only this package; an application also adds the CodeBrix.GraphicsCore platform package of each platform it runs on, which brings the native libraries and the assembly that calls them (for example, Linux x64: `CodeBrix.GraphicsCore.LinuxX64.ApacheLicenseForever`; the root README lists them all). It uses `System.Numerics` for all maths (`Vector2/3/4`, `Matrix3x2`, `Matrix4x4`, `Quaternion`) and creates no windows itself.

## CodeBrix.GraphicsCore.Graphics3D supports:

* **One context** - `GraphicsContext` creates the instance, adapter, device and queue on the platform's own GPU API (Vulkan on Linux, Direct3D 12 on Windows, Metal on macOS), with backend and power-preference options and a render path (`GpuAuto`: a GPU, or the operating system's software adapter when there is none; `GpuNoFallback`: a GPU or a clear error; `Cpu`: always the software adapter) whose outcome `ActiveRenderPath` reports; or it wraps a device another library created - in one call for any owner of the CodeBrix.GraphicsCore.WebGpu.Native `IWebGpuDeviceSource` contract - so both draw on the same GPU device
* **Errors you can see** - validation errors are caught where objects are created and thrown as exceptions that carry WebGPU's own message; anything else is queued and raised through `UncapturedError`, and device loss through `DeviceLost`
* **Lifetimes handled** - every resource is tracked by its context; disposing the context releases whatever is still alive, newest first
* **Resources** - vertex, index, uniform and storage buffers with typed uploads from spans of structs and readback; 2D textures in RGBA8, BGRA8, depth and other formats, uploaded from raw bytes or RGBA pixels, with optional mipmaps and readback (copied out of mapped GPU memory with the C runtime's `memcpy`, which is many times faster than .NET span copies on some mobile GPUs); sampler presets; bind-group layouts and bind groups from short entry descriptions
* **WGSL shaders** with compile diagnostics (`ShaderCompilationException`)
* **Pipeline builders** - render and compute pipelines with sensible defaults, blend, depth and culling presets, automatic or explicit layouts, and vertex layouts derived from blittable structs (attributes optional) or described fluently
* **2D drawing** - `SpriteBatch`: textured sprites (whole textures or atlas regions, rotated and scaled), rectangles, lines, circles, triangles and quads, a transform stack, colours and blend presets - one draw call per run of the same texture, and shapes never break a run
* **3D drawing** - meshes with positions, normals, texture coordinates and colours; generated cubes, boxes, planes and spheres; perspective and orthographic cameras with an orbit controller fed plain values from any toolkit (drag, pan, wheel, pinch, framing a box), picking rays and screen positions for labels; a lit material (Blinn-Phong with a directional light and ambient term, optional base-colour texture with a texture-coordinate transform, opaque / alpha-tested / blended alpha modes, unlit, single- or double-sided); depth testing; per-instance model matrices, with consecutive draws of one mesh merged into one instanced draw
* **Images to textures** - `CreateTextureFromFile` / `FromStream` / `FromEncoded` / `FromImage` decode PNG, JPEG, JPEG XL (wide-gamut, linear and HDR files converted to sRGB), GIF, BMP, TGA, TIFF, PBM and still WebP with CodeBrix.Imaging and upload straight from the decoded pixel memory; sRGB (colour) or linear (data) textures, GPU-generated mipmaps (`GenerateMipmaps`, sRGB-correct), premultiplied alpha; texture arrays with per-layer views; readback to an Imaging image and saving (`ToImage`, `SaveAsPng`, `SaveAs` by extension, `.jxl` included) for textures and headless targets
* **Animated textures** - `AnimatedTexture` from an animated GIF or JPEG XL (frame delays and durations honoured) or any list of frames: every frame in its own texture-array layer (or streamed through a small ring when too large), loop / ping-pong / once playback, frame lookup by elapsed time without allocation, drawn with `SpriteBatch`
* **glTF 2.0 models** - `LoadModel` reads .glb and .gltf (external or embedded buffers and images) into a GPU-ready `Model`: every primitive in one shared vertex and index buffer, materials captured completely as metallic-roughness parameters (texture transforms, alpha modes, double-sided, unlit), shared textures and samplers, node hierarchy, skins, morph targets and decoded animation clips, from a folder or - for an Android asset, an archive or an embedded resource - through a function that opens the files by name; `ModelInstance` holds each placement's pose (node transforms, joint palettes, morph weights), and `ModelRenderer` draws many instances with one instanced draw per primitive and no per-frame allocation (mirroring node or instance transforms flip the front-face winding as glTF requires); each instance has its own tint, fade, emissive strength and hidden nodes, the opaque and blended halves can be finished separately so a skybox fits between them, material textures can scroll or flip through frames while drawing, optional frustum culling leaves out instances outside the view, against bounds that hold every pose of their clips, and levels of detail (`LodInstance`) switch models by distance with a dither cross-fade that never leaves a hole or pops, shadows included
* **Model animation** - every instance plays the model's shared clips with its own `AnimationPlayer`: play by name or index, loop / ping-pong / once (holding the last frame), speed, pause, seek and normalized time, cross-fades, weighted and layered blending of several clips (hemisphere-corrected rotations, morph-weight channels too), a "clip finished" callback, STEP / LINEAR (slerp) / CUBICSPLINE interpolation with a key cursor per channel; the pose drives node matrices, GPU skinning and morph targets; updating allocates nothing, and one update helper serves thousands of instances
* **Physically based model shading** - glTF metallic-roughness (GGX, Smith, Schlick) with base colour, metallic-roughness, normal, occlusion and emissive maps, per-texture KHR_texture_transform and texture set, vertex colours, unlit materials, alpha mask and back-to-front sorted blending, double-sided materials; up to eight directional lights plus point lights and spotlights (the ones that matter most to the view), optional shadows of the sun (one map or cascades) and of spotlights, image-based ambient light (or a cheap hemispheric gradient) and exposure; GPU skinning and GPU morph targets per instance; correct colour output on sRGB and UNORM targets alike
* **Image-based lighting** - `EnvironmentMap`s baked on the GPU from an equirectangular HDR panorama (a Radiance `.hdr` file or stream - decoded by the built-in `RadianceHdrDecoder` - a JPEG XL file or stream with its HDR range kept, an in-memory `FloatImage`, or any image CodeBrix.Imaging decodes) or from a procedural sky (zenith / horizon / ground colours, haze, sun glow and an optional sun disc) that can change from frame to frame: a radiance cube with mips, a diffuse irradiance cube and a GGX-prefiltered specular cube, with a split-sum BRDF lookup table shared per context; models are lit by the procedural default sky out of the box, or by any environment with an intensity and a rotation about the vertical axis; energy-conserving (multiple-scattering) reflections for dielectrics and metals
* **Sky backgrounds and HDR output** - a `SkyboxRenderer` draws the environment (sharp or blurred) behind the scene; render into an RGBA16Float target and finish with a `ToneMapper` (ACES fitted, Khronos PBR Neutral, Reinhard, Narkowicz ACES or clamp, with exposure; optionally keeping the scene's alpha over what lies below, and mapping onto a viewport inset) for real dynamic range, or keep drawing straight into the window for simple scenes
* **Presentation** - render into any texture view (a render texture of your own, a wrapped texture of another library) or straight into a shared `IWebGpuTextureTarget` of another library (one `BeginFrame(target, depth)` call opens and closes the target's WebGPU pass); a headless render target read back as bytes, RGBA pixels or depth values; and a window surface created from native handles (X11 through Xlib or XCB, Wayland, Win32, a Metal layer, an Android native window - each where the platform's native package supports it), configured from its capabilities, acquired, presented and resized; optional 4x multisampling (MSAA) on headless targets, window surfaces and shared targets, followed by every built-in renderer
* **Effects** - bloom on the HDR path (`BloomRenderer`: a bright pass and a chain of blurred copies added back into the scene), soft additive light sprites in the 3D scene (`GlowLayer`: camera-facing, fixed or lying flat, pulsing by a time you pass in, fading near the camera) and GPU particles (`ParticleSystem`: a compute step per frame, point / sphere / box / cone emitters, up to 256 emitters per system, bursts, deterministic for a seed, lit - by the local lights too - or stretched along their motion)
* **Water** - a wave field simulated on the GPU (`WaveField`: drops, moving wakes, seeded rain, shores and islands, reflecting, absorbing or wrapping edges, with a CPU twin), open-water waves that are an exact function of time (`OpenWaterWaves`, with heights and normals on the CPU for floating things), and a water surface for 3D scenes (`WaterRenderer`: refraction, depth tint, caustics, reflections, sun glints, the sun's shadow, local-light highlights, a soft shore, shaped by a mask, optionally flowing)
* **Text** - fonts read from bytes (no system or fallback fonts; missing characters are drawn as the font's .notdef glyph and reported), shaping, measuring, glyph outlines and coverage bitmaps, a growing glyph atlas that turns strings and wrapped, aligned paragraphs (with line and height limits and shrink-to-fit) into quads drawn by `SpriteBatch.DrawText`, and text rendered into a texture for a sign on a mesh or a HUD
* **Adapters, features and limits** - list the adapters with their capabilities, choose one, and request the features and limits a device needs (or everything the adapter offers)
* **Queries and GPU timing** - occlusion and timestamp queries resolved into buffers, a `GpuTimer` that turns pass and command timestamps into milliseconds, and a `FrameTimer` that reports CPU and per-pass GPU times every frame without ever waiting for the GPU
* **Indirect and multi-draws** - typed `DrawIndirectArgs` / `DrawIndexedIndirectArgs` / `DispatchIndirectArgs` buffers (fillable from compute shaders), indirect draws and dispatches, multi-draws and GPU-counted multi-draws
* **Render bundles** - a `RenderBundleBuilder` with the same calls as a render pass, validated before it is finished, replayed by passes every frame
* **Buffers and textures in depth** - mapping (synchronous or task-based) with spans over the mapped memory, mapped-at-creation buffers, buffer/texture/region copies, clears, in-frame uploads, region reads and writes, introspection and early destruction
* **Immediates (push constants)**, blend constants, stencil references, explicit pipeline layouts, debug groups and markers, trusted WGSL shaders
* **Command buffers and synchronisation** - finish frames and submit them together, wait for one submission, or await the queue with a `Task`; invalid commands throw instead of reaching the GPU
* **Interop** - wrap any raw WebGPU handle, and read the native objects behind a device or texture on each platform's backend (Vulkan on Linux, Direct3D 12 on Windows, Metal on macOS)

## Sample Code

### A lit, spinning cube rendered headless

```csharp
using System.Numerics;
using CodeBrix.GraphicsCore.Graphics3D;

using GraphicsContext gpu = GraphicsContext.Create();
using HeadlessRenderTarget target = gpu.CreateHeadlessTarget(640, 480);       // colour + depth
using Mesh cube = gpu.CreateMesh(MeshShapes.Cube(2f));
using MeshRenderer meshes = new MeshRenderer(gpu);
LitMaterial material = meshes.CreateMaterial(Color4.FromHex("#E07A3F"));
Camera camera = new Camera { Position = new Vector3(4, 3, 5) };

using (GraphicsFrame frame = gpu.BeginFrame())
{
    using (RenderPass pass = frame.BeginRenderPass(target.View, Color4.CornflowerBlue))
    {
        meshes.Begin(pass, camera, new SceneLighting());
        meshes.Draw(cube, material, Matrix4x4.CreateRotationY(0.5f));
        meshes.End();
    }

    frame.Submit();
}

byte[] rgba = target.ReadRgba();   // 640 x 480 x 4 bytes, red first
```

### Sprites and shapes in one draw

```csharp
using SpriteBatch sprites = new SpriteBatch(gpu);
using GpuTexture atlas = gpu.CreateTextureFromRgba(width, height, rgbaPixels);

// inside a render pass:
sprites.Begin(pass);
sprites.Draw(atlas, new RectangleF(10, 10, 64, 64), new RectangleF(0, 0, 32, 32), Color4.White);  // an atlas cell
sprites.FillRectangle(new RectangleF(100, 10, 80, 20), Color4.Red.WithAlpha(0.5f));
sprites.DrawLine(new Vector2(10, 100), new Vector2(200, 140), Color4.Yellow, 3);
sprites.FillCircle(new Vector2(260, 60), 24, Color4.Green);
sprites.End();                                                         // sprites.LastDrawCallCount == 1
```

### Your own pipeline, with a vertex layout derived from a struct

```csharp
[StructLayout(LayoutKind.Sequential)]
struct ColoredVertex
{
    public Vector2 Position;                                     // @location(0) Float32x2
    [VertexElement(1, VertexFormat.Unorm8x4)] public uint Color; // explicit format
}

using GpuShader shader = gpu.CreateShader(wgsl, "colored");        // throws ShaderCompilationException with diagnostics
using GpuRenderPipeline pipeline = gpu.CreateRenderPipeline(shader)
    .WithVertexBuffer<ColoredVertex>()
    .WithColorTarget(TextureFormat.RGBA8Unorm, BlendPreset.AlphaBlend)
    .Build();
```

### A window you created

```csharp
// handles from your toolkit: an X11 display and window, a Wayland display and surface, a Win32 HWND, a CAMetalLayer...
using WindowSurface surface = gpu.CreateWindowSurface(NativeWindowSource.FromXlib(display, windowId));
surface.Configure(pixelWidth, pixelHeight);                    // format from the surface's capabilities, vsync, depth

while (running)
{
    if (surface.TryAcquire(out RenderTargetView view) != SurfaceAcquireResult.Ready) continue;
    using (GraphicsFrame frame = gpu.BeginFrame())
    {
        using (RenderPass pass = frame.BeginRenderPass(view, Color4.Black)) { /* draw */ }
        frame.Submit();
    }

    surface.Present();
}
```

### Timing a pass and drawing indirectly

```csharp
using GraphicsContext gpu = GraphicsContext.Create(new GraphicsContextOptions { RequiredFeatures = { FeatureName.TimestampQuery } });
using GpuTimer timer = gpu.CreateTimer(1);
using GpuBuffer draws = gpu.CreateIndirectBuffer<DrawIndirectArgs>(new[] { new DrawIndirectArgs(vertexCount: 3) });

using (GraphicsFrame frame = gpu.BeginFrame())
{
    RenderPassOptions options = new RenderPassOptions { Timestamps = timer.Pass(0), Label = "scene" };
    using (RenderPass pass = frame.BeginRenderPass(target.View, Color4.Black, 1f, in options))
    {
        pass.SetPipeline(pipeline);
        pass.DrawIndirect(draws);                                 // arguments read by the GPU
    }

    timer.Resolve(frame);
    frame.Submit();
}

double sceneMilliseconds = timer.ReadMilliseconds()[0];
```

### A render bundle recorded once, replayed every frame

```csharp
RenderBundleBuilder builder = gpu.CreateRenderBundle(pipeline);
builder.SetPipeline(pipeline);
builder.SetVertexBuffer(0, vertices);
builder.Draw(vertexCount);
using GpuRenderBundle bundle = builder.Finish("static scenery");    // validated first

// every frame, inside a pass:
pass.ExecuteBundle(bundle);
```

### Textures from image files, and animated GIF / JPEG XL

```csharp
using GpuTexture photo = gpu.CreateTextureFromFile("photo.jpg");                       // sRGB, GPU mipmaps
using GpuTexture normals = gpu.CreateTextureFromFile("normal.png", TextureLoadOptions.Data); // linear
using AnimatedTexture spinner = gpu.CreateAnimatedTexture("spinner.gif");
using AnimatedTexture flag = gpu.CreateAnimatedTexture("flag.jxl");                    // animated JPEG XL, file durations

// inside a sprite batch, every frame:
batch.Draw(spinner, elapsed, new RectangleF(10, 10, 64, 64), Color4.White);

target.SaveAsPng("frame.png");                                                         // a headless target
```

### A glTF model, many instances

```csharp
using Model tree = gpu.LoadModel("tree.glb");               // geometry, materials, textures, skins, clips
using ModelRenderer models = gpu.CreateModelRenderer();
ModelInstance[] forest = new ModelInstance[100];
for (int i = 0; i < forest.Length; i++)
    forest[i] = tree.CreateInstance(Matrix4x4.CreateTranslation(i % 10 * 3, 0, i / 10 * 3));

SceneLighting lighting = new SceneLighting();               // key light + the procedural default sky
lighting.AdditionalLights.Add(new DirectionalLight(new Vector3(1, -0.3f, 0.5f), Color4.White, 0.4f));

models.Begin(pass, camera, lighting);                       // sRGB or UNORM target: same picture
foreach (ModelInstance instance in forest) models.Draw(instance);
models.End();                                               // one instanced draw per primitive
```

Animation plays per instance (the clips are shared); the renderer skins and morphs on the GPU:

```csharp
using Model archer = gpu.LoadModel("character-archer.glb");
ModelInstance[] crowd = new ModelInstance[500];
for (int i = 0; i < crowd.Length; i++)
{
    crowd[i] = archer.CreateInstance(Matrix4x4.CreateTranslation(i % 25, 0, i / 25));
    crowd[i].Animation.Play(i % 2 == 0 ? "walk" : "idle", AnimationLoopMode.Loop, speed: 1f, startTime: i * 0.1f);
}

AnimationState attack = crowd[0].Animation.CrossFade("attack-melee-right", 0.2f, AnimationLoopMode.Once);
crowd[0].Animation.ClipFinished = state => state.Player.CrossFade("walk", 0.2f);
crowd[1].Animation.Blend("emote-yes", weight: 0.5f, layer: 1);    // a second layer over the base clip

// every frame:
AnimationPlayer.UpdateAll(crowd, deltaSeconds);                    // no allocation
models.Begin(pass, camera, lighting);
foreach (ModelInstance instance in crowd) models.Draw(instance);
models.End();
```

Posing by hand works the same way (a clip that animates the same node overwrites it on the next update):

```csharp
ModelInstance hero = archer.CreateInstance();
int arm = archer.FindNode("arm-left");
NodeTransform rest = hero.GetLocalTransform(arm);
hero.SetLocalTransform(arm, new NodeTransform(rest.Translation, rest.Rotation * Quaternion.CreateFromAxisAngle(Vector3.UnitZ, 1f), rest.Scale));
// many nodes at once - the pose counts as changed when the edit ends:
using (ModelPoseEdit pose = hero.BeginPoseEdit())
    pose.LocalTransforms[archer.FindNode("head")].Scale = new Vector3(1.2f);
// a model with morph targets: instance.SetMorphWeight(node, target, weight);
```

Supported glTF: triangles (lists, strips and fans; 8-, 16- and 32-bit indices), POSITION, NORMAL, TANGENT, TEXCOORD_0/1, COLOR_0, JOINTS_0/WEIGHTS_0, sparse accessors (attributes, indices, morph targets and animation keys, rotations included), morph targets, skins, node animation (step, linear, cubic spline), metallic-roughness materials with every texture slot, KHR_texture_transform, KHR_materials_unlit and KHR_materials_emissive_strength; clearcoat, specular, IOR, transmission and other material extensions are captured and listed as approximated. Not supported: FBX, OBJ, DAE and other formats; KTX2/Basis, DDS and EXR textures; KHR_draco_mesh_compression and other geometry compression; cameras, lights and KHR_animation_pointer channels other than node translation, rotation, scale and morph weights. The model renderer shades every metallic-roughness slot; IOR and specular set the dielectric reflectance, clearcoat is approximated, transmission is drawn as an opaque surface.

### Image-based lighting, a sky background and HDR output

```csharp
using EnvironmentMap hall = gpu.CreateEnvironment("small_cathedral_1k.hdr");   // baked once on the GPU
using SkyboxRenderer sky = gpu.CreateSkyboxRenderer();
using ToneMapper toneMapper = gpu.CreateToneMapper();                     // ACES fitted by default
toneMapper.Operator = ToneMapOperator.KhronosPbrNeutral;
using HeadlessRenderTarget hdr = gpu.CreateHeadlessTarget(w, h, TextureFormat.RGBA16Float);

SceneLighting lighting = new SceneLighting { Environment = hall, LightIntensity = 0f, EnvironmentRotation = 0.6f };
using (GraphicsFrame frame = gpu.BeginFrame())
{
    using (RenderPass pass = frame.BeginRenderPass(hdr.View, Color4.Black))
    {
        models.Begin(pass, camera, lighting);
        models.Draw(potInstance);
        models.End();
        sky.Draw(pass, camera, lighting);                                  // after the opaque models: fills the rest
    }

    toneMapper.Apply(frame, hdr.Color, windowView);                         // linear HDR -> display
    frame.Submit();
}
```

Without an HDRI the renderer lights models with `gpu.DefaultEnvironment`, a procedural sky whose sun matches the default key light; make your own with `gpu.CreateProceduralSky(new ProceduralSkyOptions { SunDirection = ..., Turbidity = 4f })`. Simple scenes can skip the HDR target and draw models and the skybox straight into an sRGB or UNORM window target; use the RGBA16Float target plus `ToneMapper` when lights, the sun or bright windows exceed 1. OpenEXR files are not supported (convert them to `.hdr` or a float JPEG XL).

### Sharing the device with another library

A library that owns a WebGPU device implements CodeBrix.GraphicsCore.WebGpu.Native's `IWebGpuDeviceSource` (and `IWebGpuTextureTarget` for a texture it renders into); this package shares it in one call each, and neither package references the other.

```csharp
using GraphicsContext gpu = GraphicsContext.Wrap(deviceSource);          // shares the device
using GpuTexture depth = gpu.CreateDepthTexture(target.Width, target.Height);

using (GraphicsFrame frame = gpu.BeginFrame(target, depth))              // opens the target's WebGPU pass
{
    using (RenderPass pass = frame.BeginRenderPass(Color4.Black)) { /* draw */ }
    frame.Submit();                                                       // ends it: the target submits
}
```

`RenderTargetView.From(target, depth)` and `gpu.WrapTexture(target)` give the target's view and a sampleable wrapper of its texture; use the texture only inside a frame from `BeginFrame(target)`.

## Documentation

The NuGet package includes `AGENT-README.txt`, a complete API reference and usage guide written for AI coding agents - point your agent at that file when it is writing code against this library.

Additional sample code and usage examples are available in the `CodeBrix.GraphicsCore.Graphics3D.Tests` project:
https://github.com/ellisnet/CodeBrix.GraphicsCore/tree/main/tests/CodeBrix.GraphicsCore.Graphics3D.Tests

## License

CodeBrix.GraphicsCore.Graphics3D is licensed under the Apache License 2.0 - see the
[LICENSE](https://github.com/ellisnet/CodeBrix.GraphicsCore/blob/main/LICENSE) file.

For licensing and provenance information about the open source code included in
this package, see [THIRD-PARTY-NOTICES.txt](https://github.com/ellisnet/CodeBrix.GraphicsCore/blob/main/THIRD-PARTY-NOTICES.txt).
