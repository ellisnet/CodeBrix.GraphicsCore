#!/usr/bin/env python3
# Runs native_layer.py and android_webgpu.py on small trees in a temporary folder and checks what they write.
# Usage: python3 -I run.py
import contextlib
import importlib.util
import io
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

sys.dont_write_bytecode = True  # android_webgpu.py is imported here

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

# ---- android_webgpu.py ------------------------------------------------------------------------------------------------

BINDING, ANDROID = MAIN + '/WebGpu/Native/Generated', 'src/CodeBrix.GraphicsCore.Android/WebGpu'

FUNCTIONS = '''internal abstract unsafe class NativeWebGpu
{
    internal virtual uint BufferGetSize(Buffer buffer) =>
        throw NativeBackend.NotSupported(nameof(BufferGetSize));
    internal virtual Status DeviceGetLimits(Device device, Limits* limits) =>
        throw NativeBackend.NotSupported(nameof(DeviceGetLimits));
    internal virtual void QueueSubmit(Queue queue, nuint count, CommandBuffer* commands) =>
        throw NativeBackend.NotSupported(nameof(QueueSubmit));
}
'''

TABLE = '''public unsafe struct CodebrixProcTable
{
    public delegate* unmanaged[Cdecl]<Buffer, uint> BufferGetSize;
    public delegate* unmanaged[Cdecl]<Device, Limits*, Status> DeviceGetLimits;
    public delegate* unmanaged[Cdecl]<Queue, nuint, CommandBuffer*, void> QueueSubmit;
}
'''


def generator(shared):
    """android_webgpu.py with another list SHARED."""
    spec = importlib.util.spec_from_file_location('android_webgpu', SCRIPT.with_name('android_webgpu.py'))
    module = importlib.util.module_from_spec(spec)
    spec.loader.exec_module(module)
    module.SHARED = shared
    return module


def android(root, command, shared):
    """The exit code; the message of a run that stopped."""
    try:
        with contextlib.redirect_stdout(io.StringIO()):
            return generator(shared).main([command, str(root)])
    except SystemExit as stop:
        return str(stop)


with tempfile.TemporaryDirectory(prefix='codebrix-android-webgpu.') as folder:
    root = Path(folder)
    (root / BINDING).mkdir(parents=True)
    (root / ANDROID).mkdir(parents=True)
    for name in ('Bitflags', 'Structs', 'Callbacks'):
        (root / BINDING / (name + '.g.cs')).write_text('', encoding='utf-8')
    (root / BINDING / 'Enums.g.cs').write_text('public enum Status : uint\n{\n}\n', encoding='utf-8')
    (root / BINDING / 'Handles.g.cs').write_text('public readonly partial record struct Buffer\npublic readonly partial record struct Device\npublic readonly partial record struct Queue\n', encoding='utf-8')
    (root / BINDING / 'ModuleInterop.g.cs').write_text(TABLE, encoding='utf-8')
    (root / BINDING / 'NativeFunctions.g.cs').write_text(FUNCTIONS, encoding='utf-8')
    hand = root / ANDROID / 'AndroidWebGpu.cs'
    hand.write_text('    internal override Status DeviceGetLimits(Device device, Limits* limits)\n', encoding='utf-8')
    written = root / ANDROID / 'Generated/NativeModuleCalls.g.cs'

    def entry(name):
        """How the table gets a function: direct, as an entry point that exists and is guarded, or wrong."""
        text = written.read_text(encoding='utf-8')
        line = re.search(r'table->' + name + r' = (.*);', text)[1]
        point = re.search(r'    private static \S+ ' + name + r'\(.*\)\n    \{\n        try\n        \{\n            (?:return )?Gpu\.' + name + r'\(.*\);\n        \}\n        catch \(Exception exception\)', text)
        if line.endswith('engine->' + name) and not point:
            return 'direct'
        return 'entry point' if line == '&' + name and point else 'wrong'

    expect('android: check fails before the first split', android(root, 'check', ['QueueSubmit']) == 1)
    expect('android: split runs', android(root, 'split', ['QueueSubmit']) == 0)
    expect('android: check passes after split', android(root, 'check', ['QueueSubmit']) == 0)
    expect('android: a function that only casts is the engine\'s own in the table', entry('BufferGetSize') == 'direct')
    expect('android: a shared function has an entry point', entry('QueueSubmit') == 'entry point')
    expect('android: a function overridden by hand has an entry point', entry('DeviceGetLimits') == 'entry point')
    expect('android: it returns an error when it fails', 'return Status.Error;' in written.read_text(encoding='utf-8'))

    expect('android: check fails when a function moves to SHARED', android(root, 'check', ['BufferGetSize', 'QueueSubmit']) == 1)
    android(root, 'split', ['BufferGetSize', 'QueueSubmit'])
    expect('android: it has an entry point then', entry('BufferGetSize') == 'entry point')
    android(root, 'split', ['QueueSubmit'])
    replace(written, '&QueueSubmit', '(delegate* unmanaged[Cdecl]<Queue, nuint, CommandBuffer*, void>)engine->QueueSubmit')
    expect('android: check fails for a direct entry put in by hand', android(root, 'check', ['QueueSubmit']) == 1)
    android(root, 'split', ['QueueSubmit'])

    failures = root / ANDROID / 'NativeModuleCalls.cs'
    failures.write_text('    private static void DeviceGetLimitsFailed(Device device, Limits* limits)\n', encoding='utf-8')
    android(root, 'split', ['QueueSubmit'])
    expect('android: a method for the failure is called', 'DeviceGetLimitsFailed(device, limits);' in written.read_text(encoding='utf-8'))
    failures.write_text('    private static void BufferGetSizeFailed(Buffer buffer)\n', encoding='utf-8')
    expect('android: one for a function without an entry point is refused', 'BufferGetSizeFailed' in str(android(root, 'split', ['QueueSubmit'])))
    failures.unlink()

    replace(root / BINDING / 'ModuleInterop.g.cs', ' BufferGetSize;', ' BufferGetWidth;')
    expect('android: a table with another function is refused', 'BufferGet' in str(android(root, 'split', ['QueueSubmit'])))
    replace(root / BINDING / 'ModuleInterop.g.cs', ' BufferGetWidth;', ' BufferGetSize;')
    (root / BINDING / 'Enums.g.cs').write_text('public enum Status : uint\npublic enum Mood : uint\n', encoding='utf-8')
    replace(root / BINDING / 'NativeFunctions.g.cs', 'virtual Status DeviceGetLimits', 'virtual Mood DeviceGetLimits')
    expect('android: a return type without a value for a failure is refused', 'ON_FAILURE' in str(android(root, 'split', ['QueueSubmit'])))

print('all passed' if not failed else f'{failed} failed')
sys.exit(failed != 0)
