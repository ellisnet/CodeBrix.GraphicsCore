#!/usr/bin/env python3
# Writes ../expected-exports.txt: every wgpu* symbol libCodeBrixSkia exports for the WebGPU layer - all of Dawn's
# C entry points (generated/dawn_proc_names.inc), every function the C# binding imports
# (generated/binding-exports.txt), and the two wgpu.h multi-draw functions under their wgpuCodebrix* names.
#   python3 -I make_expected_exports.py
import os
import re

HERE = os.path.dirname(os.path.abspath(__file__))
LANE = os.path.normpath(os.path.join(HERE, '..'))

names = set(re.findall(r'CODEBRIX_DAWN_PROC\((\w+)\)', open(os.path.join(LANE, 'generated', 'dawn_proc_names.inc')).read()))
dawn = len(names)
for line in open(os.path.join(LANE, 'generated', 'binding-exports.txt')):
    line = line.strip()
    if line and not line.startswith('#'):
        names.add(line)
names.add('wgpuCodebrixRenderPassEncoderMultiDrawIndirect')
names.add('wgpuCodebrixRenderPassEncoderMultiDrawIndexedIndirect')

with open(os.path.join(LANE, 'expected-exports.txt'), 'w', encoding='utf-8', newline='\n') as f:
    f.write('# Every wgpu* symbol libCodeBrixSkia exports for the WebGPU layer (graphicscore-native-tools/codebrix/webgpu),\n')
    f.write('# one per line, sorted. Made by tools/make_expected_exports.py: %d Dawn C entry points + %d extensions.\n' % (dawn, len(names) - dawn))
    for name in sorted(names):
        f.write(name + '\n')
print(len(names), 'exports (%d Dawn, %d extensions)' % (dawn, len(names) - dawn))
