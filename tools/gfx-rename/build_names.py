#!/usr/bin/env python3
"""Writes the name lists in names/ from name dumps of the compiled assemblies.

The lists are the input of gfx_rename.py. They are plain text and are meant to be read and corrected by hand;
run this program again only to rebuild them from scratch. Every rule that turns an old name into a new one is in
new_name() below, and every exception is spelled out in the tables under it.

Inputs (made with compare-api/ApiDump --names):
  --published   the published packages, public and protected names only
  --source      every assembly under src/, built from the source, internal names included (--all)
  --tests       the test assemblies (--all)
"""
import argparse
import os
import re

TYPE_KINDS = {'class', 'struct', 'enum', 'interface', 'delegate'}

# No "Dawn" in public names: WebGPU is the standard, Dawn one engine for it. (Members that need a scope are in names/scoped.txt.)
N1 = {
    'SKGraphiteDawnBackendContext': 'GfxWebGpuBackendContext',
    'SKGraphiteDawnBackendContextInit': 'GfxWebGpuBackendContextInit',
    'DawnFeatures': 'WebGpuExtendedFeatures',
    'DawnHostMappedPointerLimits': 'HostMappedPointerLimits',
    'DawnShaderModuleSPIRVOptionsDescriptor': 'ShaderModuleSPIRVOptionsDescriptor',
}

# Internal types named after the native API, and names in which "Skia" means the engine or the SkiaSharp library.
KEEP_TYPES = {'SkiaApi', 'HarfBuzzApi', 'SkottieApi', 'SceneGraphApi', 'ResourcesApi', 'IsolatedSkiaSharpLoadContext',
              'DawnExtensionsTests'}

# Test members that are named after a renamed type. Their other "Skia"/"Dawn" words mean the engine and stay.
TEST_MEMBERS = {
    'CreateTestSKStream': 'CreateTestGfxStream',
    'DawnHostMappedPointerLimits_has_Dawns_layout': 'HostMappedPointerLimits_has_Dawns_layout',
    'DawnShaderModuleSPIRVOptionsDescriptor_has_Dawns_layout': 'ShaderModuleSPIRVOptionsDescriptor_has_Dawns_layout',
}


def new_name(old):
    """The naming rules, for one identifier."""
    if old in N1:
        return N1[old]
    if old == 'SkiaSharpVersion':
        return 'GfxSkiaVersion'
    if old.startswith('Skia'):
        return 'Gfx' + old
    return re.sub(r'SK(?=[A-Z])', 'Gfx', re.sub(r'SKGraphite(?=[A-Z])', 'GfxGpu', old))


# Whole words that only look like "SK" + a name.
NOT_SK = {'SKIA', 'SKSL', 'SKINNED'}


def has_sk(name):
    return name not in NOT_SK and re.search(r'(?:^|(?<=I)|(?<=[a-z]))SK(?=[A-Z])', name) is not None


def read(path):
    rows = []
    with open(path, encoding='utf-8') as f:
        for line in f:
            assembly, kind, visibility, owner, name = line.rstrip('\n').split('\t')
            rows.append((assembly, kind, visibility == 'visible', owner, name.split('`')[0]))
    return rows


def write(folder, name, header, mapping):
    with open(os.path.join(folder, name), 'w', encoding='utf-8', newline='\n') as f:
        for line in header.strip().split('\n'):
            f.write('# ' + line + '\n' if line else '#\n')
        f.write('\n')
        for old in sorted(mapping):
            f.write(f'{old} -> {mapping[old]}\n')
    print(f'{len(mapping):5} {name}')


def main():
    parser = argparse.ArgumentParser(description=__doc__, formatter_class=argparse.RawDescriptionHelpFormatter)
    parser.add_argument('--published', required=True)
    parser.add_argument('--source', required=True)
    parser.add_argument('--tests', required=True)
    parser.add_argument('--out', default=os.path.join(os.path.dirname(os.path.abspath(__file__)), 'names'))
    args = parser.parse_args()

    published, source, tests = read(args.published), read(args.source), read(args.tests)

    def types(rows, visible):
        return {n for _, kind, v, _, n in rows if kind in TYPE_KINDS and v == visible
                and (has_sk(n) or n.startswith('Skia') or n in N1) and n not in KEEP_TYPES}

    def members(rows):
        return {n for _, kind, _, _, n in rows if kind not in TYPE_KINDS and kind != 'parameter' and '.' not in n
                and has_sk(n)}

    public = types(published, True)
    if public != types(source, True):
        print('NOTE: public types differ between the published packages and the source:',
              sorted(public ^ types(source, True)))
    internal = types(source, False) - public
    n1 = {o: n for o, n in N1.items()}
    write(args.out, 'types-public.txt', """
Public types of CodeBrix.GraphicsCore, old name -> new name.
Produced by build_names.py from the compiled packages 1.0.361.30 (CodeBrix.GraphicsCore, .Graphics3D, .Svg and the
seven platform packages; the platform packages and .Graphics3D have no type to rename). The five types without "Dawn"
in the new name are in n1.txt, not here.""", {o: new_name(o) for o in public - set(N1)})
    write(args.out, 'types-internal.txt', """
Internal and private types of CodeBrix.GraphicsCore, old name -> new name.
Produced by build_names.py from the assemblies built from the source at 1ffa5ed1.""",
          {o: new_name(o) for o in internal})
    write(args.out, 'members.txt', """
Members (methods, properties, fields) of CodeBrix.GraphicsCore with "SK" as a part of the name, public and internal.
Rule: SK inside a member name -> Gfx. Members named with the word "Skia" (SkiaLibraryName, SkiaLibraryFileName,
SKSvg.SkiaModel ...) mean the Skia engine, are not types, and keep their names: see keep.txt.
Produced by build_names.py from the published packages and from the assemblies built from the source at 1ffa5ed1.""",
          {o: new_name(o) for o in members(published) | members(source)})
    write(args.out, 'n1.txt', """
No "Dawn" in public names. Types only; the members of that rule (CreateDawn, SKGraphiteBackend.Dawn,
WgpuInstance, WgpuDevice, WgpuQueue) need a scope and are in scoped.txt.
Written by hand (the table is N1 in build_names.py).""", n1)

    test_types = {n for _, kind, _, _, n in tests if kind in TYPE_KINDS
                  and (has_sk(n) or n.startswith('Skia')) and n not in KEEP_TYPES}
    test_map = {o: new_name(o) for o in test_types}
    test_map.update({o: new_name(o) for o in members(tests) if o not in TEST_MEMBERS})
    test_map.update(TEST_MEMBERS)
    known = public | internal | set(N1)
    write(args.out, 'tests-graphicscore.txt', """
Types and members of the three CodeBrix.GraphicsCore test projects that are named after a renamed type.
Produced by build_names.py from the test assemblies built from the source at 1ffa5ed1.
Used for the CodeBrix.GraphicsCore repository only.""", {o: n for o, n in test_map.items() if o not in known})


if __name__ == '__main__':
    main()
