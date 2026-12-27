#!/usr/bin/env python3
"""Drafts alias files: for every project that compiles, for CodeBrix.GraphicsCore, source files
it shares with a SkiaSharp project, one file of "global using SKPaint = CodeBrix.GraphicsCore.Skia.GfxPaint;" lines with
only the names those files use.

  make_aliases.py <repository> --out <folder> [--symbols GRAPHICSCORE,DEMO_GRAPHICSCORE]

Run it on the tree BEFORE or AFTER gfx_rename.py: shared files keep their SK names either way.
Lines under "#if" are evaluated with the project's own GRAPHICSCORE symbols, so names only the SkiaSharp build uses are
left out. Names in cref="" count: without an alias they are CS1574 warnings.
Printed for each project, because an alias cannot solve them:
  - renamed members that shared files call (ToSKColor ...): need the #if that is already in the file, or a wrapper;
  - names written SkiaSharp.X where SkiaSharp is an alias of CodeBrix.GraphicsCore.Skia;
  - aliases that would hide a type of the repository with the same name. A global alias wins over a type imported by a
    plain "using" directive, so such a name must not be in the alias file.
"""
import argparse
import collections
import os
import re
import sys

HERE = os.path.dirname(os.path.abspath(__file__))
sys.path.insert(0, HERE)
from gfx_rename import (DECLARATION, IDENTIFIER, METHOD, NAMESPACE, USING, Projects, Renamer, is_graphicscore, is_skiasharp,  # noqa: E402
                        list_files, load, read_map, read_scoped)


def preprocess(text, symbols):
    """Blanks the lines of #if branches that are not compiled with these symbols, and the directives."""
    out, stack = [], []
    for line in text.split('\n'):
        match = re.match(r'\s*#\s*(if|elif|else|endif)\b(.*)', line)
        if match:
            word, condition = match.groups()
            condition = condition.split('//')[0]
            value = False
            if word in ('if', 'elif'):
                python = re.sub(r'\b(\w+)\b', lambda m: str(m.group(1) in symbols or m.group(1) == 'true'), condition)
                value = bool(eval(python.replace('&&', ' and ').replace('||', ' or ').replace('!', ' not ')))
            if word == 'if':
                stack.append([value, value])
            elif word == 'elif':
                stack[-1] = [value and not stack[-1][1], value or stack[-1][1]]
            elif word == 'else':
                stack[-1] = [not stack[-1][1], True]
            else:
                stack.pop()
            out.append('')
        else:
            out.append(line if all(s[0] for s in stack) else '')
    return '\n'.join(out)


def code_and_crefs(text):
    """Blanks comments and strings, but keeps the names in cref attributes of XML doc comments."""
    def blank(match):
        found = match.group()
        if found.startswith('///'):
            keep = [False] * len(found)
            for cref in re.finditer(r'cref="([^"]*)"', found):
                if not re.match(r'[A-Z]:', cref.group(1)):
                    keep[cref.start(1):cref.end(1)] = [True] * (cref.end(1) - cref.start(1))
            return ''.join(c if k else ' ' for c, k in zip(found, keep))
        return re.sub(r'[^\n]', ' ', found)
    return re.sub(r'//[^\n]*|/\*.*?\*/|"(?:[^"\\\n]|\\.)*"', blank, text, flags=re.DOTALL)


def main():
    parser = argparse.ArgumentParser(description=__doc__, formatter_class=argparse.RawDescriptionHelpFormatter)
    parser.add_argument('repository')
    parser.add_argument('--out', required=True)
    parser.add_argument('--symbols', default='GRAPHICSCORE,DEMO_GRAPHICSCORE')
    args = parser.parse_args()

    names = read_map(['types-public', 'n1'])
    members = read_map(['members'])
    scoped = {old for kind, _, old, _ in read_scoped(['scoped']) if kind == 'member'}
    spaces = collections.defaultdict(set)       # public type -> the namespaces that have one
    with open(os.path.join(HERE, 'compare-api', 'api-1.0.361.30.txt'), encoding='utf-8') as f:
        for line in f:
            _, kind, owner, _ = line.split('\t', 3)
            if kind == 'T' and '+' not in owner:
                space, name = owner.rsplit('.', 1)
                spaces[name].add(space)

    root = args.repository
    files = list_files(root)
    projects = Projects(root, files)
    texts = {p: load(root, p) or '' for p in files if p.endswith('.cs')}
    compiled_by = {p: projects.compiled_by(p) for p in texts}
    os.makedirs(args.out, exist_ok=True)

    for project in projects.projects:
        path, folder, graphicscore = project[:3]
        text = load(root, path)
        defined = set(re.findall(r'\w+', ' '.join(re.findall(r'<DefineConstants>([^<]*)<', text)))) & set(args.symbols.split(','))
        if not graphicscore or not defined or not project[4]:
            continue
        shared = [p for p in texts if project in compiled_by[p] and any(not other[2] for other in compiled_by[p])
                  or project in compiled_by[p] and not p.startswith(folder + '/')]

        own = {}
        for p in (q for q in texts if project in compiled_by[q]):
            for _, name in DECLARATION.findall(code_and_crefs(preprocess(texts[p], defined))):
                if name in names:
                    own[name] = (NAMESPACE.findall(texts[p]) or [''])[0]

        used, calls, both, hidden = collections.defaultdict(set), collections.defaultdict(set), collections.Counter(), collections.defaultdict(set)
        for p in shared:
            code = code_and_crefs(preprocess(texts[p], defined))
            using = USING.findall(code)
            imported = {n for a, n in using if not a}
            aliases = {a: n for a, n in using if a}
            here = NAMESPACE.findall(code)
            for match in IDENTIFIER.finditer(code):
                word = match.group()
                if word not in names and word not in members and word not in scoped:
                    continue
                qualifier = Renamer.qualifier(code, match.start())
                first = qualifier.split('.')[0]
                if word in names:
                    if is_graphicscore(aliases.get(first, '')) and is_skiasharp(qualifier):
                        both[(p, word)] += 1
                        continue
                    if word in own and (own[word] in imported or any(s == own[word] or s.startswith(own[word] + '.') for s in here)):
                        hidden[word].add(p)     # the repository's own type
                        continue
                    if qualifier:
                        continue                # a member with the name of a type, or a qualified name
                    if word in aliases:
                        continue                # the file has an alias of its own
                    used[word].add(p)
                else:
                    calls[word].add(p)

        name = os.path.basename(path)[:-7]
        print(f'\n== {name}: {len(shared)} shared files, {len(used)} type names')
        lines = []
        for old in sorted(used):
            candidates = spaces[old]
            space = 'CodeBrix.GraphicsCore.Skia' if 'CodeBrix.GraphicsCore.Skia' in candidates else sorted(candidates)[0]
            if old in hidden:
                print(f'  HIDES the repository\'s own {old} (in {len(hidden[old])} files); not written')
                continue
            lines.append(f'global using {old} = {space}.{names[old]};')
        print('  names: ' + ', '.join(sorted(used)))
        declared = collections.defaultdict(set)
        for p, t in texts.items():
            for member in calls:
                if member in t and member in METHOD.findall(t):
                    declared[member].add(p)
        for member in sorted(calls):
            note = f'declared by the repository itself in {", ".join(sorted(declared[member]))}' if declared[member] else 'a GraphicsCore member'
            print(f'  member {member} ({note}): used in {", ".join(sorted(calls[member]))}')
        if both:
            by_file = collections.defaultdict(list)
            for (p, word), count in sorted(both.items()):
                by_file[p].append(f'{word} {count}')
            for p, found in by_file.items():
                print(f'  SkiaSharp.X with SkiaSharp = CodeBrix.GraphicsCore.Skia in {p}: {", ".join(found)}')
        if hidden:
            print(f"  the repository's own types with these names, used by shared files: {', '.join(sorted(hidden))}")
        if lines:
            with open(os.path.join(args.out, name + '.GraphicsCoreTypeAliases.cs'), 'w', encoding='utf-8', newline='\n') as f:
                f.write('// The source files this project shares with the SkiaSharp project are written with SkiaSharp\'s type names.\n'
                        '// These aliases map the names they use onto the CodeBrix.GraphicsCore types, which are named Gfx... instead.\n'
                        '// This file is a deliberate exception to the "no global usings" convention. Keep it to the names the shared\n'
                        '// files use; files that belong to this project alone use the Gfx... names directly.\n\n'
                        + '\n'.join(lines) + '\n')


if __name__ == '__main__':
    main()
