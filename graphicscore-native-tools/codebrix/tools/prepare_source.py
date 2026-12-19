#!/usr/bin/env python3
# ==============================================================================================
# prepare_source.py - make (or refresh) the scratch copy of the Skia tree the build compiles
# ==============================================================================================
#
#   python3 prepare_source.py <vendored-skia> <codebrix-dir> <patches-dir> <scratch-skia>
#                             [<more-patches-dir>:<subdir> ...]
#
# The vendored tree (graphicscore-native-tools/skia/) is never modified: it must stay exactly
# what revendor.sh produces. The build compiles a copy of it instead, in which
#   1. every vendored file is mirrored (a file is copied only when its size or modification time
#      differs, so an unchanged file keeps its time stamp and ninja does not rebuild it; files
#      that are no longer vendored are deleted),
#   2. every file named by a patch in <patches-dir>/*.patch is the vendored file with the
#      patches applied (computed in a temporary folder, written only when the result differs
#      from what the copy already holds); each further <more-patches-dir>:<subdir> argument adds
#      the patches of that folder, written relative to <subdir> of the tree (for example the
#      WebGPU layer's codebrix/webgpu/dawn-patches/, relative to third_party/externals/dawn),
#   3. <codebrix-dir> (our own GN root, tools and C++) is overlaid as <scratch-skia>/codebrix/
#      (again written only when a file's content differs).
# The build output folder <scratch-skia>/out/ is left alone.
# ==============================================================================================
import filecmp
import os
import re
import shutil
import subprocess
import sys
import tempfile

vendored, codebrix_dir, patches_dir, dest = (os.path.abspath(p) for p in sys.argv[1:5])
KEEP_TOP = {"out", "codebrix"}  # never mirrored from / deleted by the vendored tree

# (patch file, sub-folder of the tree it is written against)
patches = [(os.path.join(patches_dir, p), "") for p in sorted(os.listdir(patches_dir)) if p.endswith(".patch")]
for extra in sys.argv[5:]:
    extra_dir, subdir = extra.split(":", 1)
    if os.path.isdir(extra_dir):
        patches += [(os.path.join(extra_dir, p), subdir) for p in sorted(os.listdir(extra_dir)) if p.endswith(".patch")]
patched = set()
for p, subdir in patches:
    for line in open(p, encoding="utf-8", errors="replace"):
        m = re.match(r"^\+\+\+ b/(\S+)", line)
        if m:
            patched.add(os.path.normpath(os.path.join(subdir, m.group(1))))

stats = {"copied": 0, "deleted": 0, "patched": 0, "overlaid": 0}


def same_meta(a, b):
    try:
        sa, sb = os.lstat(a), os.lstat(b)
    except FileNotFoundError:
        return False
    return sa.st_size == sb.st_size and int(sa.st_mtime) == int(sb.st_mtime)


def write_if_different(src, dst, key):
    if os.path.exists(dst) and filecmp.cmp(src, dst, shallow=False):
        return
    os.makedirs(os.path.dirname(dst), exist_ok=True)
    shutil.copyfile(src, dst)
    shutil.copymode(src, dst)
    stats[key] += 1


# 1. mirror the vendored tree
os.makedirs(dest, exist_ok=True)
seen = set()
for root, dirs, files in os.walk(vendored):
    rel_root = os.path.relpath(root, vendored)
    if rel_root == ".":
        dirs[:] = [d for d in dirs if d not in KEEP_TOP]
    for d in dirs:
        seen.add(os.path.normpath(os.path.join(rel_root, d)))
        os.makedirs(os.path.join(dest, rel_root, d), exist_ok=True)
    for f in files:
        rel = os.path.normpath(os.path.join(rel_root, f))
        seen.add(rel)
        if rel in patched:
            continue
        s, d = os.path.join(vendored, rel), os.path.join(dest, rel)
        if os.path.islink(s):
            if not (os.path.islink(d) and os.readlink(d) == os.readlink(s)):
                if os.path.lexists(d):
                    os.remove(d)
                os.symlink(os.readlink(s), d)
                stats["copied"] += 1
            continue
        if not same_meta(s, d):
            if os.path.islink(d):
                os.remove(d)
            shutil.copy2(s, d)
            stats["copied"] += 1

for root, dirs, files in os.walk(dest):
    rel_root = os.path.relpath(root, dest)
    if rel_root == ".":
        dirs[:] = [d for d in dirs if d not in KEEP_TOP]
    for d in list(dirs):
        rel = os.path.normpath(os.path.join(rel_root, d))
        if rel not in seen:
            full = os.path.join(root, d)
            if os.path.islink(full):
                os.remove(full)
            else:
                shutil.rmtree(full)
            dirs.remove(d)
            stats["deleted"] += 1
    for f in files:
        rel = os.path.normpath(os.path.join(rel_root, f))
        if rel not in seen:
            os.remove(os.path.join(root, f))
            stats["deleted"] += 1

# 2. patched files
if patches:
    with tempfile.TemporaryDirectory() as tmp:
        for rel in patched:
            s = os.path.join(vendored, rel)
            if os.path.exists(s):
                os.makedirs(os.path.dirname(os.path.join(tmp, rel)), exist_ok=True)
                shutil.copy2(s, os.path.join(tmp, rel))
        for p, subdir in patches:
            with open(p, "rb") as fh:
                r = subprocess.run(["patch", "-p1", "--forward", "--batch", "-s", "-d", os.path.join(tmp, subdir)],
                                   stdin=fh, capture_output=True, text=False)
            if r.returncode != 0:
                sys.stderr.write(r.stdout.decode(errors="replace") + r.stderr.decode(errors="replace"))
                sys.exit(f"prepare_source.py: {os.path.basename(p)} does not apply to the vendored tree")
            print(f"  patch applied: {os.path.relpath(p, os.path.dirname(codebrix_dir))}")
        for rel in sorted(patched):
            write_if_different(os.path.join(tmp, rel), os.path.join(dest, rel), "patched")

# 3. overlay codebrix/
overlay_dest = os.path.join(dest, "codebrix")
overlay_seen = set()
for root, dirs, files in os.walk(codebrix_dir):
    dirs[:] = [d for d in dirs if d != "__pycache__"]
    for f in files:
        rel = os.path.normpath(os.path.relpath(os.path.join(root, f), codebrix_dir))
        overlay_seen.add(rel)
        write_if_different(os.path.join(root, f), os.path.join(overlay_dest, rel), "overlaid")
for root, dirs, files in os.walk(overlay_dest, topdown=False):
    for f in files:
        rel = os.path.normpath(os.path.relpath(os.path.join(root, f), overlay_dest))
        if rel not in overlay_seen:
            os.remove(os.path.join(root, f))
            stats["deleted"] += 1
    if root != overlay_dest and not os.listdir(root):
        os.rmdir(root)

print("  scratch tree: {copied} copied, {deleted} deleted, {patched} patched, {overlaid} overlaid".format(**stats))
