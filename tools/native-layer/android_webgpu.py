#!/usr/bin/env python3
# Writes the WebGPU operations of the Android library: each one passed on to the public C# API of
# CodeBrix.WebGpu.Native, whose functions, structs, handles and enum values are the same ones under the same names.
#
#     internal override uint TextureGetWidth(Texture texture) =>
#         Engine.WebGpu.TextureGetWidth(Unsafe.BitCast<Texture, Engine.Texture>(texture));
#
# Reads  src/CodeBrix.GraphicsCore/WebGpu/Native/Generated/NativeFunctions.g.cs, which native_layer.py writes,
# writes src/CodeBrix.GraphicsCore.Android/WebGpu/Generated/AndroidFunctions.g.cs   the overrides
#        src/CodeBrix.GraphicsCore.Android/WebGpu/Generated/SharedGpuCalls.g.cs     the calls listed in SHARED
#        src/CodeBrix.GraphicsCore.Android/WebGpu/Generated/NativeModuleCalls.g.cs  the function table for native modules
#
# The table has the engine's own function for an operation whose override, written here, only casts. Every other operation,
# one listed in SHARED or overridden by hand, has an entry point in C# there, which calls the main library and lets no
# exception out. So the table of a native module follows by itself when an operation moves from one group to another.
#
# An operation that src/CodeBrix.GraphicsCore.Android/WebGpu/*.cs overrides by hand is left out. Write one by hand
# when the engine does something else than the desktop's, or cannot carry it out (NotOnAndroid).
#
# Only the names and signatures of the main library are read here. That the engine's are the same is what the compiler
# and the test WebGpuBindingTests check.
#
# What an entry point returns after an exception is in ON_FAILURE, or is zero. Where the function also promises something
# through its arguments, write the method <operation>Failed (the same parameters) by hand in NativeModuleCalls.cs.
#
# Usage: python3 -I android_webgpu.py split|check [<repository root>]        (default: the repository this file is in)
#
#   split   writes the three files. Run it after native_layer.py split, and after adding or removing an override by hand.
#   check   writes nothing; exits with 1 when split would change a file.
import re
import sys
from pathlib import Path

BINDING = 'src/CodeBrix.GraphicsCore/WebGpu/Native/Generated'
ANDROID = 'src/CodeBrix.GraphicsCore.Android/WebGpu'

# The calls that make, drop, use or submit something a GPU device can share between WebGPU and Skia, and the one that
# says whether the engine is made for it. They go through an object of the class SharedGpuCalls, whose methods are
# virtual, so that the code that shares devices sees them.
SHARED = '''
    CodebrixGetBuildInfo DeviceAddRef DeviceRelease DeviceDestroy DevicePoll CodebrixDevicePoll
    DeviceCreateTexture TextureGetUsage TextureAddRef TextureRelease TextureDestroy
    DeviceGetQueue QueueAddRef QueueRelease QueueSubmit QueueSubmitForIndex QueueWriteTexture
    SurfaceConfigure SurfaceUnconfigure SurfaceGetCurrentTexture SurfacePresent SurfaceAddRef SurfaceRelease
'''.split()

# What the functions of the C API return when they fail, for the enums that say so. Handles are null, numbers zero.
ON_FAILURE = {
    'CodebrixProcStatus': 'CodebrixProcStatus.Unknown',
    'Status': 'Status.Error',
    'TextureUsage': 'TextureUsage.None',
    'WaitStatus': 'WaitStatus.Error',
}

OPERATION = re.compile(r'^    internal virtual (?P<returns>.+?) (?P<name>\w+)\((?P<parameters>.*)\) =>$', re.M)
VALUE_TYPE = re.compile(r'^public (?:readonly |unsafe |partial |record )*(?P<kind>enum|struct) (?P<name>\w+)', re.M)
ENTRY = re.compile(r'^    public (?P<type>delegate\* unmanaged\[Cdecl\]<.+>) (?P<name>\w+);$', re.M)
FAILED = re.compile(r'^ *private static void (\w+)Failed\(', re.M)
HEAD = '// Written by tools/native-layer/android_webgpu.py from NativeFunctions.g.cs; do not edit.\n'


class Types:
    """The binding's own value types, by kind; everything else is passed on as it is."""

    def __init__(self, root):
        self.kinds = {}
        for name in ('Enums', 'Bitflags', 'Handles', 'Structs', 'Callbacks', 'ModuleInterop'):
            text = (root / BINDING / (name + '.g.cs')).read_text(encoding='utf-8')
            self.kinds.update((match['name'], match['kind']) for match in VALUE_TYPE.finditer(text))

    def engine(self, text):
        """A type of the main library's binding as the engine's type."""
        return re.sub(r'\w+', lambda word: 'Engine.' + word[0] if word[0] in self.kinds else word[0], text)

    def cast(self, value, source, target, kind):
        if source == target:
            return value
        return f'({target}){value}' if '*' in source or kind == 'enum' else f'Unsafe.BitCast<{source}, {target}>({value})'

    def to_engine(self, value, type_name):
        return self.cast(value, type_name, self.engine(type_name), self.kinds.get(type_name))

    def from_engine(self, value, type_name):
        return self.cast(value, self.engine(type_name), type_name, self.kinds.get(type_name))


class Operation:
    def __init__(self, match, types):
        self.name = match['name']
        self.returns = match['returns']
        self.signature = match['parameters']
        self.parameters = [parameter.rsplit(' ', 1) for parameter in re.split(r', (?![^<]*>)', self.signature) if parameter]
        self.types = types

    def override(self):
        target = 'shared' if self.name in SHARED else 'Engine.WebGpu'
        call = f'{target}.{self.name}(' + ', '.join(self.types.to_engine(name, type_name) for type_name, name in self.parameters) + ')'
        return f'    internal override {self.returns} {self.name}({self.signature}) =>\n        {self.types.from_engine(call, self.returns)};\n'

    def shared(self):
        signature = ', '.join(self.types.engine(type_name) + ' ' + name for type_name, name in self.parameters)
        call = ', '.join(name for _, name in self.parameters)
        return (f'    /// <inheritdoc cref="Engine.WebGpu.{self.name}" />\n    public virtual {self.types.engine(self.returns)} {self.name}({signature}) =>\n'
                f'        Engine.WebGpu.{self.name}({call});\n')

    def entry_point(self, failed):
        """The entry point in C#. failed: the operations with a method of their own for a failure."""
        arguments = ', '.join(name for _, name in self.parameters)
        returns = self.returns != 'void'
        if self.types.kinds.get(self.returns) == 'enum' and self.returns not in ON_FAILURE:
            raise SystemExit(f'say in ON_FAILURE what {self.name} returns when it fails')
        value = ON_FAILURE.get(self.returns, 'null' if '*' in self.returns else 'default')
        return ('    [UnmanagedCallersOnly(CallConvs = new[] { typeof(CallConvCdecl) })]\n'
                f'    private static {self.returns} {self.name}({self.signature})\n    {{\n        try\n        {{\n'
                f'            {"return " if returns else ""}Gpu.{self.name}({arguments});\n'
                '        }\n        catch (Exception exception)\n        {\n'
                f'            Report("wgpu{self.name}", exception);\n'
                + (f'            {self.name}Failed({arguments});\n' if self.name in failed else '')
                + (f'            return {value};\n' if returns else '')
                + '        }\n    }\n')


def by_hand(root):
    """The operations the hand-written files override."""
    names = set()
    for path in sorted((root / ANDROID).glob('*.cs')):
        names.update(re.findall(r'^ *internal override [^(\n]*?(\w+)\(', path.read_text(encoding='utf-8'), re.M))
    return names


def failures_by_hand(root):
    """The operations with a method <operation>Failed in the hand-written part of NativeModuleCalls."""
    path = root / ANDROID / 'NativeModuleCalls.cs'
    return set(FAILED.findall(path.read_text(encoding='utf-8'))) if path.exists() else set()


def table(root, names):
    """The entries of the main library's function table, in its order: name and type of each."""
    entries = [(match['name'], match['type']) for match in ENTRY.finditer((root / BINDING / 'ModuleInterop.g.cs').read_text(encoding='utf-8'))]
    for name in sorted(names ^ {name for name, _ in entries}):
        raise SystemExit(name + ' is only in one of the two: the operations and the function table of the main library')
    return entries


def outputs(root):
    types = Types(root)
    source = (root / BINDING / 'NativeFunctions.g.cs').read_text(encoding='utf-8')
    operations = [Operation(match, types) for match in OPERATION.finditer(source)]
    names = {operation.name for operation in operations}
    if len(operations) != source.count('internal virtual '):
        raise SystemExit('NativeFunctions.g.cs has an operation in a form this script does not know')
    hand = by_hand(root)
    for problem in sorted((hand | set(SHARED)) - names):
        raise SystemExit(problem + ' is not an operation of the main library')
    folder = root / ANDROID / 'Generated'
    yield folder / 'AndroidFunctions.g.cs', (
        'using System.Runtime.CompilerServices;\nusing CodeBrix.GraphicsCore.WebGpu.Native;\nusing Engine = CodeBrix.WebGpu.Native;\n\n'
        'namespace CodeBrix.GraphicsCore.Android;\n\n' + HEAD
        + 'internal sealed unsafe partial class AndroidWebGpu\n{\n'
        + '\n'.join(operation.override() for operation in operations if operation.name not in hand) + '}\n')
    yield folder / 'SharedGpuCalls.g.cs', (
        'using Engine = CodeBrix.WebGpu.Native;\n\nnamespace CodeBrix.GraphicsCore.Android;\n\n' + HEAD
        + '/// <summary>\n'
        '/// The WebGPU calls that concern what a GPU device can share between WebGPU and Skia. Every one\n'
        '/// that comes through CodeBrix.GraphicsCore goes through an object of this class, which passes it on as it is. Code\n'
        '/// that shares devices derives from it and gives its own object to <see cref="AndroidWebGpu" />.\n'
        '/// </summary>\n'
        'internal unsafe class SharedGpuCalls\n{\n'
        + '\n'.join(operation.shared() for operation in operations if operation.name in SHARED) + '}\n')
    guarded = [operation for operation in operations if operation.name in SHARED or operation.name in hand]
    failed = failures_by_hand(root)
    for problem in sorted(failed - {operation.name for operation in guarded}):
        raise SystemExit(f'{problem}Failed is for an operation without an entry point in C#')
    calls = {operation.name for operation in guarded}
    yield folder / 'NativeModuleCalls.g.cs', (
        'using System;\nusing System.Runtime.CompilerServices;\nusing System.Runtime.InteropServices;\nusing CodeBrix.GraphicsCore.WebGpu.Native;\n'
        'using Buffer = CodeBrix.GraphicsCore.WebGpu.Native.Buffer;\nusing Engine = CodeBrix.WebGpu.Native;\nusing Gpu = CodeBrix.GraphicsCore.WebGpu.Native.WebGpu;\n\n'
        'namespace CodeBrix.GraphicsCore.Android;\n\n' + HEAD
        + 'internal static unsafe partial class NativeModuleCalls\n{\n'
        '    // The engine\'s own function where AndroidWebGpu only casts, an entry point below where it does more.\n'
        '    private static void Fill(CodebrixProcTable* table, Engine.CodebrixProcTable* engine)\n    {\n'
        + ''.join(f'        table->{name} = ' + (f'&{name}' if name in calls else f'({type_name})engine->{name}') + ';\n' for name, type_name in table(root, names))
        + '    }\n\n'
        + '\n'.join(operation.entry_point(failed) for operation in guarded) + '}\n')


def main(arguments):
    if not arguments or arguments[0] not in ('split', 'check') or len(arguments) > 2:
        raise SystemExit('usage: android_webgpu.py split|check [<repository root>]')
    root = Path(arguments[1]) if len(arguments) == 2 else Path(__file__).resolve().parents[2]
    changed = [(path, text) for path, text in outputs(root) if not path.exists() or path.read_bytes() != text.encode('utf-8')]
    for path, text in changed:
        print(('would change ' if arguments[0] == 'check' else 'wrote ') + str(path.relative_to(root)))
        if arguments[0] == 'split':
            path.parent.mkdir(parents=True, exist_ok=True)
            path.write_bytes(text.encode('utf-8'))
    return 1 if changed and arguments[0] == 'check' else 0


if __name__ == '__main__':
    sys.exit(main(sys.argv[1:]))
