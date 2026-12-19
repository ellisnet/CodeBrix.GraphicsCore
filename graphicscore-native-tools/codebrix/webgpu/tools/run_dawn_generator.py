#!/usr/bin/env python3
# Runs Dawn's own code generator (the vendored copy in skia/third_party/externals/dawn/generator) with the
# vendored jinja2 and markupsafe, nothing installed. Run with python3 -I (isolated mode; this script puts the
# generator and the two packages on sys.path itself):
#
#   python3 -I run_dawn_generator.py <output folder> <target>[,<target>...]
#
# Targets used by this layer:
#   headers,cpp_headers        -> include/dawn/webgpu.h, include/dawn/dawn_proc_table.h, include/dawn/webgpu_cpp.h, ...
#                                 (what a host syntax check of the layer needs; the native build generates its own)
#   webgpu_dawn_native_proc    -> src/dawn/native/webgpu_dawn_native_proc.cpp (the input of generate_forwarders.py)
#   version                    -> include/dawn/dawn_version.h (Dawn's version generator, from the pinned commit
#                                 below instead of git; webgpu.h includes it). Run it on its own.
import os
import runpy
import sys

HERE = os.path.dirname(os.path.abspath(__file__))
EXTERNALS = os.path.normpath(os.path.join(HERE, '..', '..', '..', 'skia', 'third_party', 'externals'))
DAWN = os.path.join(EXTERNALS, 'dawn')


# The Dawn commit vendored under skia/third_party/externals/dawn (vendor-pins.txt).
DAWN_COMMIT = '72aee74975dac127091ec430b3403af941b2d084'


def main():
    if len(sys.argv) != 3:
        sys.exit('usage: python3 -I run_dawn_generator.py <output folder> <target>[,<target>...]')
    output = os.path.abspath(sys.argv[1])
    targets = sys.argv[2]
    sys.dont_write_bytecode = True  # never write __pycache__ into the vendored tree
    sys.path.insert(0, os.path.join(DAWN, 'generator'))
    if targets == 'version':
        os.makedirs(output, exist_ok=True)
        version_file = os.path.join(output, 'dawn_commit.txt')
        with open(version_file, 'w') as f:
            f.write(DAWN_COMMIT)
        sys.argv = [
            os.path.join(DAWN, 'generator', 'dawn_version_generator.py'),
            'gen',
            '--dawn-dir', DAWN,
            '--version-file', version_file,
            '--version-json', os.path.join(DAWN, 'src', 'dawn', 'dawn_version.json'),
            '--template-dir', os.path.join(DAWN, 'generator', 'templates'),
            '--output-dir', output,
            '--jinja2-path', os.path.join(EXTERNALS, 'jinja2'),
            '--markupsafe-path', os.path.join(EXTERNALS, 'markupsafe'),
        ]
        runpy.run_path(sys.argv[0], run_name='__main__')
        return
    sys.argv = [
        os.path.join(DAWN, 'generator', 'dawn_json_generator.py'),
        '--dawn-json', os.path.join(DAWN, 'src', 'dawn', 'dawn.json'),
        '--wire-json', os.path.join(DAWN, 'src', 'dawn', 'dawn_wire.json'),
        '--native-json', os.path.join(DAWN, 'src', 'dawn', 'dawn_native.json'),
        '--kotlin-json', os.path.join(DAWN, 'src', 'dawn', 'dawn_kotlin.json'),
        '--webgpu-kt-docs', os.path.join(DAWN, 'src', 'dawn', 'webgpu_kt_docs.json'),
        '--targets', targets,
        '--template-dir', os.path.join(DAWN, 'generator', 'templates'),
        '--root-dir', DAWN,
        '--output-dir', output,
        '--jinja2-path', os.path.join(EXTERNALS, 'jinja2'),
        '--markupsafe-path', os.path.join(EXTERNALS, 'markupsafe'),
    ]
    runpy.run_path(sys.argv[0], run_name='__main__')


main()
