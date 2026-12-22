#nullable enable

using System.Text;

namespace Andre.Formats.GameRead;

/// <summary>
/// A material definition. Addresses are Dark Souls III's; Dark Souls Remastered, Dark Souls II and Sekiro have the same library.
/// 141934C80 reads the whole tree of chunks, and drops the file when a read comes up short. Nothing else is checked: neither the
/// lengths of the chunks nor the marker bytes after each value.
/// </summary>
public sealed class MtdGameReader : IGameFileReader
{
    private const uint Mtd = 0x2044544D;
    // The names of the types, with the case (14193AED0), and per type what its values are stored as and how many it needs
    private static readonly string[] Types = ["bool", "bool2", "bool3", "bool4", "int", "int2", "int3", "int4", "float", "float2", "float3", "float4"];
    private static readonly string[] Kinds = ["on/off values", "whole numbers", "decimal numbers"];

    public bool Handles(string name, GameFile file) =>
        file.Has(0x2C, 4) && file.U32(0x2C) == Mtd && file.U32(0) == 0 || name.EndsWith(".mtd", StringComparison.OrdinalIgnoreCase);

    public void Check(string name, GameFile file, GameReadReport report)
    {
        if (!report.Game.ReadsMtd) return;                               // Later games ship the files, but have no code for them

        try
        {
            new Walk(file, report).File();
        }
        catch (GameReadOutOfBoundsException e)
        {
            report.Fatal("MTD-Short", e.Offset, "The material file ends too early, or a count or text length in it is wrong. The game drops the file, and the material has no shader.");
        }
        catch (ChunkException e)
        {
            // 141938510 creates what the file names, and 141934E50 then uses it as what belongs there
            report.Fatal("MTD-Chunk", e.Offset, $"Part 0x{e.Found:X} is where part 0x{e.Wanted:X} belongs. The game reads the one as the other, which gives garbage or a crash.");
        }
    }

    private sealed class ChunkException(long offset, uint found, uint wanted) : Exception
    {
        public long Offset { get; } = offset;
        public uint Found { get; } = found;
        public uint Wanted { get; } = wanted;
    }

    private sealed class Walk(GameFile f, GameReadReport report)
    {
        private long at;

        private uint Number()
        {
            at = at + 3 & ~3L;                                           // 141936400
            at += 4;
            return f.U32(at - 4);
        }

        // The byte that names the kind of the next value. Only looked at for values the game doesn't know
        private void Marker() { f.U8(at); at++; }

        private string Text()
        {
            var length = Number();
            var text = Encoding.Latin1.GetString(f.Span(at, length));    // Only compared with ASCII names
            at += length;
            Marker();
            return text;
        }

        /// <summary>The start of a chunk: byte order, length (never used), what it is, and how many values follow (14193CB90)</summary>
        private (uint Id, uint Values) Chunk(params uint[] wanted)
        {
            var start = at + 3 & ~3L;
            var order = Number();
            if ((order & 1) != 0)
                throw new ChunkException(start, order, 0);               // Read as big endian, as on consoles
            Number();
            var id = Number();
            var values = Number();
            if (!wanted.Contains(id))
                throw new ChunkException(start + 8, id, wanted[0]);
            Marker();
            return (id, values);
        }

        public void File()
        {
            Chunk(0);
            Chunk(1);
            Text(); Number(); Marker();                                  // "MTD ", 1000
            Chunk(2);
            var shaderAt = at + 3 & ~3L;
            var shader = Text();
            var file = shader[(shader.LastIndexOfAny(['\\', '/']) + 1)..];
            if (file.Length == 0 || file[0] == '.')                      // 14002DD60 looks the shader up by this name
                report.Fatal("MTD-Shader", shaderAt, "The material has no shader name. The game cannot build the material without one.");
            Text();

            var sets = Number();
            if (sets == 0)                                               // 141934820
                report.Wrong("MTD-NoValues", at - 4, "The material has no list of parameters and textures. The game uses none.");
            for (var s = 0; s < sets; s++)
            {
                Chunk(3);
                Number(); Marker();
                var seen = new HashSet<string>(StringComparer.Ordinal);
                var count = Number();
                for (var i = 0; i < count; i++) Param(seen, i);
                Marker();
                count = Number();
                for (var i = 0; i < count; i++) Texture(i);
                Marker();
                Number();
            }
        }

        private void Param(HashSet<string> seen, int index)
        {
            var start = at + 3 & ~3L;
            Chunk(4);
            var name = Text();
            var label = name.Length > 0 ? name : $"Parameter {index}";
            if (!seen.Add(name))                                         // 141934510 stops at the first
                report.Wrong("MTD-Duplicate", start, $"{label} is in the material more than once. Where the game looks it up by name, it only finds the first.");
            var typeAt = at + 3 & ~3L;
            var typeName = Text();
            var type = Array.IndexOf(Types, typeName);
            if (type < 0)
                report.Wrong("MTD-ParamType", typeAt, $"{label} has the unknown type \"{typeName}\". The game gets no value for it.");

            var lists = Number();
            if (lists == 0)                                              // 141934E50 returns without a value
                report.Wrong("MTD-NoValue", at - 4, $"{label} has no value.");
            for (var l = 0; l < lists; l++)
            {
                var valueAt = at + 3 & ~3L;
                var kind = (int)Chunk(0x1000, 0x1001, 0x1002).Id - 0x1000;
                var count = Number();
                var first = at;
                f.Span(at, kind == 0 ? count : count * 4L);
                at += kind == 0 ? count : count * 4L;
                if (l > 0 || type < 0) continue;                         // Only the first is used

                if (kind != type / 4)                                    // A float list read as numbers, or read past its end as bytes
                    report.Fatal("MTD-ValueKind", valueAt, $"{label} has the type {typeName}, but its value is stored as {Kinds[kind]}. The game reads one as the other.");
                else if (count < type % 4 + 1)
                    report.Wrong("MTD-ValueCount", first - 4, $"{label} has the type {typeName}, but only {count} values. The game uses whatever is in memory for the rest.");
                else if (name == "g_BlendMode" && type == 4 && f.I32(first) is var mode && !report.Game.MtdBlendModes.Contains(mode))
                    report.Notice("MTD-BlendMode", first, $"g_BlendMode is {mode}. None of {report.Game.Name}'s own materials use that mode.");
            }
            Marker();
            Number();
        }

        private void Texture(int index)
        {
            var start = at + 3 & ~3L;
            var values = Chunk(0x2000).Values;
            var name = Text();
            if (name.Length == 0)
                report.Wrong("MTD-TextureName", start, $"Texture {index} has no name, so nothing in the shader uses it.");
            Number(); Marker();
            Number();
            if (values < 4) return;                                      // Sekiro adds a path and a list of numbers
            Marker();
            Text();
            var count = Number();
            f.Span(at, count * 4L);
            at += count * 4L;
        }
    }
}
