#!/usr/bin/env python3
# Runs native_layer.py on a small tree in a temporary folder and checks what it writes.
# Usage: python3 -I run.py
import re
import subprocess
import sys
import tempfile
from pathlib import Path

SCRIPT = Path(__file__).resolve().parents[1] / 'native_layer.py'
MAIN, DESKTOP = 'src/CodeBrix.GraphicsCore', 'src/CodeBrix.GraphicsCore.Desktop'
API, CONTRACT = MAIN + '/Skia/SkiaApi_canvas.cs', MAIN + '/NativeLayerContract.cs'

DECLARATIONS = '''using System;
using System.Runtime.InteropServices;

namespace CodeBrix.GraphicsCore.Skia;

internal unsafe partial class SkiaApi
{
\t// void sk_canvas_clear(sk_canvas_t* ccanvas, sk_color_t color)
\t[LibraryImport (SKIA, EntryPoint = "codebrix_sk_canvas_clear")]
\tinternal static partial void sk_canvas_clear (IntPtr ccanvas, UInt32 color);

\t[LibraryImport (SKIA, EntryPoint = "codebrix_sk_canvas_get_count")]
\tinternal static partial Int32 sk_canvas_get_count (IntPtr canvas);
}
'''

BACKEND = '''namespace CodeBrix.GraphicsCore;

internal abstract unsafe class NativeBackend
{
    public abstract NativeSkiaApi CreateSkiaApi();

    public abstract string LibraryPath { get; }
}
'''

failed = 0


def expect(what, condition):
    global failed
    failed += not condition
    print(('ok    ' if condition else 'FAIL  ') + what)


def run(root, command):
    return subprocess.run([sys.executable, '-I', str(SCRIPT), command, str(root)], capture_output=True, text=True).returncode


def replace(path, old, new):
    text = path.read_text(encoding='utf-8')
    if old not in text:
        raise SystemExit(f'the fixture has no "{old}" in {path.name}')
    path.write_text(text.replace(old, new), encoding='utf-8')


def contract(root):
    return re.search(r'const ulong Hash = (0x[0-9A-F]{16});', (root / CONTRACT).read_text(encoding='utf-8'))[1]


def snapshot(root):
    return {path: path.read_bytes() for path in root.rglob('*.cs')}


with tempfile.TemporaryDirectory(prefix='codebrix-native-layer.') as folder:
    root = Path(folder)
    (root / API).parent.mkdir(parents=True)
    (root / DESKTOP).mkdir(parents=True)
    (root / API).write_text(DECLARATIONS, encoding='utf-8')
    (root / MAIN / 'NativeBackend.cs').write_text(BACKEND, encoding='utf-8')
    desktop = root / DESKTOP / 'Skia/DesktopSkiaApi_canvas.cs'
    backend = root / MAIN / 'NativeBackend.cs'

    expect('check fails before the first split', run(root, 'check') == 1)
    expect('split runs', run(root, 'split') == 0)
    expect('the declaration is in the desktop library', 'codebrix_sk_canvas_clear' in desktop.read_text(encoding='utf-8'))
    expect('the main library has no declaration left', 'LibraryImport' not in (root / API).read_text(encoding='utf-8'))
    expect('check passes after split', run(root, 'check') == 0)
    written, first = snapshot(root), contract(root)
    run(root, 'split')
    expect('a second split changes nothing', snapshot(root) == written)

    replace(root / CONTRACT, first, '0x0000000000000000')
    expect('check fails when the hash is stale', run(root, 'check') == 1)
    run(root, 'split')
    expect('split puts the same hash back', contract(root) == first)

    def changed(what, path, old, new, differs):
        """Changes one thing, compares the hash with the first one, and changes it back."""
        run(root, 'join')
        replace(path, old, new)
        expect('split runs with ' + what, run(root, 'split') == 0)
        expect(f'the hash {"changes with" if differs else "stays the same with"} {what}', (contract(root) != first) == differs)
        run(root, 'join')
        replace(path, new, old)
        run(root, 'split')

    changed('another parameter type', root / API, 'UInt32 color', 'Int32 color', True)
    changed('another return type', root / API, 'partial Int32 sk_canvas_get_count', 'partial Int64 sk_canvas_get_count', True)
    changed('another operation name', root / API, 'static partial void sk_canvas_clear', 'static partial void sk_canvas_wipe', True)
    changed('another parameter name', root / API, 'UInt32 color)', 'UInt32 colour)', False)
    changed('another abstract member of NativeBackend', backend, 'string LibraryPath', 'object LibraryPath', True)
    expect('the first hash is back at the end', contract(root) == first)

    hand = root / DESKTOP / 'Skia/DesktopSkiaApi.cs'
    hand.write_text('internal sealed partial class DesktopSkiaApi\n{\n    internal override void sk_canvas_clear (IntPtr ccanvas, UInt32 color) => Native.sk_canvas_clear (ccanvas, color);\n}\n', encoding='utf-8')
    run(root, 'split')
    text = desktop.read_text(encoding='utf-8')
    expect('an override written by hand is left out', 'override void sk_canvas_clear' not in text and 'override Int32 sk_canvas_get_count' in text)
    expect('its declaration stays', 'codebrix_sk_canvas_clear' in text)
    expect('the hash stays the same with it', contract(root) == first)
    hand.unlink()

    run(root, 'join')
    expect('join restores the declarations', (root / API).read_text(encoding='utf-8') == DECLARATIONS)
    expect('join deletes everything written', not desktop.exists() and not (root / CONTRACT).exists())

print('all passed' if not failed else f'{failed} failed')
sys.exit(failed != 0)
