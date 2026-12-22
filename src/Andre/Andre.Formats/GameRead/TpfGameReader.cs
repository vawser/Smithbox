#nullable enable

namespace Andre.Formats.GameRead;

/// <summary>
/// A texture pack and the DDS files in it, as GXCGTextureBuilder_TPF reads them (141A03A20). The game takes size, format and
/// levels from each DDS header, and works out itself where the pixels are: the copies in the texture pack are not used.
/// </summary>
public sealed class TpfGameReader : IGameFileReader
{
    private const uint Tpf = 0x00465054, Dds = 0x20534444, Dx10 = 0x30315844;

    public bool Handles(string name, GameFile file) => file.Length >= 4 && file.U32(0) == Tpf || name.EndsWith(".tpf", StringComparison.OrdinalIgnoreCase);

    public void Check(string name, GameFile file, GameReadReport report)
    {
        // 141E980E0. Any of these makes the texture count 0
        if (file.Length < 0x10 || file.U32(0) != Tpf)
        {
            report.Fatal("TPF-Header", 0, "This is not a texture pack (TPF). The game loads no textures from it.");
            return;
        }
        long count = file.U32(8);
        if (count == 0)
        {
            report.Notice("TPF-Empty", 8, "The texture pack holds no textures.");
            return;
        }
        if (file.U8(0xC) != 0)
            report.Fatal("TPF-Header", 0xC, $"The texture pack is for another platform ({file.U8(0xC)}). The game loads no textures from it.");
        // DSR 140CE41B0 checks only the platform
        var listed = report.Game.TpfFormats;
        // DS2 924AC0 too
        var d3dx = report.Game.TpfD3dx9;
        if (listed == null && !d3dx && file.U8(0xD) != 3)
            report.Fatal("TPF-Header", 0xD, $"Byte 0xD of the header is {file.U8(0xD)}, and {report.Game.Name} only accepts 3. It loads no textures from this pack.");
        if (listed == null && !d3dx && file.U32(4) == 0)
            report.Fatal("TPF-Header", 4, "The texture pack says its data takes 0 bytes. The game loads no textures from it.");
        if (report.Issues.Count > 0) return;

        var names = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        var at = (file.U8(0xF) & 1) != 0 ? 0x30L : 0x10L;                // 141E97110
        for (var i = 0L; i < count; i++)
        {
            long data = file.U32(at), size = file.U32(at + 4), nameAt = file.U32(at + 0xC);
            var type = file.U8(at + 9);
            var label = file.U8(0xE) == 1 ? file.Utf16(nameAt) : file.Ascii(nameAt);   // 140B82DB3
            if (label.Length == 0) label = $"Texture {i}";
            else if (!names.Add(label))
                report.Notice("TPF-Name", at + 0xC, $"{label} is in the texture pack more than once.");

            if (listed != null)
            {
                CheckListed(file, report, listed, label, at, data, size);
            }
            else if (d3dx) CheckD3dx(file, report, label, at, data, size);
            // 141E9B400. The search for the next texture ends at the first one that fails (141E9717B)
            else if (!file.Has(data, 0x80) || file.U32(data) != Dds || file.U32(data + 4) == 0)
            {
                report.Fatal("TPF-Dds", at, $"{label} is not a DDS file (it may still be compressed). The game cannot load it, nor the {count - i - 1} textures after it.");
                return;
            }
            else CheckDds(file, report, label, type, at, data, size);

            // 141E971D2: entries are 0x14 bytes plus any extra blocks
            var next = at + 0x14;
            for (var extra = file.U32(at + 0x10); extra > 0; extra--) next += 8 + file.U32(next + 4);
            at = next;
        }
    }

    /// <summary>
    /// DSR 140CE4730, 140CEA1C0: size and mip levels come from the DDS file, but the format from the texture pack's own number, and the
    /// kind of texture from its type. Nothing else is looked at, not even whether it is a DDS file.
    /// </summary>
    private static void CheckListed(GameFile f, GameReadReport report, IReadOnlyList<byte> formats, string label, long entry, long d, long size)
    {
        if ((f.U8(entry + 0xB) & 2) != 0) return;                        // compressed on its own, 140CE48CB
        if (!f.Has(d, 0x80) || f.U32(d) != Dds)
        {
            report.Fatal("TPF-Dds", entry, $"{label} is not a DDS file (it may still be compressed). The game reads its size from whatever is there and cannot create it.");
            return;
        }

        int number = f.U8(entry + 8), type = f.U8(entry + 9);
        uint format = number < formats.Count ? formats[number] : 0u;
        uint height = f.U32(d + 0xC), width = f.U32(d + 0x10), mips = Math.Max(1, f.U32(d + 0x1C)), flags = f.U32(d + 0x50);
        if (format == 0)
        {
            report.Fatal("TPF-Format", entry + 8, $"{label} has the format number {number} in the texture pack, which {report.Game.Name} doesn't know. The texture is not created.");
            return;
        }
        if (type > 1)
        {
            report.Fatal("TPF-Type", entry + 9, $"{label} has the texture type {type}. {report.Game.Name} only creates types 0 and 1, and uses the missing texture anyway.");
            return;
        }
        if (width == 0 || height == 0)
        {
            report.Fatal("TPF-Size", d + 0xC, $"{label} is {width} x {height} pixels. The game cannot create it.");
            return;
        }
        if (mips > 32 - System.Numerics.BitOperations.LeadingZeroCount(Math.Max(width, height)))
        {
            report.Fatal("TPF-Mips", d + 0x1C, $"{label} says it has {mips} mip levels, more than a {width} x {height} texture can have. It cannot be created.");
            return;
        }

        var cube = (f.U32(d + 0x70) & 0x200) != 0;
        if (type == 0 && cube)
            report.Wrong("TPF-Cube", entry + 9, $"{label} is a cubemap, but the texture pack lists it as a flat texture. Shaders that expect a cubemap cannot use it.");
        else if (type == 1 && !cube)
            report.Wrong("TPF-Cube", entry + 9, $"{label} is listed as a cubemap, but its DDS file is not one. The game reads six images from it.");

        var dx10 = (flags & 4) != 0 && f.U32(d + 0x54) == Dx10;
        var (blockBytes, blockWidth, blockHeight) = Block(format);
        var packed = flags == 0x40;                                      // 140CEA234: three bytes to a pixel, made four
        var stored = Format(f, d, dx10);
        if (packed ? f.U32(d + 0x58) != 24 || blockBytes != 4 || blockWidth != 1 : stored != 0 && Family(stored) != Family(format))
            report.Wrong("TPF-Format", entry + 8, packed
                ? $"{label} has {f.U32(d + 0x58)} bits to a pixel and no alpha, which the game always reads as 24-bit colour. It will be garbled."
                : $"The texture pack gives {label} the format number {number}, which stands for {Family(format)}, but the DDS file holds {Family(stored)}. {report.Game.Name} goes by the number, so the texture will be garbled.");

        double total = 0;
        for (var m = 0; m < mips; m++)
        {
            long w = Math.Max(1, width >> m), h = Math.Max(1, height >> m);
            total += blockWidth > 1 ? (double)((w + 3) / 4) * ((h + 3) / 4) * blockBytes
                : (double)((w * (packed ? 3 : blockBytes) + 3) / 4 * 4) * h; // 140CEA35C: rows are filled up to four bytes
        }
        total = (dx10 ? 0x94 : 0x80) + total * (type == 1 ? 6 : 1);
        if (total > f.Length - d)
            report.Fatal("TPF-Pixels", d, $"{label} needs {total:0} bytes for its size, format and mip levels, but the texture pack ends before that. The game reads past the end.");
        else if (total > size)
            report.Wrong("TPF-Pixels", d, $"{label} needs {(long)total} bytes for its size, format and mip levels, but only has {size}. The game shows data of the next texture in its smallest levels.");
    }

    /// <summary>
    /// DS2 9246F0 hands the DDS file to D3DXCreateTextureFromFileInMemoryEx, or the one for cubemaps, with the number of mip levels
    /// from the texture pack (0 for all). D3DX makes the levels that are missing, and takes the format from the file.
    /// </summary>
    private static void CheckD3dx(GameFile f, GameReadReport report, string label, long entry, long d, long size)
    {
        if ((f.U8(entry + 0xB) & 2) != 0) return;                        // compressed on its own, 924816
        if (!f.Has(d, 0x80) || !f.Has(d, size))
        {
            report.Fatal("TPF-Pixels", entry, $"{label} (0x{size:X} bytes at 0x{d:X}) is outside the texture pack.");
            return;
        }
        if (f.U32(d) != Dds)
        {
            if (f.U32(d) == 0x474E5089 || f.U16(d) is 0x4D42 or 0xD8FF) return;    // D3DX takes PNG, BMP and JPG files too
            report.Fatal("TPF-Dds", entry, $"{label} is not a DDS file (it may still be compressed). The game cannot load it.");
            return;
        }

        int type = f.U8(entry + 9);
        uint height = f.U32(d + 0xC), width = f.U32(d + 0x10), mips = Math.Max(1, f.U32(d + 0x1C)), code = f.U32(d + 0x54);
        if (type > 1)
        {
            report.Fatal("TPF-Type", entry + 9, $"{label} has the texture type {type}. {report.Game.Name} only creates types 0 and 1.");
            return;
        }
        if (width == 0 || height == 0)
        {
            report.Fatal("TPF-Size", d + 0xC, $"{label} is {width} x {height} pixels. The game cannot create it.");
            return;
        }
        var lettered = (f.U32(d + 0x50) & 4) != 0;
        if (lettered && code == Dx10)
        {
            report.Fatal("TPF-Format", d + 0x54, $"{label} is a DDS file of the newer kind (DX10 header), as BC7 textures are. {report.Game.Name} uses Direct3D 9, which cannot read it. Save it as DXT1, DXT5 or uncompressed instead.");
            return;
        }
        var format = Format(f, d, false);

        var cube = (f.U32(d + 0x70) & 0x200) != 0;
        if (type == 0 && cube)
            report.Wrong("TPF-Cube", entry + 9, $"{label} is a cubemap, but the texture pack lists it as a flat texture. Shaders that expect a cubemap cannot use it.");
        else if (type == 1 && !cube)
            report.Fatal("TPF-Cube", entry + 9, $"{label} is listed as a cubemap, but its DDS file is not one. The game cannot create it.");

        var (blockBytes, blockWidth, blockHeight) = Block(format);
        if (blockBytes == 0) return;                                     // D3DX knows more formats than are listed here
        double total = 0;
        for (var m = 0; m < Math.Min(mips, 32); m++)
        {
            long w = Math.Max(1, width >> m), h = Math.Max(1, height >> m);
            total += (double)((w + blockWidth - 1) / blockWidth) * ((h + blockHeight - 1) / blockHeight) * blockBytes;
        }
        total = 0x80 + total * (cube ? 6 : 1);
        if (total > size)
            report.Fatal("TPF-Pixels", d, $"{label} needs {total:0} bytes for its size, format and mip levels, but only has {size}. The game cannot create it.");
    }

    /// <summary>Formats that store pixels alike, whatever they are used for</summary>
    private static string Family(uint format) => format switch
    {
        70 or 71 or 72 => "BC1 (DXT1)",
        73 or 74 or 75 => "BC2 (DXT3)",
        76 or 77 or 78 => "BC3 (DXT5)",
        79 or 80 or 81 => "BC4",
        82 or 83 or 84 => "BC5",
        94 or 95 or 96 => "BC6H",
        97 or 98 or 99 => "BC7",
        >= 27 and <= 32 => "RGBA colour",
        87 or 90 or 91 => "BGRA colour",
        88 or 92 or 93 => "BGRX colour",
        61 or 65 => "8-bit values",
        _ => $"DXGI format {format}",
    };

    private static void CheckDds(GameFile f, GameReadReport report, string label, byte type, long entry, long d, long size)
    {
        var dx10 = (f.U32(d + 0x50) & 4) != 0 && f.U32(d + 0x54) == Dx10;
        if (dx10) f.Span(d + 0x80, 0x14);
        long header = dx10 ? 0x94 : 0x80;
        uint height = f.U32(d + 0xC), width = f.U32(d + 0x10), depth = f.U32(d + 0x18), mips = Math.Max(1, f.U32(d + 0x1C)), caps2 = f.U32(d + 0x70);
        var format = Format(f, d, dx10);
        var (blockBytes, blockWidth, blockHeight) = Block(format);
        if (blockBytes == 0)                                             // 141E978FD: error 8
        {
            var fourCc = f.U32(d + 0x54);
            report.Fatal("TPF-Format", d + (dx10 ? 0x80 : 0x4C), dx10
                ? $"{label} uses DXGI format {f.U32(d + 0x80)}, which the game does not know. The texture is not created."
                : $"{label} uses a pixel format the game does not know (code 0x{fourCc:X}, {f.U32(d + 0x58)} bits). The texture is not created.");
            return;
        }
        if (width == 0 || height == 0)
        {
            report.Fatal("TPF-Size", d + 0xC, $"{label} is {width} x {height} pixels. The game cannot create it.");
            return;
        }

        var volume = dx10 ? f.U32(d + 0x84) == 4 : (caps2 & 0x200000) != 0;    // 141E9C3E0
        var layers = (caps2 & 0x200) != 0 ? 6 : dx10 ? f.U32(d + 0x8C) : 1;    // 141E9BCF0
        if (type > 3)                                                    // 141A03BC3
            report.Fatal("TPF-Type", entry + 9, $"{label} has the texture type {type}. The game only creates types 0 to 3.");
        else if (type == 2 != volume)                                    // 141E977E3, 141E97BD0
            report.Wrong("TPF-Type", entry + 9, volume ? $"{label} is a 3D texture, but the texture pack does not say so (type {type}). The game only loads its first slice."
                : $"{label} is listed as a 3D texture, but its DDS file is not one.");
        else if (type == 1 && (layers == 0 || layers % 6 != 0))          // 141E979AA sets the cube flag
            report.Fatal("TPF-Cube", entry + 9, $"{label} is listed as a cubemap, but its DDS file has {layers} image(s) instead of 6. The game cannot create it.");
        else if (type == 0 && (caps2 & 0x200) != 0)
            report.Wrong("TPF-Cube", entry + 9, $"{label} is a cubemap, but the texture pack lists it as a flat texture. Shaders that expect a cubemap cannot use it.");
        if (layers == 0)
            report.Fatal("TPF-Layers", d + 0x8C, $"{label} says it has 0 images (DX10 array size). The game cannot create it.");

        var largest = Math.Max(Math.Max(width, height), volume ? depth : 1);
        if (mips > 32 - System.Numerics.BitOperations.LeadingZeroCount(largest))
        {
            report.Fatal("TPF-Mips", d + 0x1C, $"{label} says it has {mips} mip levels, more than a {width} x {height} texture can have. It cannot be created.");
            return;
        }

        // 141E9BE60, without checking against the size in the texture pack
        double total = 0;
        for (var m = 0; m < mips; m++)
        {
            long w = Math.Max(1, width >> m), h = Math.Max(1, height >> m), z = volume ? Math.Max(1, depth >> m) : 1;
            total += (double)((w + blockWidth - 1) / blockWidth) * ((h + blockHeight - 1) / blockHeight) * blockBytes * z;
        }
        total = header + total * layers;
        if (total > f.Length - d)
            report.Fatal("TPF-Pixels", d, $"{label} needs {total:0} bytes for its size, format and mip levels, but the texture pack ends before that. The game reads past the end.");
        else if (total > size)
            report.Wrong("TPF-Pixels", d, $"{label} needs {(long)total} bytes for its size, format and mip levels, but only has {size}. The game shows data of the next texture in its smallest levels.");
    }

    /// <summary>DXGI format number, or 0 (141E9B420)</summary>
    private static uint Format(GameFile f, long d, bool dx10)
    {
        if (dx10) return f.U32(d + 0x80) is var x && x <= 99 ? x : 0;    // 141E9B8E0
        uint flags = f.U32(d + 0x50), code = f.U32(d + 0x54), bits = f.U32(d + 0x58);
        var masks = (f.U32(d + 0x5C), f.U32(d + 0x60), f.U32(d + 0x64), f.U32(d + 0x68));
        if ((flags & 0x40) != 0)
            return (bits, masks) switch
            {
                (32, (0xFF, 0xFF00, 0xFF0000, 0xFF000000 or 0)) => 28,
                (32, (0xFF0000, 0xFF00, 0xFF, 0)) => 88,
                (32, (0xFF0000, 0xFF00, 0xFF, 0xFF000000)) => 87,
                (32, (0x3FF, 0xFFC00, 0x3FF00000, 0xC0000000)) => 24,
                (32, (0xFFFF, 0xFFFF0000, 0, 0)) => 35,
                (32, (0xFFFFFFFF, 0, 0, 0)) => 41,
                (16, (0xF800, 0x7E0, 0x1F, 0)) => 85,
                (16, (0x7C00, 0x3E0, 0x1F, 0x8000 or 0)) => 86,
                _ => 0,
            };
        if ((flags & 0x20000) != 0)
            return (bits, masks) switch { (8, (0xFF, 0, 0, 0)) => 61, (16, (0xFFFF, 0, 0, 0)) => 56, (16, (0xFF, 0, 0, 0xFF00)) => 49, _ => 0 };
        if ((flags & 0x80000) != 0) return bits == 16 && masks == (0xFF, 0xFF00, 0, 0) ? 51u : 0;
        if ((flags & 2) != 0) return bits == 8 ? 65u : 0;
        if ((flags & 4) == 0) return 0;
        return code switch
        {
            0x31545844 => 71, 0x33545844 => 74, 0x35545844 => 77,        // DXT1, DXT3, DXT5
            0x31495441 or 0x55344342 => 80, 0x53344342 => 81,            // ATI1, BC4U, BC4S
            0x32495441 => 83, 0x53354342 => 84,                          // ATI2, BC5S (BC5U is not known)
            0x47424752 => 68, 0x42475247 => 69,                          // RGBG, GRGB
            36 => 11, 110 => 13, 111 => 54, 112 => 34, 113 => 10, 114 => 41, 115 => 16, 116 => 2,
            _ => 0,
        };
    }

    /// <summary>Bytes in a block, and pixels across and down (141E98FD0, 141E990B0, 141E99180)</summary>
    private static (int Bytes, int Width, int Height) Block(uint format) => format switch
    {
        0 or > 99 => (0, 0, 0),
        <= 4 => (16, 1, 1),
        <= 8 => (12, 1, 1),
        <= 22 => (8, 1, 1),
        <= 47 => (4, 1, 1),
        <= 59 => (2, 1, 1),
        <= 65 => (1, 1, 1),
        66 => (8, 8, 1),
        67 => (4, 1, 1),
        68 or 69 => (4, 2, 1),
        <= 72 or (>= 79 and <= 81) => (8, 4, 4),
        <= 84 or >= 94 => (16, 4, 4),
        85 or 86 => (2, 1, 1),
        _ => (4, 1, 1),
    };
}
