#!/usr/bin/env python3
# Splits the native declarations of the main library into the three parts of the platform layer.
#
# A native function starts as one declaration in src/CodeBrix.GraphicsCore, in one of the API classes listed in APIS:
#
#     [LibraryImport (SKIA, EntryPoint = "codebrix_sk_canvas_clear")]
#     [UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
#     internal static partial void sk_canvas_clear (sk_canvas_t ccanvas, UInt32 color);
#
# and ends as
#
#   1. a forwarder in the same place, so the code that calls it does not change:
#          internal static void sk_canvas_clear (...) => Backend.sk_canvas_clear (...);
#   2. a virtual method of the abstract class Native<Api>, in Native<file name> beside the file; it throws
#      PlatformNotSupportedException unless a platform library overrides it;
#   3. in src/CodeBrix.GraphicsCore.Desktop, in Desktop<file name> under the same folder: the declaration, unchanged,
#      in the nested class Desktop<Api>.Native, and the override that calls it. An override written by hand in another
#      file of the desktop project's class, for a function that needs more than the call, is left out here.
#
# Besides these it writes src/CodeBrix.GraphicsCore/NativeLayerContract.cs: one constant, a hash of every operation's
# name and signature and of the abstract members of NativeBackend. A platform library reports the value it was compiled
# with, so the main library notices one that was built against another version of the layer.
#
# Usage: python3 -I native_layer.py <command> [<repository root>]        (default: the repository this file is in)
#
#   split   writes the three parts of every API file, and the hash. An API file may hold declarations (new, just merged), forwarders
#           (split before; their declaration is read from the desktop project) or both. Parts 2 and 3 are always
#           written whole from the API file, so a function removed there disappears from them too. Running it again
#           changes nothing.
#   check   writes nothing; reports every file "split" would change, and exits with 1 when there is one.
#   join    the reverse: puts the declarations back into the API files and deletes parts 2 and 3 and the hash. The result is the
#           form upstream's generator writes, to merge a new upstream version into; it does not build until "split"
#           has run again.
import hashlib
import re
import sys
from pathlib import Path

MAIN = 'src/CodeBrix.GraphicsCore'
DESKTOP = 'src/CodeBrix.GraphicsCore.Desktop'
DESKTOP_NAMESPACE = 'CodeBrix.GraphicsCore.Desktop'
BACKEND = MAIN + '/NativeBackend.cs'
CONTRACT = MAIN + '/NativeLayerContract.cs'

# The API classes: each static class of the main library that holds native declarations.
APIS = ('SkiaApi', 'SkottieApi', 'SceneGraphApi', 'ResourcesApi', 'HarfBuzzApi', 'WebGpu')

# What a declaration may name as its library. Anything else (Kernel32.dll, ole32.dll) is a call into the operating
# system, which stays in the main library.
LIBRARIES = r'SKIA|HARFBUZZ|"CodeBrixSkia"'

SIGNATURE = r'(?P<access>internal|public) static (?:unsafe )?{partial}(?P<returns>[^\n(=]+?) (?P<name>\w+)(?P<space> ?)\((?P<parameters>[^\n]*?)\)'

DECLARATION = re.compile(
    r'^(?P<indent>[ \t]*)\[LibraryImport ?\((?:' + LIBRARIES + r'), EntryPoint = "\w+"\)\][ \t]*\n'
    r'(?P<attributes>(?:[ \t]*\[[^\n]*\][ \t]*\n)*)'
    r'[ \t]*' + SIGNATURE.format(partial='partial ') + r';[ \t]*$', re.M)

FORWARDER = re.compile(
    r'^(?P<indent>[ \t]*)' + SIGNATURE.format(partial='') + r' =>\n[ \t]*Backend\.(?P=name) ?\([^\n]*\);$', re.M)


class Function:
    """One native function: its declaration, exactly as in the API file, and the parts of its signature."""

    def __init__(self, declaration):
        self.text = declaration[0]
        self.indent = declaration['indent']
        self.access = declaration['access']
        self.returns = plain(declaration['returns'])
        self.name = declaration['name']
        self.space = declaration['space']
        self.parameters = [plain(p) for p in split_parameters(declaration['parameters'])]

    @property
    def signature(self):
        return self.name + self.space + '(' + ', '.join(self.parameters) + ')'

    @property
    def call(self):
        return self.name + self.space + '(' + ', '.join(p.rsplit(' ', 1)[1] for p in self.parameters) + ')'

    @property
    def contract(self):
        """What a caller compiled against this function depends on: everything but the parameters' names."""
        return contract_line(self.returns + ' ' + self.name, self.parameters)

    def method(self, modifiers, body, depth=1):
        margin = self.indent * depth
        return f'{margin}{modifiers} {self.returns} {self.signature} =>\n{margin}{self.indent}{body};'

    def forwarder(self):
        return self.method(self.access + ' static', 'Backend.' + self.call)

    def virtual(self):
        return self.method('internal virtual', f'throw NativeBackend.NotSupported{self.space}(nameof{self.space}({self.name}))')

    def override(self):
        return self.method('internal override', 'Native.' + self.call)


def split_parameters(text):
    parts, depth, current = [], 0, ''
    for character in text:
        depth += (character in '(<[') - (character in ')>]')
        if character == ',' and depth == 0:
            parts.append(current)
            current = ''
        else:
            current += character
    return parts + [current] if current.strip() else parts


def plain(text):
    """A type or parameter without its comments and marshalling attributes."""
    text = re.sub(r'/\*.*?\*/', '', text)
    text = re.sub(r'\[MarshalAs ?\((?:[^()]|\([^)]*\))*\)\]', '', text)
    if text.lstrip().startswith('[') or re.search(r'(?<!@)\b(?:ref|out|in|params)\b|=', text):
        raise SystemExit('a parameter form this script does not know: ' + text)
    return re.sub(r'\s+', ' ', text).strip()


def contract_line(name, parameters):
    return name + '(' + ', '.join(p.rsplit(' ', 1)[0] for p in parameters) + ')'


def contract_text(root, functions):
    """The file with the hash; `functions` holds the class and the contract line of every operation."""
    lines = [f'{api}: {line}' for api, line in functions]
    path = root / BACKEND
    # A method up to its semicolon, a property up to its accessors.
    members = re.findall(r'^    public abstract (?!unsafe class|class)([^;{]+?)\s*(;|\{[^}]*\})', path.read_text(encoding='utf-8'), re.M)
    if not members:
        raise SystemExit(f'no abstract members found in {path}')
    for member, accessors in members:
        method = re.fullmatch(r'([^(]+)\((.*)\)', re.sub(r'\s+', ' ', member))
        lines.append('NativeBackend: ' + (contract_line(method[1], [p.strip() for p in split_parameters(method[2])]) if method
                                          else re.sub(r'\s+', ' ', member + ' ' + accessors)))
    value = hashlib.sha256('\n'.join(sorted(lines)).encode('utf-8')).hexdigest()[:16].upper()
    return ('namespace CodeBrix.GraphicsCore;\n\n'
            f'// Written by tools/native-layer/native_layer.py from the API files and {path.name}; do not edit.\n'
            '/// <summary>What this assembly and its platform library must agree on.</summary>\n'
            'internal static class NativeLayerContract\n{\n'
            '    /// <summary>\n'
            '    /// A hash of the names and signatures of all native operations and of the abstract members of\n'
            '    /// <see cref="NativeBackend" />. The compiler copies it into the platform library, which reports it back.\n'
            '    /// </summary>\n'
            f'    internal const ulong Hash = 0x{value};\n}}\n')


def usings(source, code, extra):
    """The using block for a file holding `code`: the API file's namespaces, and the aliases that occur in `code`."""
    names, aliases = set(extra), []
    for line in re.findall(r'^using [^;\n(]+;', source, re.M):
        alias = re.match(r'using (\w+) =', line)
        if not alias:
            name = line[len('using '):-1]
            # Only the declarations need the interop attributes.
            if not name.startswith('System.Runtime.') or 'LibraryImport' in code:
                names.add(name)
        elif re.search(r'\b' + alias[1] + r'\b', code):
            aliases.append(line)
    ordered = sorted(names, key=lambda name: (name.split('.')[0] != 'System', name))
    block = ''.join(f'using {name};\n' for name in ordered) + ''.join(line + '\n' for line in aliases)
    return block + '\n' if block else ''


def file_text(source, namespace, class_line, source_name, body, extra=()):
    return (usings(source, body, extra) + f'namespace {namespace};\n\n'
            f'// Written by tools/native-layer/native_layer.py from {source_name}; do not edit.\n'
            f'{class_line}\n{{\n{body}\n}}\n')


def overrides_by_hand(root, name):
    """The operations that files not written by this script override in a class of the desktop project."""
    names = set()
    for path in sorted((root / DESKTOP).rglob(name + '*.cs')):
        source = path.read_text(encoding='utf-8')
        if not {'bin', 'obj'} & set(path.parts) and '// Written by tools/native-layer/native_layer.py' not in source:
            names.update(re.findall(r'^[ \t]*internal override [^(\n]*?(\w+) ?\(', source, re.M))
    return names


class ApiFile:
    """A file of the main library with native functions, and the two files that belong to it."""

    def __init__(self, root, path, source):
        self.path, self.source = path, source
        relative = path.relative_to(root / MAIN)
        self.virtual_path = path.with_name('Native' + path.name)
        self.desktop_path = root / DESKTOP / relative.with_name('Desktop' + path.name)
        self.api = next(m[1] for m in re.finditer(r'\bpartial class (\w+)', source) if m[1] in APIS)
        self.namespace = re.search(r'^namespace ([\w.]+)', source, re.M)[1]
        self.by_hand = overrides_by_hand(root, 'Desktop' + self.api)
        self.split_before = {}
        if self.desktop_path.exists():
            for m in DECLARATION.finditer(self.desktop_path.read_text(encoding='utf-8')):
                # One level of indentation deeper than in the API file.
                unit = m['indent'][:len(m['indent']) // 2]
                text = re.sub('^' + unit, '', m[0], flags=re.M)
                self.split_before[m['name']] = DECLARATION.match(text)

    def declaration_of(self, match):
        if match.re is DECLARATION:
            return match
        if match['name'] not in self.split_before:
            raise SystemExit(f'{self.path}: {match["name"]} is a forwarder, but {self.desktop_path} does not declare it')
        return self.split_before[match['name']]

    def matches(self):
        found = list(DECLARATION.finditer(self.source)) + list(FORWARDER.finditer(self.source))
        return sorted(found, key=lambda match: match.start())

    def replace(self, matches, texts):
        result, position = '', 0
        for match, text in zip(matches, texts):
            result += self.source[position:match.start()] + text
            position = match.end()
        return result + self.source[position:]

    def split(self):
        matches = self.matches()
        functions = [Function(self.declaration_of(match)) for match in matches]
        unit = functions[0].indent
        virtuals = '\n\n'.join(f.virtual() for f in functions)
        overrides = '\n\n'.join(f.override() for f in functions if f.name not in self.by_hand)
        declarations = '\n\n'.join(re.sub('^', unit, f.text, flags=re.M) for f in functions)
        desktop = (f'{overrides}\n\n{unit}internal static unsafe partial class Native\n{unit}{{\n{declarations}\n{unit}}}')
        return [(self.api, f.contract) for f in functions], {
            self.path: self.replace(matches, [f.forwarder() for f in functions]),
            self.virtual_path: file_text(self.source, self.namespace, f'internal abstract unsafe partial class Native{self.api}',
                                         self.path.name, virtuals),
            self.desktop_path: file_text(self.source, DESKTOP_NAMESPACE, f'internal sealed unsafe partial class Desktop{self.api}',
                                         self.path.name, desktop, (self.namespace,)),
        }

    def join(self):
        matches = self.matches()
        return matches, {self.path: self.replace(matches, [self.declaration_of(match)[0] for match in matches])}


def written_files(root):
    """The files of parts 2 and 3, and the one with the hash, that are in the repository now."""
    for folder in (MAIN, DESKTOP):
        for path in sorted((root / folder).rglob('*.cs')):
            if not {'bin', 'obj'} & set(path.parts) and '// Written by tools/native-layer/native_layer.py' in path.read_text(encoding='utf-8'):
                yield path


def api_files(root):
    written = set(written_files(root))
    for path in sorted((root / MAIN).rglob('*.cs')):
        if {'bin', 'obj'} & set(path.parts) or path in written:
            continue
        source = path.read_text(encoding='utf-8-sig')
        if DECLARATION.search(source) or FORWARDER.search(source):
            yield ApiFile(root, path, source)


def main():
    if len(sys.argv) not in (2, 3) or sys.argv[1] not in ('split', 'check', 'join'):
        raise SystemExit('usage: native_layer.py split|check|join [<repository root>]')
    command = sys.argv[1]
    root = Path(sys.argv[2] if len(sys.argv) == 3 else Path(__file__).parents[2]).resolve()

    functions, wanted, sources = [], {}, list(api_files(root))
    for api_file in sources:
        found, files = api_file.join() if command == 'join' else api_file.split()
        functions += found
        wanted.update(files)
    if not functions:
        raise SystemExit('no native functions found under ' + str(root / MAIN))
    if command != 'join':
        wanted[root / CONTRACT] = contract_text(root, functions)

    left = [text for path, text in wanted.items() if path.is_relative_to(root / MAIN)
            for text in re.findall(r'\[LibraryImport ?\((?:' + LIBRARIES + r')[^\n]*', text)]
    if command != 'join' and left:
        raise SystemExit('declarations this script cannot read:\n    ' + '\n    '.join(left))

    changed = [path for path, text in wanted.items() if not path.exists() or path.read_text(encoding='utf-8') != text]
    stale = [path for path in written_files(root) if path not in wanted]
    for path in changed + stale:
        print(('delete ' if path in stale else 'write  ') + str(path.relative_to(root)))
    if command != 'check':
        for path in changed:
            path.parent.mkdir(parents=True, exist_ok=True)
            path.write_text(wanted[path], encoding='utf-8', newline='\n')
        for path in stale:
            path.unlink()
    print(f'{len(functions)} native functions in {len(sources)} API files; {len(changed)} files {"differ" if command == "check" else "written"}, '
          f'{len(stale)} {"stale" if command == "check" else "deleted"}')
    if command == 'check' and (changed or stale):
        raise SystemExit(1)


main()
