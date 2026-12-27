#!/usr/bin/env python3
"""Renames the SK... and Skia... names of CodeBrix.GraphicsCore to Gfx... in a source tree.

  gfx_rename.py --profile graphicscore --dry-run <folder>
  gfx_rename.py --profile graphicscore <folder>

It works from the explicit name lists in names/ and never from a pattern: an SK... name that is in no list is left
alone and reported. Whole identifiers only, in code, XML doc comments, strings, XAML, project files and docs. Files
named after a renamed type are renamed too. Lines and trailing comments that are a "//was previously:" comment are
never changed. A second run changes nothing.

Profiles (profiles/*.json):
  graphicscore   the CodeBrix.GraphicsCore repository
  consumer       a repository that uses CodeBrix.GraphicsCore (VideoPlayback, TclTk, Plotter, Imaging.Drawing, samples)
  platform       CodeBrix.Platform: the consumer names and Platform's own SK types

In a consumer repository some files use the real SkiaSharp, and some are compiled twice, once for each library. There
SKCanvas is SkiaSharp's name and must stay. The tool finds out, file by file, which library a file uses: from its using
directives and namespace, or else from the projects that compile it. In a file it skips, only names written with a
CodeBrix.GraphicsCore qualifier (CodeBrix.GraphicsCore.Skia.SKPaint, or an alias of that namespace) are renamed. In a
file it changes, names written with a SkiaSharp qualifier are kept. All skipped files are in the report. Web addresses
are kept too, except those of our own repositories (github.com/ellisnet/...). Lines listed in names/keep-lines.txt are
never changed.

Python 3 standard library only.
"""
import argparse
import bisect
import collections
import fnmatch
import json
import os
import re
import sys

HERE = os.path.dirname(os.path.abspath(__file__))
SKIP_FOLDERS = {'bin', 'obj', '.git', '.vs', 'graphicscore-native-tools', 'node_modules'}
IDENTIFIER = re.compile(r'(?<!\w)[^\W\d]\w*')
WAS_PREVIOUSLY = re.compile(r'(?<!/)//\s*was previously\s*:', re.IGNORECASE)
SUSPECT = re.compile(r'SK(?=[A-Z])|Skia|Dawn')
ESCAPES = 'nrtabfv'


# ---------------------------------------------------------------- name lists

def read_lines(name):
    path = os.path.join(HERE, 'names', name + '.txt')
    with open(path, encoding='utf-8') as f:
        for number, line in enumerate(f, 1):
            line = line.split('#')[0].strip()
            if line:
                yield path, number, line


def read_map(names):
    result = {}
    for name in names:
        for path, number, line in read_lines(name):
            match = re.fullmatch(r'(\w+) -> (\w+)', line)
            if not match:
                sys.exit(f'{path}:{number}: not "Old -> New": {line}')
            old, new = match.groups()
            if result.get(old, new) != new:
                sys.exit(f'{path}:{number}: {old} already maps to {result[old]}')
            result[old] = new
    return result


def read_scoped(names):
    rules = []
    for name in names:
        for path, number, line in read_lines(name):
            match = re.fullmatch(r'(member|enum)\s+([\w,]+) : (\w+) -> (\w+)|(property)\s+(\w+) : (\w+)', line)
            if not match:
                sys.exit(f'{path}:{number}: not a scoped rule: {line}')
            g = match.groups()
            rules.append((g[0], g[1].split(','), g[2], g[3]) if g[0] else (g[4], [g[5]], g[6], g[6]))
    return rules


def read_keep(names):
    exact, patterns = set(), []
    for name in names:
        for _, _, line in read_lines(name):
            if line.startswith('re:'):
                patterns.append(re.compile(line[3:]))
            else:
                exact.add(line)
    return lambda word: word in exact or any(p.fullmatch(word) for p in patterns)


def read_line_patterns(names):
    return [re.compile(line) for name in names for _, _, line in read_lines(name)]


def check_maps(names, scoped):
    """A new name must not be an old name (the run would not be idempotent), and no two old names may meet."""
    problems = []
    for old, new in names.items():
        if new in names:
            problems.append(f'{old} -> {new}: the new name is itself in the list')
    by_new = collections.defaultdict(list)
    for old, new in names.items():
        by_new[new].append(old)
    problems += [f'{" and ".join(olds)} both become {new}' for new, olds in by_new.items() if len(olds) > 1]
    if problems:
        sys.exit('name lists: ' + '; '.join(problems))


# ---------------------------------------------------------------- which library a file uses

USING = re.compile(r'^[ \t]*(?:global\s+)?using\s+(?:static\s+)?(?:(\w+)\s*=\s*)?(?:global::)?([\w.]+)', re.MULTILINE)
NAMESPACE = re.compile(r'^[ \t]*namespace\s+([\w.]+)', re.MULTILINE)
DECLARATION = re.compile(r'^[ \t]*((?:(?:public|internal|private|protected|static|sealed|abstract|partial|unsafe|readonly|ref|file|new)\s+)*)'
                         r'(?:class|struct|interface|enum|record(?:\s+(?:class|struct))?|delegate\s+[\w.<>\[\]]+)\s+(\w+)', re.MULTILINE)
# A method declaration: a type (or "static", "override" ...) in front of the name, and a body after the parameters.
METHOD = re.compile(r'(?:^|[;{}\]])[ \t]*(?!(?:return|new|await|throw|else|in|is|as|case|yield|using|var)\b)[\w.<>\[\],? \t]*[\w>\]?][ \t]+(\w+)[ \t]*\('
                    r'(?=[^()]*(?:\([^()]*\)[^()]*)*\)\s*(?:\{|=>|where\b))', re.MULTILINE)
WEB_ADDRESS = re.compile(r'https?://[^\s"<>)]+')
OUR_WEB_ADDRESS = re.compile(r'https?://(?:github\.com|raw\.githubusercontent\.com)/ellisnet/')


def strip_comments(text):
    """C# text with comments blanked, strings kept: good enough to find directives and declarations."""
    return re.sub(r'//[^\n]*|/\*.*?\*/', lambda m: re.sub(r'[^\n]', ' ', m.group()), text, flags=re.DOTALL)


def is_skiasharp(name):
    return name == 'SkiaSharp' or name.startswith('SkiaSharp.')


def is_graphicscore(name):
    return name == 'CodeBrix.GraphicsCore' or name.startswith('CodeBrix.GraphicsCore.')


class Projects:
    """Which library each .csproj compiles against, and which projects compile a file."""

    def __init__(self, root, files):
        self.projects = []
        for path in files:
            if not path.endswith('.csproj'):
                continue
            text = open(os.path.join(root, path), encoding='utf-8-sig', errors='replace').read()
            text = re.sub(r'<!--.*?-->', '', text, flags=re.DOTALL)
            folder = os.path.dirname(path)
            packages = re.findall(r'<PackageReference\s+Include="([^"]+)"', text)
            references = [os.path.basename(r.replace('\\', '/')) for r in re.findall(r'<ProjectReference\s+Include="([^"]+)"', text)]
            graphicscore = (re.search(r'<DefineConstants>[^<]*GRAPHICSCORE', text) is not None
                            or any(p.startswith('CodeBrix.GraphicsCore') or '.GraphicsCore.' in p for p in packages)
                            or any('.GraphicsCore' in r for r in references))
            skiasharp = any(p.startswith('SkiaSharp') or p.startswith('CodeBrix.SkiaSvg') for p in packages)
            views = any(p.startswith('CodeBrix.Platform.SkiaSharp.Views') for p in packages)
            includes = []
            for include, attributes in re.findall(r'<Compile\s+Include="([^"]+)"([^>]*)>', text):
                exclude = re.search(r'Exclude="([^"]+)"', attributes)
                includes.append(([self.resolve(folder, p) for p in include.split(';')],
                                 [self.resolve(folder, p) for p in exclude.group(1).split(';')] if exclude else []))
            self.projects.append((path, folder, graphicscore, skiasharp, includes, set(references), views))
        # A project that references a SkiaSharp project gets SkiaSharp through it, and the same for GraphicsCore.
        by_name = {os.path.basename(p[0]): i for i, p in enumerate(self.projects)}
        for _ in range(8):
            for i, (path, folder, g, s, includes, references, v) in enumerate(self.projects):
                for reference in references:
                    if reference in by_name:
                        other = self.projects[by_name[reference]]
                        g, s, v = g or other[2], s or other[3], v or other[6]
                self.projects[i] = (path, folder, g, s, includes, references, v)

    @staticmethod
    def resolve(folder, pattern):
        path = os.path.normpath(os.path.join(folder, pattern.replace('\\', '/')))
        text = re.escape(path).replace(r'\*\*/', '(?:.*/)?').replace(r'\*\*', '.*').replace(r'\*', '[^/]*')
        return re.compile(text)

    def compiled_by(self, path):
        nearest = [p for p in self.projects if p[1] == '' or path.startswith(p[1] + '/')]
        nearest.sort(key=lambda p: -len(p[1]))
        found = [p for p in nearest if p[1] == nearest[0][1]] if nearest else []
        for project in self.projects:
            if project in found:
                continue
            for includes, excludes in project[4]:
                if any(i.fullmatch(path) for i in includes) and not any(e.fullmatch(path) for e in excludes):
                    found.append(project)
                    break
        return found


class Classifier:
    """Decides, for one file, whether its unqualified SK names are CodeBrix.GraphicsCore's."""

    def __init__(self, profile, root, files):
        self.all_ours = profile.get('all-files-use-graphicscore', False)
        self.default = profile.get('project-default')
        self.docs = profile.get('docs', 'graphicscore-only')
        self.skiasharp_paths = profile.get('skiasharp-paths', [])
        self.projects = None if self.all_ours else Projects(root, files)

    def uses_views(self, path):
        """Whether a project that compiles the file references CodeBrix.Platform's SkiaSharp.Views add-in."""
        return any(p[6] for p in self.projects.compiled_by(path))

    def classify(self, path, text):
        """Returns (change unqualified names?, reason)."""
        extension = os.path.splitext(path)[1].lower()
        if self.all_ours:
            return True, 'the GraphicsCore repository'
        if matches(path, self.skiasharp_paths) and not (extension == '.cs' and any(
                is_graphicscore(name) for alias, name in USING.findall(strip_comments(text)) if not alias)):
            return False, 'belongs to the SkiaSharp part of the repository'
        if extension in ('.md', '.txt'):
            if self.docs == 'all' or 'graphicscore' in path.lower():
                return True, 'doc of GraphicsCore code'
            return False, 'doc that may describe SkiaSharp code'
        projects = self.projects.compiled_by(path)
        any_core = any(p[2] for p in projects)
        any_skia = any(p[3] and not p[2] for p in projects)
        if extension != '.cs':
            if any_skia:
                return False, 'its project uses SkiaSharp'
            if any_core or self.default == 'graphicscore':
                return True, 'its project uses CodeBrix.GraphicsCore'
            return False, 'its project references neither library'

        code = strip_comments(text)
        used = [name for _, name in USING.findall(code) if not _]
        spaces = NAMESPACE.findall(code)
        skia = any(is_skiasharp(n) for n in used + spaces)
        # Any mention counts: "using CodeBrix.GraphicsCore.Skia;", a qualified name, or a namespace of our own.
        core = any(is_graphicscore(n) for n in used + spaces)
        if skia and core:
            return False, 'shared: compiled for SkiaSharp and for GraphicsCore'
        if skia:
            return False, 'uses SkiaSharp'

        if core and not any_skia:
            return True, 'uses CodeBrix.GraphicsCore'
        if any_core and any_skia:
            return False, 'shared: compiled by a GraphicsCore project and by a SkiaSharp project'
        if self.default == 'graphicscore' and not any_skia:
            return True, 'default of the profile'
        if any_core and len(projects) > 1 and not all(p[2] for p in projects):
            return False, 'shared: compiled by a GraphicsCore project and by a project without it'
        if any_core and all(p[2] and not p[3] for p in projects):
            return True, 'compiled by GraphicsCore projects only'
        if core:
            return True, 'uses CodeBrix.GraphicsCore'
        if any_core:
            return False, 'project references both libraries'
        if any_skia:
            return False, 'its project uses SkiaSharp'
        return False, 'its project references neither library'


# ---------------------------------------------------------------- the replacement

class Renamer:
    def __init__(self, names, everywhere, files, scoped, keep, keep_lines):
        self.names = names              # old -> new, where the file uses GraphicsCore
        self.everywhere = everywhere    # old -> new, in every file, SkiaSharp files too
        self.files = files              # file stems that are not type names
        self.scoped = scoped
        self.keep = keep
        self.keep_lines = keep_lines
        self.new_names = set(names.values()) | set(everywhere.values())

    @staticmethod
    def protected_spans(text):
        """Offsets of "//was previously:" comments; a whole-line one includes the // lines that continue it."""
        spans, offset, continues = [], 0, False
        for line in text.splitlines(keepends=True):
            match = WAS_PREVIOUSLY.search(line)
            if match:
                spans.append((offset + match.start(), offset + len(line)))
                continues = line[:match.start()].strip() == ''
            elif continues and re.match(r'\s*//(?!/)', line):
                spans.append((offset, offset + len(line)))
            else:
                continues = False
            offset += len(line)
        return spans

    @staticmethod
    def qualifier(text, start):
        """The dotted name in front of an identifier: "SkiaSharp.Views" for SkiaSharp.Views.SKx, "" for none."""
        match = re.search(r'([\w.]+|\w+:)\s*\.?\s*$', text[max(0, start - 200):start])
        if text[max(0, start - 1):start] == ':' and match and match.group(1).endswith(':'):
            return match.group(1)[:-1]              # a XAML prefix, skia:SKXamlCanvas
        dotted = re.search(r'(\w[\w.]*?)\s*\.\s*$', text[max(0, start - 200):start])
        return dotted.group(1) if dotted else ''

    def kept_spans(self, text):
        """Web addresses of others, and the lines of names/keep-lines.txt."""
        spans = [m.span() for m in WEB_ADDRESS.finditer(text) if not OUR_WEB_ADDRESS.match(m.group())]
        for pattern in self.keep_lines:
            for match in pattern.finditer(text):
                start = text.rfind('\n', 0, match.start()) + 1
                end = text.find('\n', match.end())
                spans.append((start, len(text) if end < 0 else end))
        return spans

    def rename(self, path, text, ours, own=frozenset(), everywhere=None):
        """Returns (new text, Counter of old names changed, list of notes)."""
        extension = os.path.splitext(path)[1].lower()
        everywhere = self.everywhere if everywhere is None else everywhere
        spans = self.protected_spans(text) if extension == '.cs' else []
        starts = [s for s, _ in spans]
        kept = self.kept_spans(text)

        aliases_skia, aliases_core = set(), set()
        if extension == '.cs':
            for alias, name in USING.findall(strip_comments(text)):
                if alias:
                    (aliases_skia if is_skiasharp(name) else aliases_core if is_graphicscore(name) else set()).add(alias)
        elif extension in ('.md', '.txt'):
            for alias, name in re.findall(r'\busing\s+(\w+)\s*=\s*(?:global::)?([\w.]+)\s*;', text):
                (aliases_skia if is_skiasharp(name) else aliases_core if is_graphicscore(name) else set()).add(alias)
        elif extension == '.xaml':
            for prefix, name in re.findall(r'xmlns:(\w+)\s*=\s*"(?:using|clr-namespace):([\w.]+)', text):
                (aliases_skia if is_skiasharp(name) else aliases_core if is_graphicscore(name) else set()).add(prefix)

        notes, counts, pieces, position = [], collections.Counter(), [], 0
        # "using SkiaSharp = CodeBrix.GraphicsCore.Skia;" in a shared file: "SkiaSharp.SKPaint" then means GraphicsCore's
        # type in one build and SkiaSharp's in the other. No rename and no type alias can serve both.
        both = extension == '.cs' and 'SkiaSharp' in aliases_core
        both_names = collections.Counter()
        mentions = {}
        lines = [0] + [m.end() for m in re.finditer('\n', text)]

        def line_of(offset):
            return bisect.bisect_right(lines, offset)

        def mentioned(types):
            key = tuple(types)
            if key not in mentions:
                words = [w for t in types for w in (t, self.names.get(t, t))]
                mentions[key] = re.search(r'\b(?:' + '|'.join(words) + r')\b', text) is not None
            return mentions[key]

        for match in IDENTIFIER.finditer(text):
            word, start = match.group(), match.start()
            # "\tSKPaint" in a C# string: the letter belongs to the escape.
            if start and text[start - 1] == '\\' and word[0] in ESCAPES and extension == '.cs' and word[1:] in self.names:
                word, start = word[1:], start + 1
            new = self.names.get(word) or everywhere.get(word)
            rule = None
            if new is None or any(r[0] == 'property' and r[2] == word for r in self.scoped):
                rule = next((r for r in self.scoped if r[2] == word), None)
                if rule is None:
                    continue
            index = bisect.bisect_right(starts, start) - 1
            if index >= 0 and start < spans[index][1]:
                counts['(kept) in a //was previously: comment'] += 1
                continue

            if any(s <= start < e for s, e in kept):
                counts['(kept) in a web address or a line of keep-lines.txt'] += 1
                continue

            qualifier = self.qualifier(text, start)
            first = qualifier.split('.')[0]
            if word in own and not is_graphicscore(qualifier) and first not in aliases_core:
                counts['(kept) a type or method of the repository itself'] += 1
                continue
            if word in everywhere:
                counts[word] += 1
            else:
                if is_skiasharp(qualifier) or first in aliases_skia:
                    if both and qualifier == 'SkiaSharp' and word in self.names:
                        both_names[word] += 1
                    counts['(kept) qualified with SkiaSharp'] += 1
                    continue
                if not ours and not is_graphicscore(qualifier) and first not in aliases_core:
                    counts[f'(skipped) {word}'] += 1
                    continue
                if rule:
                    new = self.scoped_name(rule, text, start, word, qualifier, mentioned)
                    if new is None:
                        if rule[0] == 'member':
                            notes.append(('hand', line_of(start), f'{word}: renamed only in files that mention {" or ".join(rule[1])}'))
                        continue
                    if new == word:
                        continue
                counts[word] += 1
            pieces.append(text[position:start])
            pieces.append(new)
            position = start + len(word)
        pieces.append(text[position:])
        if both_names:
            line = line_of(re.search(r'using\s+SkiaSharp\s*=', text).start())
            notes.append(('hand', line, 'SkiaSharp is an alias of CodeBrix.GraphicsCore.Skia here, so these '
                          f'{sum(both_names.values())} names mean both libraries: '
                          + ', '.join(f'SkiaSharp.{n} {c}' for n, c in sorted(both_names.items()))))
        if ours:
            for match in re.finditer(r'(?<!\w)SK(?=\*|\.\.\.)', text):
                if any(s <= match.start() < e for s, e in kept):
                    continue
                notes.append(('hand', line_of(match.start()), 'the text names the types as a group: SK* or SK...'))
        result = ''.join(pieces)
        return self.keep_columns(text, result) if extension == '.txt' else result, counts, notes

    @staticmethod
    def keep_columns(old, new):
        """Keeps the columns of the aligned listings in plain-text docs: where two or more spaces separate two columns, the
        second column starts where it did, or two spaces after the first when that one became too long."""
        result = []
        for before, after in zip(old.split('\n'), new.split('\n')):
            if before != after:
                parts, was = re.split(r'(?<=\S)( {2,})(?=\S)', after), re.split(r'(?<=\S)( {2,})(?=\S)', before)
                if len(parts) == len(was) > 1:
                    line, column = parts[0], len(was[0])
                    for i in range(1, len(parts), 2):
                        column += len(was[i])
                        line = line.ljust(max(column, len(line) + 2)) + parts[i + 1]
                        column += len(was[i + 1])
                    after = line
            result.append(after)
        return '\n'.join(result)

    def scoped_name(self, rule, text, start, word, qualifier, mentioned):
        kind, types, old, new = rule
        owner = [w for t in types for w in (t, self.names.get(t, t))]
        if kind == 'member':
            return new if mentioned(types) else None
        if kind == 'enum':
            if qualifier.split('.')[-1] in owner:
                return new
            # The declaration, in code ("enum SKGraphiteBackend {" ... "Dawn = 0,") or in a doc's listing.
            head = re.search(r'(?:' + '|'.join(owner) + r')\b[^{}]*\{[^{}]*$', text[max(0, start - 4000):start])
            line_start = text.rfind('\n', 0, start) + 1
            in_comment = '//' in text[line_start:start]
            after = text[start + len(word):start + len(word) + 20]
            return new if head and not in_comment and re.match(r'\s*[=,}/|]', after) else None
        # property: "SkiaModel SkiaModel { get; }", "svg.SkiaModel", and SkiaModel used inside the class that has it.
        renamed = self.names[word]
        before = text[max(0, start - 200):start]
        after = text[start + len(word):start + len(word) + 60]
        if re.search(r'\b(?:' + word + '|' + renamed + r')[ \t]+$', before) and re.match(r'\s*(\{|=>)', after):
            return word
        if qualifier:
            return renamed if qualifier.split('.')[-1] == 'Svg' else word
        if re.search(r'\bclass\s+(?:' + '|'.join(owner) + r')\b', text):
            is_type = re.match(r'[ \t]+\w', after) or re.search(r'\bnew\s+$', before) or re.search(r'cref="$', before)
            return renamed if is_type else word
        return renamed

    def file_name(self, name, everywhere):
        """The new name of a file: every part between dots, or between underscores, that is an old name is renamed."""
        def part(stem):
            for source in (self.files, everywhere, self.names):
                if stem in source:
                    return source[stem]
            if '_' in stem:
                return '_'.join(part(p) for p in stem.split('_'))
            return stem
        stem, extension = os.path.splitext(name)
        return '.'.join(part(p) for p in stem.split('.')) + extension


# ---------------------------------------------------------------- the run

def list_files(root):
    result = []
    for folder, folders, files in os.walk(root):
        # Never this tool itself, when it is kept inside the tree: its lists and test files are made of old names.
        folders[:] = sorted(f for f in folders if f not in SKIP_FOLDERS and os.path.realpath(os.path.join(folder, f)) != os.path.realpath(HERE))
        for name in sorted(files):
            path = os.path.join(folder, name)
            if not os.path.islink(path):
                result.append(os.path.relpath(path, root).replace(os.sep, '/'))
    return result


def load(root, path):
    """The text of a file, or None for a binary one. Line endings and a byte-order mark are kept as they are."""
    with open(os.path.join(root, path), 'rb') as f:
        data = f.read()
    if b'\0' in data:
        return None
    try:
        return data.decode('utf-8')
    except UnicodeDecodeError:
        return None


def matches(path, patterns):
    return any(fnmatch.fnmatch(path, p) or fnmatch.fnmatch(path, '*/' + p) for p in patterns)


def run(root, profile, options):
    names = read_map(profile['names'])
    groups = {}
    for group, settings in profile.get('groups', {}).items():
        if group not in options.without and (settings.get('default', True) or group in options.with_):
            groups[group] = (read_map(settings['names']), settings.get('only-with-views-add-in', False))
    everywhere = {o: n for group, _ in groups.values() for o, n in group.items()}
    for group in options.without + options.with_:
        if group not in profile.get('groups', {}):
            sys.exit(f'profile {options.profile} has no group {group}')
    scoped = read_scoped(profile['scoped'])
    check_maps({**names, **everywhere}, scoped)
    renamer = Renamer(names, everywhere, read_map(profile['files']), scoped, read_keep(profile['keep']),
                      read_line_patterns(profile.get('keep-lines', [])))

    files = list_files(root)
    extensions = set(profile['extensions'])
    skip_paths = profile.get('skip-paths', []) + options.skip
    classifier = Classifier(profile, root, files)

    report = {'folder': os.path.abspath(root), 'profile': options.profile, 'dry-run': options.dry_run,
              'files-changed': {}, 'names': collections.Counter(), 'files-renamed': {}, 'files-skipped': {},
              'hand-edits': [], 'unlisted-names': {}, 'own-types': [], 'other-file-types': {}, 'review-lines': [],
              'kept': collections.Counter()}

    texts = {}
    for path in files:
        if matches(path, skip_paths):
            continue
        if os.path.splitext(path)[1].lower() in extensions:
            text = load(root, path)
            if text is not None:
                texts[path] = text
        elif os.path.getsize(os.path.join(root, path)) < 4_000_000:
            text = load(root, path)
            if text:
                found = sorted({w for w in IDENTIFIER.findall(text) if w in names or w in everywhere})
                if found:
                    report['other-file-types'][path] = found

    # A type of the repository's own that happens to have an old name (CodeBrix.Plotter.Skia.SkiaExtensions) is not ours
    # to rename. In code its name means that type where its namespace encloses the file's or is imported; in docs, when
    # the type is public. Platform's own SK types are in the platform list on purpose.
    own_types = []
    if not profile.get('all-files-use-graphicscore'):
        shared = set(read_map([n for n in profile['names'] if n != 'platform']))
        for path, text in texts.items():
            if path.endswith('.cs'):
                code = strip_comments(text)
                for modifiers, name in DECLARATION.findall(code):
                    if name in shared:
                        space = (NAMESPACE.findall(code) or [''])[0]
                        own_types.append((name, space, 'public' in modifiers))
                        report['own-types'].append(f"{name} ({'public' if 'public' in modifiers else 'internal'}, {path})")

    own_members = set()

    def own_names(path, text):
        if not path.endswith('.cs'):
            return own_members | {name for name, _, public in own_types if public}
        if not own_types:
            return own_members
        code = strip_comments(text)
        spaces = NAMESPACE.findall(code)
        imported = {name for alias, name in USING.findall(code) if not alias}
        return own_members | {name for name, space, _ in own_types
                              if space in imported or any(s == space or s.startswith(space + '.') for s in spaces)}

    def everywhere_for(path):
        result = {}
        for group, only_with_views in groups.values():
            if not only_with_views or classifier.uses_views(path):
                result.update(group)
        return result

    decisions = {}
    for path, text in texts.items():
        ours, reason = classifier.classify(path, text)
        if path in options.force:
            ours, reason = True, 'forced on the command line'
        decisions[path] = (ours, reason)
        # A method the repository declares itself in a file that keeps its SK names (CodeBrix.Plotter's own ToSKColor, in
        # source shared with the SkiaSharp package) keeps its name; so do the calls to it from GraphicsCore-only files.
        if (not ours and path.endswith('.cs') and not matches(path, classifier.skiasharp_paths) and re.search(r'\wSK[A-Z]\w*\s*\(', text)
                and any(p[2] for p in classifier.projects.compiled_by(path))):
            for name in METHOD.findall(strip_comments(text)):
                if re.search(r'\wSK[A-Z]', name) and name in names and name not in own_members:     # not a constructor
                    own_members.add(name)
                    report['own-types'].append(f'{name}() ({path})')

    # File names first, so that references to them can be fixed.
    moved = {}
    for path in files:
        if matches(path, skip_paths) or os.path.splitext(path)[1].lower() not in extensions:
            continue
        folder, name = os.path.split(path)
        ours = decisions.get(path, (False, ''))[0]
        here = everywhere_for(path)
        stem = name.split('.')[0]
        new = renamer.file_name(name, here)
        if new != name and stem not in own_names(path, texts.get(path, '')) and (ours or stem in here):
            moved[path] = os.path.join(folder, new).replace(os.sep, '/')
    existing = set(files)
    for old, new in moved.items():
        if new in existing:
            sys.exit(f'{old}: {new} exists already')
    if len(set(moved.values())) != len(moved):
        sys.exit('two files would get the same name: ' + str(moved))
    report['files-renamed'] = moved
    basenames = {os.path.basename(o): os.path.basename(n) for o, n in moved.items()}
    basename_pattern = re.compile(r'(?<![\w.])(' + '|'.join(sorted(map(re.escape, basenames), key=len, reverse=True)) + r')(?!\w)') if basenames else None

    changed = {}
    for path, text in texts.items():
        ours, reason = decisions[path]
        new, counts, notes = renamer.rename(path, text, ours, own_names(path, text), everywhere_for(path))
        if basename_pattern and not (path.endswith('.cs') and WAS_PREVIOUSLY.search(new)):
            before = new
            new = basename_pattern.sub(lambda m: basenames[m.group(1)], new)
            if new != before:
                counts['(file name references)'] += 1
        elif basename_pattern:
            spans = renamer.protected_spans(new)
            new = basename_pattern.sub(lambda m: m.group() if any(s <= m.start() < e for s, e in spans)
                                       else basenames[m.group(1)], new)
        done = {k: v for k, v in counts.items() if not k.startswith('(kept)') and not k.startswith('(skipped)')}
        skipped = {k[10:]: v for k, v in counts.items() if k.startswith('(skipped)')}
        for key, value in counts.items():
            if key.startswith('(kept)'):
                report['kept'][key[7:]] += value
        if skipped:
            report['files-skipped'][path] = {'reason': reason, 'hits': sum(skipped.values()), 'names': skipped}
        for kind, line, note in notes:
            report['hand-edits'].append(f'{path}:{line}: {note}')
        if new != text:
            changed[path] = new
            report['files-changed'][path] = dict(sorted(done.items()))
            report['names'].update(done)
            for number, (a, b) in enumerate(zip(text.split('\n'), new.split('\n')), 1):
                if a != b and re.search(r'(?<!\.)\bSkiaSharp\b', b):
                    report['review-lines'].append(f'{path}:{number}: {b.strip()[:200]}')
        spans = renamer.kept_spans(new) + (renamer.protected_spans(new) if path.endswith('.cs') else [])
        if ours:
            for match in IDENTIFIER.finditer(new):
                word = match.group()
                if (SUSPECT.search(word) and word not in renamer.new_names and word not in names and not renamer.keep(word)
                        and not any(s <= match.start() < e for s, e in spans)):
                    entry = report['unlisted-names'].setdefault(word, {'count': 0, 'where': []})
                    entry['count'] += 1
                    if len(entry['where']) < 3:
                        entry['where'].append(f"{path}:{new.count(chr(10), 0, match.start()) + 1}")

    if not options.dry_run:
        for path, text in changed.items():
            with open(os.path.join(root, path), 'wb') as f:
                f.write(text.encode('utf-8'))
        for old, new in moved.items():
            os.rename(os.path.join(root, old), os.path.join(root, new))
    return report


def write_report(report, path, verbose):
    out = []
    total = sum(v for k, v in report['names'].items())
    out.append(f"{'DRY RUN of ' if report['dry-run'] else ''}gfx_rename --profile {report['profile']} {report['folder']}")
    out.append(f"{len(report['files-changed'])} files changed, {total} names replaced, {len(report['files-renamed'])} files renamed, "
               f"{len(report['files-skipped'])} files skipped, {len(report['hand-edits'])} hand edits, "
               f"{len(report['unlisted-names'])} unlisted names")
    summary = list(out)

    def section(title, lines):
        out.append('')
        out.append(f'== {title} ({len(lines)})')
        out.extend(lines or ['none'])

    section('Hand edits: names the tool found but must not decide', report['hand-edits'])
    section("Unlisted SK/Skia/Dawn names (in no list; not changed)",
            [f"{n}: {e['count']}  {'  '.join(e['where'])}" for n, e in sorted(report['unlisted-names'].items())])
    section("The repository's own types and methods that have an old name (they keep it)", report['own-types'])
    reasons = collections.defaultdict(list)
    for p, e in report['files-skipped'].items():
        reasons[e['reason']].append(f"  {p}: {e['hits']} hits, {len(e['names'])} names")
    skipped = []
    for reason, lines in sorted(reasons.items()):
        skipped.append(f'{reason}: {len(lines)} files')
        skipped.extend(sorted(lines))
    section('Skipped files that contain old names, by reason', skipped)
    section('Kept: names of the lists that were left as they are', [f'{k}: {v}' for k, v in report['kept'].items()])
    section('Changed lines that also say SkiaSharp: read them', report['review-lines'])
    section('Old names in file types this profile does not process', [f"{p}: {', '.join(n)}" for p, n in report['other-file-types'].items()])
    section('Files renamed', [f'{o} -> {os.path.basename(n)}' for o, n in report['files-renamed'].items()])
    section('Names', [f'{n}: {c}' for n, c in sorted(report['names'].items())])
    section('Files changed', [f'{p}: {sum(c.values())}  ' + ', '.join(f'{n} {k}' for n, k in c.items())
                              for p, c in report['files-changed'].items()])
    text = '\n'.join(out) + '\n'
    if path:
        with open(path, 'w', encoding='utf-8', newline='\n') as f:
            f.write(text)
        with open(os.path.splitext(path)[0] + '.json', 'w', encoding='utf-8', newline='\n') as f:
            json.dump(report, f, indent=1, ensure_ascii=False)
        summary.append(f'report: {path}')
    print(text if verbose else '\n'.join(summary))


def main():
    parser = argparse.ArgumentParser(description=__doc__, formatter_class=argparse.RawDescriptionHelpFormatter)
    parser.add_argument('folder', help='root of the source tree')
    parser.add_argument('--profile', required=True, choices=sorted(f[:-5] for f in os.listdir(os.path.join(HERE, 'profiles'))))
    parser.add_argument('--dry-run', action='store_true', help='change nothing; report what would change')
    parser.add_argument('--report', metavar='FILE.txt', help='write the full report here, and the same as .json beside it')
    parser.add_argument('--verbose', action='store_true', help='print the full report')
    parser.add_argument('--force', action='append', default=[], metavar='PATH',
                        help='a file (relative to the folder) to change although the tool would skip it; repeatable')
    parser.add_argument('--skip', action='append', default=[], metavar='GLOB', help='files to leave alone; repeatable')
    parser.add_argument('--with', dest='with_', action='append', default=[], metavar='GROUP',
                        help='add a group of names that is off by default (consumer profile: platform)')
    parser.add_argument('--without', action='append', default=[], metavar='GROUP',
                        help='leave out a group of names that is on by default (platform profile: views)')
    options = parser.parse_args()
    if not os.path.isdir(options.folder):
        sys.exit(f'no such folder: {options.folder}')
    with open(os.path.join(HERE, 'profiles', options.profile + '.json'), encoding='utf-8') as f:
        profile = json.load(f)
    report = run(options.folder, profile, options)
    write_report(report, options.report, options.verbose)


if __name__ == '__main__':
    main()
