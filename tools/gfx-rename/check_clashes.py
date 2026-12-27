#!/usr/bin/env python3
"""Checks that no new name clashes with a name that is already in use:

  check_clashes.py --graphicscore <names dump of the assemblies built from the unrenamed source, --all --names>
                   --bcl <names dump of the .NET reference assemblies, --names>
                   [--source <folder of another repository>]...

1. No new type name is the name of another type or namespace of CodeBrix.GraphicsCore.
2. No new member name (scoped ones too) is a member its type has already.
3. No new type name is the name of a public .NET type (all namespaces, which covers the imported ones).
4. No type of the other repositories has a new name (searched in their C# source).
Dumps are written by compare-api/ApiDump. Exit code 1 when there is a clash.
"""
import argparse
import collections
import os
import re
import sys

sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
from gfx_rename import DECLARATION, list_files, load, read_map, read_scoped, strip_comments  # noqa: E402

KINDS = {'class', 'struct', 'enum', 'interface', 'delegate'}


def rows(path):
    with open(path, encoding='utf-8') as f:
        for line in f:
            assembly, kind, visibility, owner, name = line.rstrip('\n').split('\t')
            yield assembly, kind, visibility, owner, name.split('`')[0]


def main():
    parser = argparse.ArgumentParser(description=__doc__, formatter_class=argparse.RawDescriptionHelpFormatter)
    parser.add_argument('--graphicscore', required=True)
    parser.add_argument('--bcl', required=True)
    parser.add_argument('--source', action='append', default=[])
    args = parser.parse_args()

    types = read_map(['types-public', 'types-internal', 'n1'])
    members = read_map(['members'])
    scoped = [(owner, old, new) for kind, owners, old, new in read_scoped(['scoped']) if kind != 'property' for owner in owners]
    platform = read_map(['platform', 'platform-element', 'platform-views'])
    new_types = {new: old for old, new in types.items()}
    clashes = []

    owners = collections.defaultdict(set)
    count = 0
    for _, kind, _, owner, name in rows(args.graphicscore):
        if kind in KINDS:
            count += 1
            if name in new_types and name not in types:
                clashes.append(f'GraphicsCore already has {owner} (from {new_types[name]})')
            for part in owner.split('.')[:-1]:
                if part in new_types:
                    clashes.append(f'GraphicsCore has a namespace part {part}')
        elif kind != 'parameter':
            owners[owner].add(name)
    for owner, names in owners.items():
        for old in names & set(members):
            if members[old] in names:
                clashes.append(f'{owner} has both {old} and {members[old]}')
        for short, old, new in scoped:
            if re.split(r'[.+]', owner)[-1] == short and old in names and new in names:
                clashes.append(f'{owner} has both {old} and {new}')
    print(f'GraphicsCore: {count} types, {len(owners)} types with members checked')

    count = 0
    for _, kind, _, owner, name in rows(args.bcl):
        if kind in KINDS:
            count += 1
            if name in new_types or name in platform.values():
                clashes.append(f'.NET has {owner}')
    print(f'.NET: {count} public types checked')

    for folder in args.source:
        count = 0
        for path in list_files(folder):
            if path.endswith('.cs'):
                text = load(folder, path)
                for _, name in DECLARATION.findall(strip_comments(text or '')):
                    count += 1
                    if name in new_types or name in platform.values():
                        clashes.append(f'{folder}: {path} declares {name}')
        print(f'{os.path.basename(os.path.normpath(folder))}: {count} type declarations checked')

    print('\n'.join(clashes) if clashes else 'no clash')
    sys.exit(1 if clashes else 0)


if __name__ == '__main__':
    main()
