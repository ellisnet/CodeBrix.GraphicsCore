/*
 * coexistence-check.c - gate: our natives and the real SkiaSharp natives in ONE process
 *
 *   coexistence-check <libSkiaSharp.so> <libHarfBuzzSharp.so> <libCodeBrixSkia.so> <libcodebrix_harfbuzz.so>
 *
 * Loads SkiaSharp's libSkiaSharp.so and libHarfBuzzSharp.so FIRST and with RTLD_GLOBAL (the
 * worst case: their sk_* and hb_* symbols are then in the process-wide symbol scope), then our
 * libCodeBrixSkia.so and libcodebrix_harfbuzz.so, and calls into all four:
 *   - each Skia draws into its own raster surface (clear to a colour, read the pixel back) and
 *     reports its milestone;
 *   - each HarfBuzz reports its version and fills a buffer;
 *   - libCodeBrixSkia creates and releases a WebGPU instance (Dawn; no GPU needed).
 * It also checks that our libraries export none of the unprefixed sk_* / hb_* names.
 * Exit status 0 = every check passed. Built and run by linux/container-build.sh.
 */
#include <dlfcn.h>
#include <stdint.h>
#include <stdio.h>
#include <stdlib.h>
#include <string.h>

typedef struct {
    void*   colorspace;
    int32_t width;
    int32_t height;
    int     colorType;
    int     alphaType;
} imageinfo_t;

#define BGRA_8888_SK_COLORTYPE 6
#define PREMUL_SK_ALPHATYPE 2

static int failures = 0;

static void check(int ok, const char* what) {
    printf("  [%s] %s\n", ok ? "ok" : "FAIL", what);
    if (!ok) failures++;
}

static void* open_lib(const char* path, int flags) {
    void* h = dlopen(path, flags);
    if (!h) {
        printf("  [FAIL] dlopen %s: %s\n", path, dlerror());
        exit(2);
    }
    printf("  loaded %s\n", path);
    return h;
}

static void* sym(void* lib, const char* name) {
    void* p = dlsym(lib, name);
    if (!p) {
        printf("  [FAIL] missing symbol %s\n", name);
        exit(3);
    }
    return p;
}

static void skia_round_trip(void* lib, const char* prefix, uint32_t color) {
    char n[128];
#define S(fn) (snprintf(n, sizeof n, "%s%s", prefix, fn), sym(lib, n))
    int (*milestone)(void) = (int (*)(void))S("sk_version_get_milestone");
    int (*default8888)(void) = (int (*)(void))S("sk_colortype_get_default_8888");
    void* (*new_raster)(const imageinfo_t*, size_t, const void*) = (void* (*)(const imageinfo_t*, size_t, const void*))S("sk_surface_new_raster");
    void* (*get_canvas)(void*) = (void* (*)(void*))S("sk_surface_get_canvas");
    void (*clear)(void*, uint32_t) = (void (*)(void*, uint32_t))S("sk_canvas_clear");
    int (*read_pixels)(void*, imageinfo_t*, void*, size_t, int, int) = (int (*)(void*, imageinfo_t*, void*, size_t, int, int))S("sk_surface_read_pixels");
    void (*unref)(void*) = (void (*)(void*))S("sk_surface_unref");
#undef S
    imageinfo_t info = { NULL, 4, 4, default8888(), PREMUL_SK_ALPHATYPE };
    void* surface = new_raster(&info, 16, NULL);
    char what[256];
    snprintf(what, sizeof what, "%ssk_surface_new_raster (milestone %d)", prefix, milestone());
    check(surface != NULL, what);
    if (!surface) return;
    clear(get_canvas(surface), color);
    uint32_t px[16] = { 0 };
    /* read back as BGRA, whose uint32 value is the colour's 0xAARRGGBB on a little-endian CPU; the
       default 8888 type is BGRA on Linux and Windows but RGBA on macOS (both SkiaSharp's and ours) */
    imageinfo_t bgra = { NULL, 4, 4, BGRA_8888_SK_COLORTYPE, PREMUL_SK_ALPHATYPE };
    int ok = read_pixels(surface, &bgra, px, 16, 0, 0);
    snprintf(what, sizeof what, "%ssk_canvas_clear + %ssk_surface_read_pixels -> 0x%08x (want 0x%08x)", prefix, prefix, px[5], color);
    check(ok && px[5] == color, what);
    unref(surface);
}

static void harfbuzz_round_trip(void* lib, const char* prefix) {
    char n[128];
#define S(fn) (snprintf(n, sizeof n, "%s%s", prefix, fn), sym(lib, n))
    const char* (*version)(void) = (const char* (*)(void))S("hb_version_string");
    void* (*create)(void) = (void* (*)(void))S("hb_buffer_create");
    void (*add_utf8)(void*, const char*, int, unsigned, int) = (void (*)(void*, const char*, int, unsigned, int))S("hb_buffer_add_utf8");
    unsigned (*length)(void*) = (unsigned (*)(void*))S("hb_buffer_get_length");
    void (*destroy)(void*) = (void (*)(void*))S("hb_buffer_destroy");
#undef S
    void* b = create();
    add_utf8(b, "coexist", -1, 0, -1);
    char what[256];
    snprintf(what, sizeof what, "%shb_version_string %s, buffer length %u", prefix, version(), length(b));
    check(length(b) == 7, what);
    destroy(b);
}

int main(int argc, char** argv) {
    if (argc != 5) {
        fprintf(stderr, "usage: %s <libSkiaSharp.so> <libHarfBuzzSharp.so> <libCodeBrixSkia.so> <libcodebrix_harfbuzz.so>\n", argv[0]);
        return 64;
    }
    printf("--- coexistence: SkiaSharp natives loaded first (RTLD_GLOBAL), then ours ---\n");
    void* skiasharp = open_lib(argv[1], RTLD_NOW | RTLD_GLOBAL);
    void* harfbuzzsharp = open_lib(argv[2], RTLD_NOW | RTLD_GLOBAL);
    void* ours = open_lib(argv[3], RTLD_NOW | RTLD_LOCAL);
    void* ours_hb = open_lib(argv[4], RTLD_NOW | RTLD_LOCAL);

    skia_round_trip(skiasharp, "", 0xFF336699u);
    skia_round_trip(ours, "codebrix_", 0xFF996633u);
    skia_round_trip(skiasharp, "", 0xFF123456u);
    harfbuzz_round_trip(harfbuzzsharp, "");
    harfbuzz_round_trip(ours_hb, "codebrix_");

    void* (*create_instance)(const void*) = (void* (*)(const void*))sym(ours, "wgpuCreateInstance");
    void (*release_instance)(void*) = (void (*)(void*))sym(ours, "wgpuInstanceRelease");
    void* instance = create_instance(NULL);
    check(instance != NULL, "wgpuCreateInstance (Dawn) in libCodeBrixSkia");
    if (instance) release_instance(instance);

    check(dlsym(ours, "sk_canvas_clear") == NULL, "libCodeBrixSkia exports no unprefixed sk_canvas_clear");
    check(dlsym(ours_hb, "hb_buffer_create") == NULL, "libcodebrix_harfbuzz exports no unprefixed hb_buffer_create");

    printf("--- coexistence: %s ---\n", failures ? "FAILED" : "passed");
    return failures ? 1 : 0;
}
