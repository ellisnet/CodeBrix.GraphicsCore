using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CodeBrix.GraphicsCore.Skia;
using sk_rrect_t = System.IntPtr;

namespace CodeBrix.GraphicsCore.Desktop;

// Written by tools/native-layer/native_layer.py from SkiaApi_include_c_sk_rrect_h.generated.cs; do not edit.
internal sealed unsafe partial class DesktopSkiaApi
{
	internal override bool sk_rrect_contains (sk_rrect_t rrect, GfxRect* rect) =>
		Native.sk_rrect_contains (rrect, rect);

	internal override void sk_rrect_delete (sk_rrect_t rrect) =>
		Native.sk_rrect_delete (rrect);

	internal override Single sk_rrect_get_height (sk_rrect_t rrect) =>
		Native.sk_rrect_get_height (rrect);

	internal override void sk_rrect_get_radii (sk_rrect_t rrect, GfxRoundRectCorner corner, GfxPoint* radii) =>
		Native.sk_rrect_get_radii (rrect, corner, radii);

	internal override void sk_rrect_get_rect (sk_rrect_t rrect, GfxRect* rect) =>
		Native.sk_rrect_get_rect (rrect, rect);

	internal override GfxRoundRectType sk_rrect_get_type (sk_rrect_t rrect) =>
		Native.sk_rrect_get_type (rrect);

	internal override Single sk_rrect_get_width (sk_rrect_t rrect) =>
		Native.sk_rrect_get_width (rrect);

	internal override void sk_rrect_inset (sk_rrect_t rrect, Single dx, Single dy) =>
		Native.sk_rrect_inset (rrect, dx, dy);

	internal override bool sk_rrect_is_valid (sk_rrect_t rrect) =>
		Native.sk_rrect_is_valid (rrect);

	internal override sk_rrect_t sk_rrect_new () =>
		Native.sk_rrect_new ();

	internal override sk_rrect_t sk_rrect_new_copy (sk_rrect_t rrect) =>
		Native.sk_rrect_new_copy (rrect);

	internal override void sk_rrect_offset (sk_rrect_t rrect, Single dx, Single dy) =>
		Native.sk_rrect_offset (rrect, dx, dy);

	internal override void sk_rrect_outset (sk_rrect_t rrect, Single dx, Single dy) =>
		Native.sk_rrect_outset (rrect, dx, dy);

	internal override void sk_rrect_set_empty (sk_rrect_t rrect) =>
		Native.sk_rrect_set_empty (rrect);

	internal override void sk_rrect_set_nine_patch (sk_rrect_t rrect, GfxRect* rect, Single leftRad, Single topRad, Single rightRad, Single bottomRad) =>
		Native.sk_rrect_set_nine_patch (rrect, rect, leftRad, topRad, rightRad, bottomRad);

	internal override void sk_rrect_set_oval (sk_rrect_t rrect, GfxRect* rect) =>
		Native.sk_rrect_set_oval (rrect, rect);

	internal override void sk_rrect_set_rect (sk_rrect_t rrect, GfxRect* rect) =>
		Native.sk_rrect_set_rect (rrect, rect);

	internal override void sk_rrect_set_rect_radii (sk_rrect_t rrect, GfxRect* rect, GfxPoint* radii) =>
		Native.sk_rrect_set_rect_radii (rrect, rect, radii);

	internal override void sk_rrect_set_rect_xy (sk_rrect_t rrect, GfxRect* rect, Single xRad, Single yRad) =>
		Native.sk_rrect_set_rect_xy (rrect, rect, xRad, yRad);

	internal override bool sk_rrect_transform (sk_rrect_t rrect, GfxMatrix* matrix, sk_rrect_t dest) =>
		Native.sk_rrect_transform (rrect, matrix, dest);

	internal static unsafe partial class Native
	{
		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_rrect_contains")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		[return: MarshalAs (UnmanagedType.I1)]
		internal static partial bool sk_rrect_contains (sk_rrect_t rrect, GfxRect* rect);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_rrect_delete")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial void sk_rrect_delete (sk_rrect_t rrect);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_rrect_get_height")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial Single sk_rrect_get_height (sk_rrect_t rrect);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_rrect_get_radii")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial void sk_rrect_get_radii (sk_rrect_t rrect, GfxRoundRectCorner corner, GfxPoint* radii);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_rrect_get_rect")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial void sk_rrect_get_rect (sk_rrect_t rrect, GfxRect* rect);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_rrect_get_type")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial GfxRoundRectType sk_rrect_get_type (sk_rrect_t rrect);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_rrect_get_width")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial Single sk_rrect_get_width (sk_rrect_t rrect);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_rrect_inset")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial void sk_rrect_inset (sk_rrect_t rrect, Single dx, Single dy);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_rrect_is_valid")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		[return: MarshalAs (UnmanagedType.I1)]
		internal static partial bool sk_rrect_is_valid (sk_rrect_t rrect);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_rrect_new")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial sk_rrect_t sk_rrect_new ();

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_rrect_new_copy")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial sk_rrect_t sk_rrect_new_copy (sk_rrect_t rrect);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_rrect_offset")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial void sk_rrect_offset (sk_rrect_t rrect, Single dx, Single dy);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_rrect_outset")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial void sk_rrect_outset (sk_rrect_t rrect, Single dx, Single dy);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_rrect_set_empty")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial void sk_rrect_set_empty (sk_rrect_t rrect);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_rrect_set_nine_patch")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial void sk_rrect_set_nine_patch (sk_rrect_t rrect, GfxRect* rect, Single leftRad, Single topRad, Single rightRad, Single bottomRad);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_rrect_set_oval")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial void sk_rrect_set_oval (sk_rrect_t rrect, GfxRect* rect);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_rrect_set_rect")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial void sk_rrect_set_rect (sk_rrect_t rrect, GfxRect* rect);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_rrect_set_rect_radii")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial void sk_rrect_set_rect_radii (sk_rrect_t rrect, GfxRect* rect, GfxPoint* radii);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_rrect_set_rect_xy")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial void sk_rrect_set_rect_xy (sk_rrect_t rrect, GfxRect* rect, Single xRad, Single yRad);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_rrect_transform")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		[return: MarshalAs (UnmanagedType.I1)]
		internal static partial bool sk_rrect_transform (sk_rrect_t rrect, GfxMatrix* matrix, sk_rrect_t dest);
	}
}
