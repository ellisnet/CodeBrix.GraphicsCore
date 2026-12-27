#!/usr/bin/env python3
"""Self-test of the rename tool:  python3 tool/selftest/run.py

Runs gfx_rename.py on copies of the trees in input/ and compares the result, byte by byte and with the file names, with
expected/. Also checks that a dry run changes nothing, that a second run changes nothing, that the report lists what it
must list, and that the API comparison notices a missing, an extra and a changed member.
"""
import json
import os
import shutil
import subprocess
import sys
import tempfile

HERE = os.path.dirname(os.path.abspath(__file__))
TOOL = os.path.join(HERE, '..', 'gfx_rename.py')
COMPARE = os.path.join(HERE, '..', 'compare-api', 'compare_api.py')
failures = 0


def check(name, ok, detail=''):
    global failures
    print(('ok    ' if ok else 'FAIL  ') + name + ('' if ok else '\n' + detail))
    failures += not ok


def tree(folder):
    result = {}
    for path, _, files in os.walk(folder):
        for name in files:
            full = os.path.join(path, name)
            with open(full, 'rb') as f:
                result[os.path.relpath(full, folder)] = f.read()
    return result


def differences(actual, expected):
    lines = [f'  not expected: {p}' for p in sorted(set(actual) - set(expected))]
    lines += [f'  missing: {p}' for p in sorted(set(expected) - set(actual))]
    for path in sorted(set(actual) & set(expected)):
        if actual[path] != expected[path]:
            for a, e in zip(actual[path].split(b'\n'), expected[path].split(b'\n')):
                if a != e:
                    lines.append(f'  {path}\n    expected {e!r}\n    actual   {a!r}')
    return '\n'.join(lines)


def rename(folder, profile, report, *more):
    done = subprocess.run([sys.executable, TOOL, '--profile', profile, '--report', report, *more, folder],
                          capture_output=True, text=True)
    if done.returncode:
        print(done.stdout, done.stderr)
        sys.exit(1)
    with open(os.path.splitext(report)[0] + '.json', encoding='utf-8') as f:
        return json.load(f)


# Files that git would ignore or rewrite if they were kept in input/ and expected/: name before, name after, content
# before, content after.
SPECIAL = [
    ('src/Lib/bin/notes.txt', 'src/Lib/bin/notes.txt', b'SKPaint\n', b'SKPaint\n'),
    ('graphicscore-native-tools/notes.txt', 'graphicscore-native-tools/notes.txt', b'SKPaint\n', b'SKPaint\n'),
    ('src/Lib/binary.txt', 'src/Lib/binary.txt', b'SKPaint\0', b'SKPaint\0'),
    ('src/Lib/SKData.Crlf.cs', 'src/Lib/GfxData.Crlf.cs', b'class SKData\r\n{\r\n}\r\n', b'class GfxData\r\n{\r\n}\r\n'),
]


def test_profile(work, profile, *more):
    expected = tree(os.path.join(HERE, 'expected', profile))
    folder, report = os.path.join(work, profile), os.path.join(work, profile + '.txt')
    shutil.copytree(os.path.join(HERE, 'input', profile), folder)
    if profile == 'graphicscore':
        for before, after, content, result in SPECIAL:
            os.makedirs(os.path.dirname(os.path.join(folder, before)), exist_ok=True)
            with open(os.path.join(folder, before), 'wb') as f:
                f.write(content)
            expected[after.replace('/', os.sep)] = result
    source = tree(folder)
    dry = rename(folder, profile, report, '--dry-run', *more)
    check(f'{profile}: a dry run changes nothing', tree(folder) == source)
    real = rename(folder, profile, report, *more)
    actual = tree(folder)
    check(f'{profile}: the result is the expected tree', actual == expected, differences(actual, expected))
    check(f'{profile}: the dry run announced the same names', dry['names'] == real['names'])
    again = rename(folder, profile, report, *more)
    check(f'{profile}: a second run changes nothing',
          tree(folder) == actual and not again['files-changed'] and not again['files-renamed'])
    return real


def test_inside(work):
    root = os.path.join(work, 'repository')
    inside = os.path.join(root, 'tools', 'gfx-rename')
    shutil.copytree(os.path.join(HERE, '..'), inside, ignore=shutil.ignore_patterns('bin', 'obj', '__pycache__'))
    with open(os.path.join(root, 'README.md'), 'w', encoding='utf-8') as f:
        f.write('SKPaint\n')
    before = tree(inside)
    subprocess.run([sys.executable, '-B', os.path.join(inside, 'gfx_rename.py'), '--profile', 'graphicscore', root],
                   check=True, capture_output=True)
    with open(os.path.join(root, 'README.md'), encoding='utf-8') as f:
        check('the tool does not rename itself when it is kept in the repository',
              tree(inside) == before and f.read() == 'GfxPaint\n')


def test_compare(work):
    old = os.path.join(HERE, '..', 'compare-api', 'api-1.0.361.30.txt')
    with open(old, encoding='utf-8') as f:
        lines = f.read().splitlines()

    def compare(name, changed):
        path = os.path.join(work, name + '.txt')
        with open(path, 'w', encoding='utf-8') as f:
            f.write('\n'.join(changed) + '\n')
        done = subprocess.run([sys.executable, COMPARE, '--no-rename', old, path], capture_output=True, text=True)
        return done.returncode, done.stdout

    code, _ = compare('same', lines)
    check('compare: equal dumps are equal', code == 0)
    index = next(i for i, l in enumerate(lines) if 'SKPaint\tmethod public CodeBrix.GraphicsCore.Skia.SKPaint Clone()' in l)
    code, text = compare('missing', lines[:index] + lines[index + 1:])
    check('compare: a missing member is reported', code == 1 and 'not in the new one): 1' in text, text)
    code, text = compare('extra', lines + [lines[index].replace('Clone', 'Clone2')])
    check('compare: an extra member is reported', code == 1 and 'not in the old one): 1' in text, text)
    code, text = compare('changed', lines[:index] + [lines[index].replace('Clone()', 'Clone(System.Int32 a)')] + lines[index + 1:])
    check('compare: a changed signature is reported', code == 1 and 'declaration: 1' in text, text)
    done = subprocess.run([sys.executable, COMPARE, old, old], capture_output=True, text=True)
    check('compare: an API that was not renamed is reported', done.returncode == 1)


def main():
    with tempfile.TemporaryDirectory(prefix='gfx-rename-selftest-') as work:
        report = test_profile(work, 'graphicscore')
        check('graphicscore: an unlisted SK name is reported', 'SKNotAType' in report['unlisted-names'])
        check('graphicscore: a scoped member outside its scope is reported for a hand edit',
              any(h.startswith('src/Lib/NoMention.cs:1: WgpuDevice') for h in report['hand-edits']), str(report['hand-edits']))
        check('graphicscore: the text "SK*" is reported for a hand edit',
              any(h.startswith('AGENT-README.txt:4: ') for h in report['hand-edits']), str(report['hand-edits']))
        report = test_profile(work, 'consumer', '--with', 'platform', '--with', 'views')
        check('consumer: every file that may use SkiaSharp is skipped and listed',
              sorted(report['files-skipped']) == ['README.md', 'app/J.cs', 'src/Neither/N.cs', 'src/Skia/GlobalSkiaSharp.cs',
                                                  'src/Skia/NoUsing.cs', 'src/Skia/OnlySkiaSharp.cs', 'src/Skia/OwnMethod.cs',
                                                  'src/Skia/Shared.cs',
                                                  'src/Skia/Skia.props', 'wpf/K.cs'],
              str(sorted(report['files-skipped'])))
        check('consumer: its own types and methods with an old name are listed', report['own-types'] ==
              ['SkiaExtensions (public, src/Core/OwnType.cs)', 'SKCanvas (internal, src/Core/Shim.cs)',
               'ToSKColor() (src/Skia/OwnMethod.cs)'], str(report['own-types']))
        test_profile(work, 'platform')
        test_inside(work)
        test_compare(work)
    print('SELF-TEST ' + (f'FAILED: {failures}' if failures else 'PASSED'))
    sys.exit(1 if failures else 0)


if __name__ == '__main__':
    main()
