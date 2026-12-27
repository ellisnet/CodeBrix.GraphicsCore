using System;
using System.Buffers.Binary;
using System.Collections.Generic;
using System.IO;
using System.Text;

namespace CodeBrix.GraphicsCore.Android.Tests.WebGpuBindings;

/// <summary>Reads the exported symbols of a 64-bit little-endian ELF library (an Android native).</summary>
internal static class ElfExports
{
    /// <summary>The names of the defined dynamic symbols.</summary>
    /// <param name="path">The .so file.</param>
    /// <returns>The machine (62 x86-64, 183 AArch64) and the names.</returns>
    public static (int Machine, HashSet<string> Names) Read(string path)
    {
        ReadOnlySpan<byte> file = File.ReadAllBytes(path);
        if (file.Length < 64 || file[0] != 0x7F || file[1] != (byte)'E' || file[4] != 2 || file[5] != 1) throw new InvalidDataException(path + " is not a 64-bit little-endian ELF file.");
        int machine = BinaryPrimitives.ReadUInt16LittleEndian(file[18..]);
        int sections = (int)BinaryPrimitives.ReadUInt64LittleEndian(file[40..]);
        int entrySize = BinaryPrimitives.ReadUInt16LittleEndian(file[58..]);
        int count = BinaryPrimitives.ReadUInt16LittleEndian(file[60..]);
        HashSet<string> names = new HashSet<string>(StringComparer.Ordinal);
        for (int index = 0; index < count; index++)
        {
            ReadOnlySpan<byte> section = file.Slice(sections + (index * entrySize), entrySize);
            if (BinaryPrimitives.ReadUInt32LittleEndian(section[4..]) != 11) continue; // SHT_DYNSYM
            int offset = (int)BinaryPrimitives.ReadUInt64LittleEndian(section[24..]);
            int size = (int)BinaryPrimitives.ReadUInt64LittleEndian(section[32..]);
            int link = (int)BinaryPrimitives.ReadUInt32LittleEndian(section[40..]);
            int strings = (int)BinaryPrimitives.ReadUInt64LittleEndian(file.Slice(sections + (link * entrySize), entrySize)[24..]);
            for (int symbol = offset; symbol < offset + size; symbol += 24)
            {
                if (BinaryPrimitives.ReadUInt16LittleEndian(file[(symbol + 6)..]) == 0) continue; // undefined: an import
                ReadOnlySpan<byte> name = file[(strings + (int)BinaryPrimitives.ReadUInt32LittleEndian(file[symbol..]))..];
                names.Add(Encoding.ASCII.GetString(name[..name.IndexOf((byte)0)]));
            }
        }

        return (machine, names);
    }
}
