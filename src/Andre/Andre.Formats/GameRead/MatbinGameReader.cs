#nullable enable

namespace Andre.Formats.GameRead;

/// <summary>
/// A material binder file. 140B76580 checks the start, 141B80A20 copies the file and turns every offset into a pointer
/// without checking it, and 141A18460 builds the material from it.
/// </summary>
public sealed class MatbinGameReader : IGameFileReader
{
    private const uint Mab = 0x0042414D;
    // Values each type takes, and their size: 1 to 4 on/off bytes, 1 to 4 integers, 1 to 5 floats (141C4AE60)
    private static readonly byte[] TypeSizes = [1, 2, 3, 4, 4, 8, 12, 16, 4, 8, 12, 16, 20];

    public bool Handles(string name, GameFile file) => file.Length >= 4 && file.U32(0) == Mab || name.EndsWith(".matbin", StringComparison.OrdinalIgnoreCase);

    public void Check(string name, GameFile file, GameReadReport report)
    {
        if (file.Length < 0x38 || file.U32(0) != Mab)                    // 140B76580
        {
            report.Fatal("MATBIN-Magic", 0, "This is not a MATBIN file. The game refuses it, and the material is missing.");
            return;
        }
        var version = file.U32(4);
        string Text(long at) => version >= 2 ? file.Utf16(at) : file.Ascii(at);   // 141B806D0
        if (version < 2)
            report.Notice("MATBIN-Version", 4, $"The version is {version}. The game then reads all names as single-byte text. {report.Game.Name}'s own files have version 2.");

        long paramCount = file.U32(0x1C), samplerCount = file.U32(0x20), samplers = 0x38 + paramCount * 0x28, end = samplers + samplerCount * 0x30;
        if (!file.Has(0x38, end - 0x38))                                 // 141B80AB0 writes into every row
        {
            report.Fatal("MATBIN-Counts", 0x1C, $"The file says it has {paramCount} parameters and {samplerCount} textures, but they do not fit in it. The game writes past the end of its copy.");
            return;
        }

        // An offset below the end of the tables points at numbers, not at text or values
        bool Points(long field, string what)
        {
            var at = file.I64(field);
            if (at >= end && file.Has(at, 1)) return true;
            report.Fatal("MATBIN-Offset", field, $"The offset of {what} (0x{at:X}) does not point at the file's text or values. The game reads it anyway.");
            return false;
        }

        if (Points(8, "the shader name"))
        {
            // 141AF22D0 drops the folders and extension. 141C46800 needs a shader with that name, and the game ships those
            var path = Text(file.I64(8));
            var shader = path[(path.LastIndexOfAny(['\\', '/']) + 1)..];
            var dot = shader.LastIndexOf('.');
            if ((dot < 0 ? shader : shader[..dot]).Length == 0)
                report.Fatal("MATBIN-Shader", 8, "The material has no shader name. The game cannot build the material without one.");
        }

        for (var i = 0L; i < paramCount; i++)
        {
            var p = 0x38 + i * 0x28;
            var label = Points(p, $"the name of parameter {i}") ? Text(file.I64(p)) : $"Parameter {i}";
            var type = file.U8(p + 0x14);                                // 141B808F0 reads one byte
            if (type >= TypeSizes.Length)
                report.Wrong("MATBIN-ParamType", p + 0x14, $"{label} has the unknown type {type}. The game gets no value for it.");
            else if (Points(p + 8, $"the value of {label}") && !file.Has(file.I64(p + 8), TypeSizes[type]))
                report.Fatal("MATBIN-Offset", p + 8, $"The value of {label} runs past the end of the file.");
        }
        for (var i = 0L; i < samplerCount; i++)
        {
            var s = samplers + i * 0x30;
            var label = Points(s, $"the type of texture {i}") ? Text(file.I64(s)) : $"texture {i}";
            if (Points(s + 8, $"the path of {label}")) Text(file.I64(s + 8));
        }
    }
}
