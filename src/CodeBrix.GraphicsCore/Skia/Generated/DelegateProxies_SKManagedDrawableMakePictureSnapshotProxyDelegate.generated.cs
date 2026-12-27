using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using sk_manageddrawable_t = System.IntPtr;
using sk_picture_t = System.IntPtr;

namespace CodeBrix.GraphicsCore.Skia; //was previously: SkiaSharp;

internal static unsafe partial class DelegateProxies
{
/// Proxy for sk_manageddrawable_makePictureSnapshot_proc native function.
public static readonly delegate* unmanaged[Cdecl] <sk_manageddrawable_t, void*, sk_picture_t> GfxManagedDrawableMakePictureSnapshotProxy = &GfxManagedDrawableMakePictureSnapshotProxyImplementation;
[UnmanagedCallersOnly(CallConvs = new [] {typeof(CallConvCdecl)})]
private static partial sk_picture_t GfxManagedDrawableMakePictureSnapshotProxyImplementation(sk_manageddrawable_t d,void* context);

}
