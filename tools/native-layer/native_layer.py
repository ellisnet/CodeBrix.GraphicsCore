#!/usr/bin/env python3
# Splits the native declarations of the main library into the three parts of the platform layer.
#
# A native function starts as one declaration in src/CodeBrix.GraphicsCore, in one of the API classes listed in APIS:
#
#     [LibraryImport (SKIA, EntryPoint = "codebrix_sk_canvas_clear")]
#     [UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
#     internal static partial void sk_canvas_clear (sk_canvas_t ccanvas, UInt32 color);
#
# and ends as
#
#   1. a forwarder in the same place, so the code that calls it does not change:
#          internal static void sk_canvas_clear (...) => Backend.sk_canvas_clear (...);
#      It checks the handles of objects, so that a call with a disposed object throws (HANDLES below).
#   2. a virtual method of the abstract class Native<Api>, in Native<file name> beside the file; it throws
#      PlatformNotSupportedException unless a platform library overrides it;
#   3. in src/CodeBrix.GraphicsCore.Desktop, in Desktop<file name> under the same folder: the declaration, unchanged,
#      in the nested class Desktop<Api>.Native, and the override that calls it. An override written by hand in another
#      file of the desktop project's class, for a function that needs more than the call, is left out here.
#
# Besides these it writes src/CodeBrix.GraphicsCore/NativeLayerContract.cs: one constant, a hash of every operation's
# name and signature and of the abstract members of NativeBackend. A platform library reports the value it was compiled
# with, so the main library notices one that was built against another version of the layer.
#
# Usage: python3 -I native_layer.py <command> [<repository root>]        (default: the repository this file is in)
#
#   split   writes the three parts of every API file, and the hash. An API file may hold declarations (new, just merged), forwarders
#           (split before; their declaration is read from the desktop project) or both. Parts 2 and 3 are always
#           written whole from the API file, so a function removed there disappears from them too. Running it again
#           changes nothing.
#   check   writes nothing; reports every file "split" would change, and exits with 1 when there is one.
#   join    the reverse: puts the declarations back into the API files and deletes parts 2 and 3 and the hash. The result is the
#           form upstream's generator writes, to merge a new upstream version into; it does not build until "split"
#           has run again.
import hashlib
import re
import sys
from pathlib import Path

MAIN = 'src/CodeBrix.GraphicsCore'
DESKTOP = 'src/CodeBrix.GraphicsCore.Desktop'
DESKTOP_NAMESPACE = 'CodeBrix.GraphicsCore.Desktop'
BACKEND = MAIN + '/NativeBackend.cs'
CONTRACT = MAIN + '/NativeLayerContract.cs'

# The API classes: each static class of the main library that holds native declarations.
APIS = ('SkiaApi', 'SkottieApi', 'SceneGraphApi', 'ResourcesApi', 'HarfBuzzApi', 'WebGpu')

# What a declaration may name as its library. Anything else (Kernel32.dll, ole32.dll) is a call into the operating
# system, which stays in the main library.
LIBRARIES = r'SKIA|HARFBUZZ|"CodeBrixSkia"'

# The types of native handles, and the class of the objects that have them. A disposed object has a null handle, which
# native code reads through: that ends the process. So the forwarder checks every parameter of these types
# (NativeHandle.Live), and the call throws an ObjectDisposedException. A type that is in neither list stops the script.
HANDLES = {
    'hb_blob_t': 'Blob', 'hb_buffer_t': 'Buffer', 'hb_face_t': 'Face', 'hb_font_funcs_t': 'FontFunctions',
    'hb_font_t': 'Font', 'hb_map_t': 'Map', 'hb_set_t': 'Set', 'hb_shape_plan_t': 'ShapePlan',
    'hb_unicode_funcs_t': 'UnicodeFunctions', 'sk_bitmap_t': 'GfxBitmap', 'sk_blender_t': 'GfxBlender',
    'sk_canvas_t': 'GfxCanvas', 'sk_codec_t': 'GfxCodec', 'sk_colorfilter_t': 'GfxColorFilter',
    'sk_colorspace_icc_profile_t': 'GfxColorSpaceIccProfile', 'sk_colorspace_t': 'GfxColorSpace',
    'sk_compatpaint_t': 'GfxPaint', 'sk_data_t': 'GfxData', 'sk_document_t': 'GfxDocument',
    'sk_drawable_t': 'GfxDrawable', 'sk_font_t': 'GfxFont', 'sk_fontmgr_t': 'GfxFontManager',
    'sk_fontstyle_t': 'GfxFontStyle', 'sk_fontstyleset_t': 'GfxFontStyleSet',
    'sk_graphite_backend_texture_t': 'GfxGpuBackendTexture', 'sk_graphite_context_t': 'GfxGpuContext',
    'sk_graphite_recorder_t': 'GfxGpuRecorder', 'sk_graphite_recording_t': 'GfxGpuRecording',
    'sk_graphite_texture_info_t': 'GfxGpuTextureInfo', 'sk_image_async_read_result_t': 'GfxImageReadPixelsResult',
    'sk_image_t': 'GfxImage', 'sk_imagefilter_t': 'GfxImageFilter', 'sk_manageddrawable_t': 'GfxDrawable',
    'sk_managedtracememorydump_t': 'GfxTraceMemoryDump', 'sk_maskfilter_t': 'GfxMaskFilter',
    'sk_mesh_index_buffer_t': 'GfxMeshIndexBuffer', 'sk_mesh_t': 'GfxMesh',
    'sk_mesh_vertex_buffer_t': 'GfxMeshVertexBuffer', 'sk_meshspecification_t': 'GfxMeshSpecification',
    'sk_nodraw_canvas_t': 'GfxNoDrawCanvas', 'sk_nway_canvas_t': 'GfxNWayCanvas',
    'sk_opbuilder_t': 'GfxPath.OpBuilder', 'sk_overdraw_canvas_t': 'GfxOverdrawCanvas', 'sk_paint_t': 'GfxPaint',
    'sk_path_effect_t': 'GfxPathEffect', 'sk_path_iterator_t': 'GfxPath.Iterator',
    'sk_path_rawiterator_t': 'GfxPath.RawIterator', 'sk_path_t': 'GfxPath', 'sk_pathbuilder_t': 'GfxPathBuilder',
    'sk_pathmeasure_t': 'GfxPathMeasure', 'sk_picture_recorder_t': 'GfxPictureRecorder',
    'sk_picture_t': 'GfxPicture', 'sk_pixmap_t': 'GfxPixmap', 'sk_region_cliperator_t': 'GfxRegion.ClipIterator',
    'sk_region_iterator_t': 'GfxRegion.RectIterator', 'sk_region_spanerator_t': 'GfxRegion.SpanIterator',
    'sk_region_t': 'GfxRegion', 'sk_rrect_t': 'GfxRoundRect', 'sk_runtimeeffect_t': 'GfxRuntimeEffect',
    'sk_shader_t': 'GfxShader', 'sk_stream_asset_t': 'GfxStream', 'sk_stream_filestream_t': 'GfxFileStream',
    'sk_stream_managedstream_t': 'GfxManagedStream', 'sk_stream_memorystream_t': 'GfxMemoryStream',
    'sk_stream_t': 'GfxStream', 'sk_string_t': 'GfxString', 'sk_surface_t': 'GfxSurface',
    'sk_surfaceprops_t': 'GfxSurfaceProperties', 'sk_textblob_builder_t': 'GfxTextBlobBuilder',
    'sk_textblob_t': 'GfxTextBlob', 'sk_tracememorydump_t': 'GfxTraceMemoryDump', 'sk_typeface_t': 'GfxTypeface',
    'sk_vertices_t': 'GfxVertices', 'sk_wstream_dynamicmemorystream_t': 'GfxDynamicMemoryWStream',
    'sk_wstream_filestream_t': 'GfxFileWStream', 'sk_wstream_managedstream_t': 'GfxManagedWStream',
    'sk_wstream_t': 'GfxWStream', 'skottie_animation_builder_t': 'AnimationBuilder',
    'skottie_animation_t': 'Animation', 'skottie_resource_provider_t': 'ResourceProvider',
    'skresources_resource_provider_t': 'ResourceProvider',
    'sksg_invalidation_controller_t': 'InvalidationController',
}

# Handles without a class, or of none: they are passed on as they are.
BARE_HANDLES = {
    'gr_direct_context_t', 'sk_bbh_factory_t', 'sk_graphite_image_provider_t', 'sk_nvrefcnt_t', 'sk_refcnt_t',
    'sk_rtree_factory_t',
}

# These get a null handle where they get one at all, and do nothing with it.
LIFETIME = re.compile(r'_(?:ref|unref|safe_ref|safe_unref|reference|delete|destroy|destructor|unique|get_ref_count)$')

# The parameters that may be null: callers in the main library pass null for "none", and the native function takes it.
# To find them after a merge, look for calls with "?? IntPtr.Zero"; a missing one makes such a call throw.
NULL_IS_NONE = {
    'hb_buffer_deserialize_glyphs': ('font',),
    'hb_buffer_serialize_glyphs': ('font',),
    'sk_bitmap_extract_alpha': ('paint',),
    'sk_canvas_draw_annotation': ('value',),
    'sk_canvas_draw_atlas': ('paint',),
    'sk_canvas_draw_image': ('cpaint',),
    'sk_canvas_draw_image_lattice': ('paint',),
    'sk_canvas_draw_image_nine': ('paint',),
    'sk_canvas_draw_image_rect': ('cpaint',),
    'sk_canvas_draw_link_destination_annotation': ('value',),
    'sk_canvas_draw_mesh': ('blender',),
    'sk_canvas_draw_named_destination_annotation': ('value',),
    'sk_canvas_draw_picture': ('cpaint',),
    'sk_canvas_draw_url_annotation': ('value',),
    'sk_canvas_save_layer': ('cpaint',),
    'sk_font_break_text': ('paint',),
    'sk_font_get_widths_bounds': ('paint',),
    'sk_font_measure_text_no_return': ('paint',),
    'sk_font_new_with_values': ('typeface',),
    'sk_font_set_typeface': ('value',),
    'sk_fontstyleset_get_style': ('fs', 'style',),
    'sk_graphite_context_make_recorder': ('imageProvider',),
    'sk_graphite_image_wrap_texture': ('colorSpace',),
    'sk_graphite_surface_make_render_target': ('props',),
    'sk_graphite_surface_wrap_backend_texture': ('colorSpace', 'props',),
    'sk_image_new_from_picture': ('paint', 'colorSpace', 'props',),
    'sk_imagefilter_new_arithmetic': ('background', 'foreground',),
    'sk_imagefilter_new_blend': ('background', 'foreground',),
    'sk_imagefilter_new_blender': ('background', 'foreground',),
    'sk_imagefilter_new_blur': ('input',),
    'sk_imagefilter_new_color_filter': ('input',),
    'sk_imagefilter_new_crop': ('input',),
    'sk_imagefilter_new_dilate': ('input',),
    'sk_imagefilter_new_displacement_map_effect': ('color',),
    'sk_imagefilter_new_distant_lit_diffuse': ('input',),
    'sk_imagefilter_new_distant_lit_specular': ('input',),
    'sk_imagefilter_new_drop_shadow': ('input',),
    'sk_imagefilter_new_drop_shadow_only': ('input',),
    'sk_imagefilter_new_erode': ('input',),
    'sk_imagefilter_new_magnifier': ('input',),
    'sk_imagefilter_new_matrix_convolution': ('input',),
    'sk_imagefilter_new_matrix_transform': ('input',),
    'sk_imagefilter_new_merge_simple': ('first', 'second',),
    'sk_imagefilter_new_offset': ('input',),
    'sk_imagefilter_new_point_lit_diffuse': ('input',),
    'sk_imagefilter_new_point_lit_specular': ('input',),
    'sk_imagefilter_new_shader': ('shader',),
    'sk_imagefilter_new_spot_lit_diffuse': ('input',),
    'sk_imagefilter_new_spot_lit_specular': ('input',),
    'sk_mesh_index_buffer_update': ('context',),
    'sk_mesh_make': ('error',),
    'sk_mesh_make_indexed': ('error',),
    'sk_mesh_vertex_buffer_update': ('context',),
    'sk_meshspecification_make': ('cs', 'error',),
    'sk_paint_set_blender': ('blender',),
    'sk_paint_set_color4f': ('colorspace',),
    'sk_paint_set_colorfilter': ('param1',),
    'sk_paint_set_imagefilter': ('param1',),
    'sk_paint_set_maskfilter': ('param1',),
    'sk_paint_set_path_effect': ('effect',),
    'sk_paint_set_shader': ('param1',),
    'sk_path_is_rrect': ('bounds',),
    'sk_pathmeasure_set_path': ('path',),
    'sk_picture_recorder_begin_recording_with_bbh_factory': ('param2',),
    'sk_runtimeeffect_make_blender': ('uniforms',),
    'sk_runtimeeffect_make_color_filter': ('uniforms',),
    'sk_runtimeeffect_make_shader': ('uniforms',),
    'sk_shader_new_linear_gradient_color4f': ('colorspace',),
    'sk_shader_new_radial_gradient_color4f': ('colorspace',),
    'sk_shader_new_sweep_gradient_color4f': ('colorspace',),
    'sk_shader_new_two_point_conical_gradient_color4f': ('colorspace',),
    'sk_surface_draw': ('paint',),
    'sk_surface_draw_with_sampling': ('paint',),
    'sk_surface_new_raster': ('param2',),
    'sk_surface_new_raster_direct': ('props',),
    'sk_textblob_get_intercepts': ('paint',),
    'skottie_animation_seek': ('ic',),
    'skottie_animation_seek_frame': ('ic',),
    'skottie_animation_seek_frame_time': ('ic',),
    'skresources_data_uri_resource_provider_proxy_make': ('rp',),
}

# The parameters for which a disposed object does no harm: the native function looks for null and gives or draws nothing, or
# takes its default. An application can depend on that, so these calls do not throw. Found by calling every public member
# with disposed objects (DisposedObjectTests). Before you add one, read in the native source that the check for null comes
# before every use: hb_face_reference_table, for example, only looks harmless while the tag is zero.
NULL_IS_HARMLESS = {
    'hb_buffer_set_unicode_funcs': ('unicode_funcs',),
    'hb_face_count': ('blob',),
    'hb_face_create': ('blob',),
    'hb_font_create': ('face',),
    'hb_font_set_funcs': ('klass',),
    'sk_bitmap_extract_subset': ('dst',),
    'sk_bitmap_peek_pixels': ('cpixmap',),
    'sk_canvas_draw_atlas': ('atlas',),
    'sk_canvas_draw_drawable': ('cdrawable',),
    'sk_canvas_draw_image': ('cimage',),
    'sk_canvas_draw_image_lattice': ('image',),
    'sk_canvas_draw_image_rect': ('cimage',),
    'sk_canvas_draw_picture': ('cpicture',),
    'sk_canvas_draw_text_blob': ('text',),
    'sk_canvas_draw_vertices': ('vertices',),
    'sk_codec_new_from_data': ('data',),
    'sk_codec_new_from_stream': ('stream',),
    'sk_colorfilter_new_compose': ('outer', 'inner',),
    'sk_colorfilter_new_lerp': ('filter0', 'filter1',),
    'sk_colorspace_equals': ('src', 'dst',),
    'sk_colorspace_is_srgb': ('colorspace',),
    'sk_document_create_pdf_from_stream': ('stream',),
    'sk_document_create_pdf_from_stream_with_metadata': ('stream',),
    'sk_document_create_xps_from_stream': ('stream',),
    'sk_document_create_xps_from_stream_with_options': ('stream',),
    'sk_fontmgr_create_from_data': ('data',),
    'sk_fontmgr_create_from_stream': ('stream',),
    'sk_graphite_image_make_texture': ('recorder', 'image',),
    'sk_graphite_image_wrap_texture': ('recorder',),
    'sk_graphite_surface_make_render_target': ('recorder',),
    'sk_graphite_surface_wrap_backend_texture': ('recorder',),
    'sk_image_make_with_filter_raster': ('cimage', 'filter',),
    'sk_image_new_from_encoded': ('cdata',),
    'sk_image_new_from_picture': ('picture',),
    'sk_image_new_raster_data': ('pixels',),
    'sk_image_peek_pixels': ('pixmap',),
    'sk_imagefilter_new_color_filter': ('cf',),
    'sk_imagefilter_new_compose': ('outer', 'inner',),
    'sk_imagefilter_new_displacement_map_effect': ('displacement', 'color',),
    'sk_imagefilter_new_image': ('image',),
    'sk_imagefilter_new_image_simple': ('image',),
    'sk_imagefilter_new_picture': ('picture',),
    'sk_imagefilter_new_picture_with_rect': ('picture',),
    'sk_imagefilter_new_tile': ('input',),
    'sk_maskfilter_new_shader': ('cshader',),
    'sk_memorystream_new_with_skdata': ('data',),
    'sk_mesh_index_buffer_copy': ('buffer',),
    'sk_mesh_make': ('spec',),
    'sk_mesh_make_indexed': ('spec',),
    'sk_mesh_vertex_buffer_copy': ('buffer',),
    'sk_nway_canvas_add_canvas': ('canvas',),
    'sk_nway_canvas_remove_canvas': ('canvas',),
    'sk_path_effect_create_compose': ('outer', 'inner',),
    'sk_path_effect_create_sum': ('first', 'second',),
    'sk_picture_deserialize_from_data': ('data',),
    'sk_picture_deserialize_from_stream': ('stream',),
    'sk_region_translate': ('r',),
    'sk_shader_new_blend': ('dst', 'src',),
    'sk_shader_new_blender': ('dst', 'src',),
    'sk_shader_new_color4f': ('colorspace',),
    'sk_shader_with_color_filter': ('filter',),
    'sk_surface_peek_pixels': ('pixmap',),
    'sk_webpencoder_encode': ('dst',),
    'skottie_animation_builder_set_font_manager': ('fontManager',),
    'skottie_animation_builder_set_resource_provider': ('resourceProvider',),
    'skresources_caching_resource_provider_proxy_make': ('rp',),
    'sksg_invalidation_controller_begin': ('instance',),
    'sksg_invalidation_controller_end': ('instance',),
}

SIGNATURE = r'(?P<access>internal|public) static (?:unsafe )?{partial}(?P<returns>[^\n(=]+?) (?P<name>\w+)(?P<space> ?)\((?P<parameters>[^\n]*?)\)'

DECLARATION = re.compile(
    r'^(?P<indent>[ \t]*)\[LibraryImport ?\((?:' + LIBRARIES + r'), EntryPoint = "\w+"\)\][ \t]*\n'
    r'(?P<attributes>(?:[ \t]*\[[^\n]*\][ \t]*\n)*)'
    r'[ \t]*' + SIGNATURE.format(partial='partial ') + r';[ \t]*$', re.M)

FORWARDER = re.compile(
    r'^(?P<indent>[ \t]*)' + SIGNATURE.format(partial='') + r' =>\n[ \t]*Backend\.(?P=name) ?\([^\n]*\);$', re.M)


class Function:
    """One native function: its declaration, exactly as in the API file, and the parts of its signature."""

    def __init__(self, declaration, handles=()):
        self.text = declaration[0]
        self.indent = declaration['indent']
        self.access = declaration['access']
        self.returns = plain(declaration['returns'])
        self.name = declaration['name']
        self.space = declaration['space']
        self.parameters = [plain(p) for p in split_parameters(declaration['parameters'])]
        self.handles = handles

    @property
    def signature(self):
        return self.name + self.space + '(' + ', '.join(self.parameters) + ')'

    @property
    def call(self):
        return self.name + self.space + '(' + ', '.join(p.rsplit(' ', 1)[1] for p in self.parameters) + ')'

    @property
    def contract(self):
        """What a caller compiled against this function depends on: everything but the parameters' names."""
        return contract_line(self.returns + ' ' + self.name, self.parameters)

    def method(self, modifiers, body, depth=1):
        margin = self.indent * depth
        return f'{margin}{modifiers} {self.returns} {self.signature} =>\n{margin}{self.indent}{body};'

    def forwarder(self):
        arguments = ', '.join(self.checked(*p.rsplit(' ', 1)) for p in self.parameters)
        return self.method(self.access + ' static', f'Backend.{self.name}{self.space}({arguments})')

    def checked(self, kind, name):
        """An argument, inside the check for a disposed object where there is one."""
        if kind not in self.handles or kind in BARE_HANDLES or LIFETIME.search(self.name):
            return name
        if name.lstrip('@') in NULL_IS_NONE.get(self.name, ()) + NULL_IS_HARMLESS.get(self.name, ()):
            return name
        if kind not in HANDLES:
            raise SystemExit(f'{self.name}: a handle type this script does not know: {kind}. Add it to HANDLES or BARE_HANDLES')
        return f'NativeHandle.Live{self.space}({name}, "{HANDLES[kind]}")'

    def virtual(self):
        return self.method('internal virtual', f'throw NativeBackend.NotSupported{self.space}(nameof{self.space}({self.name}))')

    def override(self):
        return self.method('internal override', 'Native.' + self.call)


def split_parameters(text):
    parts, depth, current = [], 0, ''
    for character in text:
        depth += (character in '(<[') - (character in ')>]')
        if character == ',' and depth == 0:
            parts.append(current)
            current = ''
        else:
            current += character
    return parts + [current] if current.strip() else parts


def plain(text):
    """A type or parameter without its comments and marshalling attributes."""
    text = re.sub(r'/\*.*?\*/', '', text)
    text = re.sub(r'\[MarshalAs ?\((?:[^()]|\([^)]*\))*\)\]', '', text)
    if text.lstrip().startswith('[') or re.search(r'(?<!@)\b(?:ref|out|in|params)\b|=', text):
        raise SystemExit('a parameter form this script does not know: ' + text)
    return re.sub(r'\s+', ' ', text).strip()


def contract_line(name, parameters):
    return name + '(' + ', '.join(p.rsplit(' ', 1)[0] for p in parameters) + ')'


def contract_text(root, functions):
    """The file with the hash; `functions` holds the class and the contract line of every operation."""
    lines = [f'{api}: {line}' for api, line in functions]
    path = root / BACKEND
    # A method up to its semicolon, a property up to its accessors.
    members = re.findall(r'^    public abstract (?!unsafe class|class)([^;{]+?)\s*(;|\{[^}]*\})', path.read_text(encoding='utf-8'), re.M)
    if not members:
        raise SystemExit(f'no abstract members found in {path}')
    for member, accessors in members:
        method = re.fullmatch(r'([^(]+)\((.*)\)', re.sub(r'\s+', ' ', member))
        lines.append('NativeBackend: ' + (contract_line(method[1], [p.strip() for p in split_parameters(method[2])]) if method
                                          else re.sub(r'\s+', ' ', member + ' ' + accessors)))
    value = hashlib.sha256('\n'.join(sorted(lines)).encode('utf-8')).hexdigest()[:16].upper()
    return ('namespace CodeBrix.GraphicsCore;\n\n'
            f'// Written by tools/native-layer/native_layer.py from the API files and {path.name}; do not edit.\n'
            '/// <summary>What this assembly and its platform library must agree on.</summary>\n'
            'internal static class NativeLayerContract\n{\n'
            '    /// <summary>\n'
            '    /// A hash of the names and signatures of all native operations and of the abstract members of\n'
            '    /// <see cref="NativeBackend" />. The compiler copies it into the platform library, which reports it back.\n'
            '    /// </summary>\n'
            f'    internal const ulong Hash = 0x{value};\n}}\n')


def usings(source, code, extra):
    """The using block for a file holding `code`: the API file's namespaces, and the aliases that occur in `code`."""
    names, aliases = set(extra), []
    for line in re.findall(r'^using [^;\n(]+;', source, re.M):
        alias = re.match(r'using (\w+) =', line)
        if not alias:
            name = line[len('using '):-1]
            # Only the declarations need the interop attributes.
            if not name.startswith('System.Runtime.') or 'LibraryImport' in code:
                names.add(name)
        elif re.search(r'\b' + alias[1] + r'\b', code):
            aliases.append(line)
    ordered = sorted(names, key=lambda name: (name.split('.')[0] != 'System', name))
    block = ''.join(f'using {name};\n' for name in ordered) + ''.join(line + '\n' for line in aliases)
    return block + '\n' if block else ''


def file_text(source, namespace, class_line, source_name, body, extra=()):
    return (usings(source, body, extra) + f'namespace {namespace};\n\n'
            f'// Written by tools/native-layer/native_layer.py from {source_name}; do not edit.\n'
            f'{class_line}\n{{\n{body}\n}}\n')


def overrides_by_hand(root, name):
    """The operations that files not written by this script override in a class of the desktop project."""
    names = set()
    for path in sorted((root / DESKTOP).rglob(name + '*.cs')):
        source = path.read_text(encoding='utf-8')
        if not {'bin', 'obj'} & set(path.parts) and '// Written by tools/native-layer/native_layer.py' not in source:
            names.update(re.findall(r'^[ \t]*internal override [^(\n]*?(\w+) ?\(', source, re.M))
    return names


class ApiFile:
    """A file of the main library with native functions, and the two files that belong to it."""

    def __init__(self, root, path, source):
        self.path, self.source = path, source
        relative = path.relative_to(root / MAIN)
        self.virtual_path = path.with_name('Native' + path.name)
        self.desktop_path = root / DESKTOP / relative.with_name('Desktop' + path.name)
        self.api = next(m[1] for m in re.finditer(r'\bpartial class (\w+)', source) if m[1] in APIS)
        self.namespace = re.search(r'^namespace ([\w.]+)', source, re.M)[1]
        self.by_hand = overrides_by_hand(root, 'Desktop' + self.api)
        self.handles = set(re.findall(r'^using (\w+) = System\.IntPtr;', source, re.M))
        self.split_before = {}
        if self.desktop_path.exists():
            for m in DECLARATION.finditer(self.desktop_path.read_text(encoding='utf-8')):
                # One level of indentation deeper than in the API file.
                unit = m['indent'][:len(m['indent']) // 2]
                text = re.sub('^' + unit, '', m[0], flags=re.M)
                self.split_before[m['name']] = DECLARATION.match(text)

    def declaration_of(self, match):
        if match.re is DECLARATION:
            return match
        if match['name'] not in self.split_before:
            raise SystemExit(f'{self.path}: {match["name"]} is a forwarder, but {self.desktop_path} does not declare it')
        return self.split_before[match['name']]

    @staticmethod
    def utf8(match):
        """The declaration with its texts in UTF-8, which is what the native libraries read. LPStr is the code page on Windows."""
        return DECLARATION.match(match[0].replace('UnmanagedType.LPStr', 'UnmanagedType.LPUTF8Str'))

    def matches(self):
        found = list(DECLARATION.finditer(self.source)) + list(FORWARDER.finditer(self.source))
        return sorted(found, key=lambda match: match.start())

    def replace(self, matches, texts):
        result, position = '', 0
        for match, text in zip(matches, texts):
            result += self.source[position:match.start()] + text
            position = match.end()
        return result + self.source[position:]

    def split(self):
        matches = self.matches()
        functions = [Function(self.utf8(self.declaration_of(match)), self.handles) for match in matches]
        unit = functions[0].indent
        virtuals = '\n\n'.join(f.virtual() for f in functions)
        overrides = '\n\n'.join(f.override() for f in functions if f.name not in self.by_hand)
        declarations = '\n\n'.join(re.sub('^', unit, f.text, flags=re.M) for f in functions)
        desktop = (f'{overrides}\n\n{unit}internal static unsafe partial class Native\n{unit}{{\n{declarations}\n{unit}}}')
        return [(self.api, f.contract) for f in functions], {
            self.path: self.replace(matches, [f.forwarder() for f in functions]),
            self.virtual_path: file_text(self.source, self.namespace, f'internal abstract unsafe partial class Native{self.api}',
                                         self.path.name, virtuals),
            self.desktop_path: file_text(self.source, DESKTOP_NAMESPACE, f'internal sealed unsafe partial class Desktop{self.api}',
                                         self.path.name, desktop, (self.namespace,)),
        }

    def join(self):
        matches = self.matches()
        return matches, {self.path: self.replace(matches, [self.declaration_of(match)[0] for match in matches])}


def written_files(root):
    """The files of parts 2 and 3, and the one with the hash, that are in the repository now."""
    for folder in (MAIN, DESKTOP):
        for path in sorted((root / folder).rglob('*.cs')):
            if not {'bin', 'obj'} & set(path.parts) and '// Written by tools/native-layer/native_layer.py' in path.read_text(encoding='utf-8'):
                yield path


def api_files(root):
    written = set(written_files(root))
    for path in sorted((root / MAIN).rglob('*.cs')):
        if {'bin', 'obj'} & set(path.parts) or path in written:
            continue
        source = path.read_text(encoding='utf-8-sig')
        if DECLARATION.search(source) or FORWARDER.search(source):
            yield ApiFile(root, path, source)


def main():
    if len(sys.argv) not in (2, 3) or sys.argv[1] not in ('split', 'check', 'join'):
        raise SystemExit('usage: native_layer.py split|check|join [<repository root>]')
    command = sys.argv[1]
    root = Path(sys.argv[2] if len(sys.argv) == 3 else Path(__file__).parents[2]).resolve()

    functions, wanted, sources = [], {}, list(api_files(root))
    for api_file in sources:
        found, files = api_file.join() if command == 'join' else api_file.split()
        functions += found
        wanted.update(files)
    if not functions:
        raise SystemExit('no native functions found under ' + str(root / MAIN))
    if command != 'join':
        wanted[root / CONTRACT] = contract_text(root, functions)

    left = [text for path, text in wanted.items() if path.is_relative_to(root / MAIN)
            for text in re.findall(r'\[LibraryImport ?\((?:' + LIBRARIES + r')[^\n]*', text)]
    if command != 'join' and left:
        raise SystemExit('declarations this script cannot read:\n    ' + '\n    '.join(left))

    changed = [path for path, text in wanted.items() if not path.exists() or path.read_text(encoding='utf-8') != text]
    stale = [path for path in written_files(root) if path not in wanted]
    for path in changed + stale:
        print(('delete ' if path in stale else 'write  ') + str(path.relative_to(root)))
    if command != 'check':
        for path in changed:
            path.parent.mkdir(parents=True, exist_ok=True)
            path.write_text(wanted[path], encoding='utf-8', newline='\n')
        for path in stale:
            path.unlink()
    print(f'{len(functions)} native functions in {len(sources)} API files; {len(changed)} files {"differ" if command == "check" else "written"}, '
          f'{len(stale)} {"stale" if command == "check" else "deleted"}')
    if command == 'check' and (changed or stale):
        raise SystemExit(1)


main()
