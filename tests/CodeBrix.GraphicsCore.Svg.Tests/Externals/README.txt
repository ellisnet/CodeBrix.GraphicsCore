Externals/ - a third-party SVG TEST CORPUS
==========================================

The resvg SVG rendering test suite, which resvgTests renders and compares
pixel by pixel. None of this is authored by CodeBrix and none of it ships in
any NuGet package; it is read in place by the test project (Common/
TestPaths.cs), not copied to the output.

    Folder:   resvg/
    Upstream: https://github.com/wieslawsoltes/resvg (a fork of
              https://github.com/RazrFalcon/resvg)
    Commit:   a739aef5d01360ec238c886bc50674f31458df00 (the commit the
              Svg.Skia v4.2.0 release referenced, so the reference PNGs match
              the comparison thresholds in the test code)
    Licence:  Mozilla Public License 2.0 - resvg/LICENSE.txt
    Copied:   LICENSE.txt, README.md, tests/svg, tests/png, tests/images -
              byte for byte, from CodeBrix.SkiaSvg's externals/resvg, which
              holds that commit. Everything else of the repository (the Rust
              sources, tools, tests/fonts - the same fonts are in
              Assets/Fonts) is left out.

The W3C SVG 1.1 test suite that CodeBrix.SkiaSvg also carries is NOT here: its
pixel-comparison suite runs on macOS only (its reference images were made with
the macOS text rasterizer) and this repository has native libraries for Linux
x64 only, and its resources/ folder holds fonts under other licences (GNU
FreeFont, GPL-3.0-or-later). The thirteen W3C documents that tests running on
Linux use are in Assets/W3C with their notice.

Regenerating: copy the folders above from the upstream repository at the
pinned commit to the same paths. Do not reformat or edit anything here.
.gitattributes in the test project folder keeps every file byte for byte.
