#!/usr/bin/env python3
"""Compares the public API of a new CodeBrix.GraphicsCore build with 1.0.361.30 after applying the rename.

  compare_api.py <old dump> <new dump> [--report FILE] [--no-rename]

Both dumps are written by ApiDump (see run-compare.sh). Each line is one type or member with its whole signature. The old
dump is renamed with the same name lists the rename tool uses, then the two are compared as sets. A line that is in only
one of them is reported: as a changed signature when a line with the same type, kind and name is on the other side, else
as missing or extra. Exit code 0 when there is no difference, 1 otherwise.

The renaming here is stricter than the tool's: a type is renamed only where the dump writes it as a type (with its
namespace, or as the name a line belongs to), a member only where it is a member, and the members of scoped.txt only in their type.
So a member that the tool renamed by accident is reported as a difference.

--no-rename compares the dumps as they are (for two builds with the same names).
"""
import argparse
import collections
import os
import re
import sys

sys.path.insert(0, os.path.join(os.path.dirname(os.path.abspath(__file__)), '..'))
from gfx_rename import read_map, read_scoped  # noqa: E402


def load(path):
    rows = set()
    with open(path, encoding='utf-8') as f:
        for line in f:
            parts = line.rstrip('\n').split('\t')
            if len(parts) != 4:
                sys.exit(f'{path}: not an ApiDump line: {line!r}')
            rows.add(tuple(parts))
    return rows


class OldToNew:
    def __init__(self):
        self.types = read_map(['types-public', 'types-internal', 'n1'])
        self.members = read_map(['members'])
        self.scoped = collections.defaultdict(dict)
        for kind, types, old, new in read_scoped(['scoped']):
            for owner in types:
                self.scoped[owner][old] = new
        self.used = set()

    def type_names(self, text):
        """Renames the names written with a namespace or an outer type in front: A.B.SKPaint, A.B.SKPaint+Inner."""
        def replace(match):
            if match.group(1) in self.types:
                self.used.add(match.group(1))
                return self.types[match.group(1)]
            return match.group(1)
        return re.sub(r'(?<=[.+])([^\W\d]\w*)', replace, text)

    def all_names(self, text):
        """Renames every known name: for text inside string constants and [Obsolete] messages."""
        both = {**self.types, **self.members}
        return re.sub(r'\w+', lambda m: both.get(m.group(), m.group()), text)

    def row(self, row):
        assembly, kind, owner, text = row
        strings = []

        def hide(match):
            strings.append(self.all_names(match.group()))
            return f'\x00{len(strings) - 1}\x00'
        text = re.sub(r'"(?:[^"\\]|\\.)*"|ObsoleteAttribute\(.*?\)(?=[;\]])', hide, text)
        text = self.type_names(text)
        if kind == 'M':
            name = member_name(text)
            short = re.split(r'[.+]', owner)[-1]
            new = self.scoped.get(short, {}).get(name) or self.members.get(name)
            if new and new != name:
                self.used.add(name)
                text = re.sub(r'(?<![\w.+])' + name + r'(?=[\[<(\s]|$)', new, text, count=1)
        text = re.sub('\x00(\\d+)\x00', lambda m: strings[int(m.group(1))], text)
        return assembly, kind, self.type_names(owner), text


def member_name(text):
    """The name of the member a dump line describes."""
    kind = text.split(' ', 1)[0]
    if kind == 'method':
        match = re.search(r' ([^\s(<]+)(?:<[^(]*>)?\(', text[6:])
    elif kind == 'property':
        match = re.search(r' (\w+)(?:\[[^{]*\])? \{ get=', text)
    elif kind == 'field':
        match = re.search(r' (\w+)(?: = .*| @\d+| \[System.*)?$', text)
    else:
        match = re.search(r' (\w+)(?: \[System.*)?$', text)
    return match.group(1) if match else text


def key(row):
    return row[0], row[1], row[2], (row[3].split(' ', 1)[0] + ' ' + member_name(row[3])) if row[1] == 'M' else ''


def main():
    parser = argparse.ArgumentParser(description=__doc__, formatter_class=argparse.RawDescriptionHelpFormatter)
    parser.add_argument('old')
    parser.add_argument('new')
    parser.add_argument('--report')
    parser.add_argument('--no-rename', action='store_true')
    args = parser.parse_args()

    old, new = load(args.old), load(args.new)
    renames = OldToNew()
    if not args.no_rename:
        renamed = {renames.row(r) for r in old}
        if len(renamed) != len(old):
            sys.exit('two old members became the same new member')
        old = renamed

    missing, extra = old - new, new - old
    by_key = collections.defaultdict(lambda: ([], []))
    for row in missing:
        by_key[key(row)][0].append(row[3])
    for row in extra:
        by_key[key(row)][1].append(row[3])

    lines = [f'old: {args.old}: {len(old)} types and members', f'new: {args.new}: {len(new)} types and members',
             f'names renamed in the old list: {len(renames.used)}']
    sections = {'Missing (in the old API, not in the new one)': [], 'Extra (in the new API, not in the old one)': [],
                'Changed signature or declaration': []}
    names = list(sections)
    for k in sorted(by_key):
        gone, added = by_key[k]
        where = f'{k[0]}: {k[2]}'
        if gone and added:
            sections[names[2]].append(where + ''.join(f'\n    - {t}' for t in sorted(gone)) + ''.join(f'\n    + {t}' for t in sorted(added)))
        else:
            sections[names[0] if gone else names[1]].extend(f'{where}: {t}' for t in sorted(gone or added))
    for title in names:
        lines.append(f'\n== {title}: {len(sections[title])}')
        lines.extend(sections[title])
    lines.append('\nRESULT: ' + ('the APIs differ' if by_key else 'no difference'))
    text = '\n'.join(lines) + '\n'
    if args.report:
        with open(args.report, 'w', encoding='utf-8', newline='\n') as f:
            f.write(text)
    print(text if len(lines) < 400 else '\n'.join(lines[:400]) + '\n... see --report')
    sys.exit(1 if by_key else 0)


if __name__ == '__main__':
    main()
