#!/usr/bin/env python3
# ==============================================================================================
# export_lists.py - the exported-symbol files of the macOS and Windows builds
# ==============================================================================================
#
#   python3 export_lists.py skia --format=macho|coff --expected=<expected-exports-skia.txt>
#                                --out-dir=<dir>
#   python3 export_lists.py harfbuzz --format=macho|coff --nm=<nm> --archive=<archive>
#                                    --headers=<harfbuzz/src> --out-dir=<dir>
#
# Run by codebrix/BUILD.gn (GN actions) on macOS and Windows only; the Linux build uses a linker
# version script (gen_c_api_exports.py) and renames HarfBuzz in the object code
# (rename_hb_archive.py) instead.
#
# skia      from the expected list gen_c_api_exports.py wrote (codebrix_<C API name> + the WebGPU
#           layer's wgpu* names), writes into <out-dir>
#             macho: libCodeBrixSkia.exported_symbols.txt  ld -exported_symbols_list (Mach-O names
#                                                          carry a leading underscore)
#                    libCodeBrixSkia.undefines.rsp         one -Wl,-u,_codebrix_<name> per C API
#                                                          function (clang response file), so ld
#                                                          loads the libskia.a members defining them
#             coff:  CodeBrixSkia.def                      EXPORTS + every expected name
# harfbuzz  lists HarfBuzz's public functions in the compiled archive and exports each of them as
#           codebrix_<name> only - the same set the Linux build renames:
#             macho: every defined, EXTERNAL (default-visibility, not "private external", not weak)
#                    _hb_* symbol in `nm -m <archive>` (HB_EXTERN carries visibility("default"),
#                    everything else of HarfBuzz is hidden - Linux's criterion, readelf GLOBAL
#                    DEFAULT). Writes
#                      libcodebrix_harfbuzz.alias_list.txt        ld -alias_list: _hb_x _codebrix_hb_x
#                      libcodebrix_harfbuzz.exported_symbols.txt  ld -exported_symbols_list: _codebrix_hb_x
#             coff:  COFF has no visibility, so the public set is every function declared HB_EXTERN
#                    in HarfBuzz's headers (<headers>/*.h, *.hh) that the archive defines as an
#                    external symbol (`llvm-nm --defined-only --extern-only`). Writes
#                      codebrix_harfbuzz.def      EXPORTS codebrix_hb_x=hb_x (the DLL exports the
#                                                 prefixed name only)
#           and on both: expected-exports-harfbuzz.txt (codebrix_hb_x, sorted) for the gate.
# Every file is written with LF line endings.
# ==============================================================================================
import argparse
import os
import re
import subprocess
import sys


def write_lines(path, lines):
    with open(path, "w", encoding="utf-8", newline="\n") as f:
        for line in lines:
            f.write(line + "\n")


def read_list(path):
    names = []
    with open(path, encoding="utf-8") as f:  # universal newlines: LF or CRLF
        for line in f:
            line = line.split("#", 1)[0].strip()
            if line:
                names.append(line)
    return sorted(set(names))


def skia(args):
    names = read_list(args.expected)
    if not names:
        sys.exit(f"export_lists.py: {args.expected} lists no names")
    os.makedirs(args.out_dir, exist_ok=True)
    if args.format == "macho":
        write_lines(os.path.join(args.out_dir, "libCodeBrixSkia.exported_symbols.txt"), ["_" + n for n in names])
        write_lines(os.path.join(args.out_dir, "libCodeBrixSkia.undefines.rsp"),
                    ["-Wl,-u,_" + n for n in names if n.startswith("codebrix_")])
    else:
        write_lines(os.path.join(args.out_dir, "CodeBrixSkia.def"), ["EXPORTS"] + ["    " + n for n in names])
    print(f"export_lists.py skia ({args.format}): {len(names)} exports")


HB_DECL = re.compile(r"\bHB_EXTERN\b([^;{]*?)\b(hb_[A-Za-z0-9_]+)\s*\(", re.S)


def header_names(headers_dir):
    names = set()
    for f in sorted(os.listdir(headers_dir)):
        if not (f.endswith(".h") or f.endswith(".hh")):
            continue
        with open(os.path.join(headers_dir, f), encoding="utf-8", errors="replace") as fh:
            text = fh.read()
        text = re.sub(r"/\*.*?\*/", " ", text, flags=re.S)
        text = re.sub(r"//[^\n]*", " ", text)
        text = re.sub(r"(?m)^\s*#[^\n]*", " ", text)
        for m in HB_DECL.finditer(text):
            names.add(m.group(2))
    return names


# `nm -m` (Xcode's nm and llvm-nm alike) prints a defined default-visibility symbol as
#   0000000000001234 (__TEXT,__text) external _hb_blob_create
# and hidden ones as "private external", weak ones as "weak external", undefined ones as
# "(undefined) external". Newer nm versions (Xcode 27) add bracketed attributes after "external",
#   0000000000001234 (__TEXT,__text) external [cold func] _hb_buffer_create
# (a function with outlined .cold parts); those are allowed, or such functions would go unexported.
MACHO_EXTERNAL = re.compile(r"\(__[A-Za-z0-9_]+,[^)]*\) external (?:\[[^\]]*\] )*(_hb_[A-Za-z0-9_]+)\s*$")


def harfbuzz(args):
    if args.format == "macho":
        out = subprocess.check_output([args.nm, "-m", args.archive], text=True)
        names = sorted({m.group(1)[1:] for m in (MACHO_EXTERNAL.search(l) for l in out.splitlines()) if m})
    else:
        public = header_names(args.headers)
        if not public:
            sys.exit(f"export_lists.py: no HB_EXTERN declarations found in {args.headers}")
        out = subprocess.check_output([args.nm, "--defined-only", "--extern-only", "--format=just-symbols", args.archive],
                                      text=True)
        defined = {l.strip() for l in out.splitlines() if l.strip() and not l.strip().endswith(":")}
        names = sorted(public & defined)
    if not names:
        sys.exit(f"export_lists.py: no public hb_* functions found in {args.archive}")
    os.makedirs(args.out_dir, exist_ok=True)
    if args.format == "macho":
        write_lines(os.path.join(args.out_dir, "libcodebrix_harfbuzz.alias_list.txt"), [f"_{n} _codebrix_{n}" for n in names])
        write_lines(os.path.join(args.out_dir, "libcodebrix_harfbuzz.exported_symbols.txt"), [f"_codebrix_{n}" for n in names])
    else:
        write_lines(os.path.join(args.out_dir, "codebrix_harfbuzz.def"), ["EXPORTS"] + [f"    codebrix_{n}={n}" for n in names])
    write_lines(os.path.join(args.out_dir, "expected-exports-harfbuzz.txt"), [f"codebrix_{n}" for n in names])
    print(f"export_lists.py harfbuzz ({args.format}): {len(names)} public hb_* functions exported as codebrix_hb_*")


def main():
    p = argparse.ArgumentParser(description=__doc__)
    sub = p.add_subparsers(dest="what", required=True)
    s = sub.add_parser("skia")
    s.add_argument("--format", choices=["macho", "coff"], required=True)
    s.add_argument("--expected", required=True)
    s.add_argument("--out-dir", required=True)
    h = sub.add_parser("harfbuzz")
    h.add_argument("--format", choices=["macho", "coff"], required=True)
    h.add_argument("--nm", required=True)
    h.add_argument("--archive", required=True)
    h.add_argument("--headers", required=True)
    h.add_argument("--out-dir", required=True)
    args = p.parse_args()
    skia(args) if args.what == "skia" else harfbuzz(args)


if __name__ == "__main__":
    main()
