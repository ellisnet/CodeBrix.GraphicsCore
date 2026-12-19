#!/usr/bin/env python3
# Trims CodeBrix.WebGpu's binding-generator specs (wgpu.yml, codebrix.yml) to the CodeBrix.GraphicsCore.WebGpu
# contract: removes every item for a feature Dawn lacks (PLAN "Removed / dropped"). Usage:
#   python3 -I trim_specs.py <specs folder>   (edits wgpu.yml and codebrix.yml in place - run on a scratch copy)
import re
import sys

DROP = {
    'wgpu.yml': {
        # (section, indent, name)
        ('enums.s_type', 6): ['shader_source_GLSL', 'bind_group_entry_extras', 'bind_group_layout_entry_extras',
                              'query_set_descriptor_extras', 'primitive_state_extras'],
        ('enums.native_feature', 6): [
            'texture_binding_array', 'sampled_texture_and_storage_buffer_array_non_uniform_indexing',
            'pipeline_statistics_query', 'storage_resource_binding_array', 'partially_bound_binding_array',
            'buffer_binding_array', 'storage_texture_array_non_uniform_indexing', 'polygon_mode_line',
            'polygon_mode_point', 'conservative_rasterization', 'clear_texture', 'ray_query', 'shader_f64',
            'pipeline_cache', 'cooperative_matrix', 'acceleration_structure_binding_array'],
        ('enums', 2): ['native_query_type', 'pipeline_statistic_name', 'polygon_mode'],
        ('structs', 2): ['shader_define', 'shader_source_GLSL', 'registry_report', 'hub_report', 'global_report',
                         'image_subresource_range',
                         'bind_group_entry_extras', 'bind_group_layout_entry_extras', 'query_set_descriptor_extras',
                         'primitive_state_extras'],
        ('functions', 2): ['generate_report', 'command_encoder_clear_texture', 'compute_pass_encoder_begin_pipeline_statistics_query',
                           'compute_pass_encoder_end_pipeline_statistics_query',
                           'render_pass_encoder_begin_pipeline_statistics_query',
                           'render_pass_encoder_end_pipeline_statistics_query'],
    },
    'codebrix.yml': {
        ('enums', 2): ['s_type'],
        ('structs', 2): ['codebrix_vulkan_adopt_descriptor', 'codebrix_d3d12_adopt_descriptor',
                         'codebrix_metal_adopt_descriptor', 'codebrix_vulkan_adopt_requirements',
                         'codebrix_pipeline_cache_descriptor', 'codebrix_pipeline_descriptor_extras'],
        ('functions', 2): ['codebrix_instance_adopt_vulkan_device', 'codebrix_instance_adopt_d3d12_device',
                           'codebrix_instance_adopt_metal_device', 'codebrix_vulkan_get_adopt_requirements',
                           'codebrix_device_create_pipeline_cache', 'codebrix_adapter_get_pipeline_cache_key'],
        ('objects', 2): ['codebrix_pipeline_cache'],
    },
}


def remove_block(lines, indent, name, within=None):
    head = re.compile(r'^' + ' ' * indent + r'- name: ' + re.escape(name) + r'\s*$')
    start = None
    lo, hi = within if within else (0, len(lines))
    for i in range(lo, hi):
        if head.match(lines[i]):
            start = i
            break
    if start is None:
        raise SystemExit('not found: ' + name)
    end = start + 1
    while end < len(lines):
        line = lines[end]
        if line.strip() == '':
            end += 1
            continue
        lead = len(line) - len(line.lstrip(' '))
        if lead < indent or (lead == indent and line.lstrip().startswith('- ')):
            break
        end += 1
    # keep the blank lines that separated the block from its successor
    while end > start + 1 and lines[end - 1].strip() == '':
        end -= 1
    del lines[start:end]
    while start < len(lines) and start > 0 and lines[start].strip() == '' and lines[start - 1].strip() == '':
        del lines[start]


def section_range(lines, section):
    parts = section.split('.')
    top = re.compile(r'^' + parts[0] + r':')
    lo = next(i for i, l in enumerate(lines) if top.match(l))
    hi = next((i for i in range(lo + 1, len(lines)) if re.match(r'^[a-z_]+:', lines[i])), len(lines))
    if len(parts) == 2:
        sub = re.compile(r'^  - name: ' + parts[1] + r'\s*$')
        lo = next(i for i in range(lo, hi) if sub.match(lines[i]))
        hi = next((i for i in range(lo + 1, hi) if re.match(r'^  - name: ', lines[i])), hi)
    return lo, hi


def main():
    folder = sys.argv[1]
    for file_name, groups in DROP.items():
        path = folder + '/' + file_name
        with open(path, encoding='utf-8') as f:
            lines = f.read().split('\n')
        for (section, indent), names in groups.items():
            for name in names:
                remove_block(lines, indent, name, section_range(lines, section))
        # The contract version of this library's API (CodeBrix.WebGpu's is 4; dropping features made it 5).
        if file_name == 'codebrix.yml':
            for i in range(len(lines) - 1):
                if lines[i] == '  - name: api_version' and lines[i + 1].startswith('    value: '):
                    lines[i + 1] = '    value: 5'
        # A section left without items (codebrix.yml's objects: after the pipeline cache goes) must stay a list for
        # the generator's schema check: write it as an empty list.
        for i, line in enumerate(lines):
            m = re.match(r'^([a-z_]+):\s*$', line)
            if m is None:
                continue
            j = i + 1
            while j < len(lines) and lines[j].strip() == '':
                j += 1
            if j >= len(lines) or re.match(r'^[a-z_]+:', lines[j]):
                lines[i] = m.group(1) + ': []'
        with open(path, 'w', encoding='utf-8') as f:
            f.write('\n'.join(lines))


main()
