#nullable enable

namespace Andre.Formats.GameRead;

/// <summary>
/// Graphics settings (GPARAM) as the games read them. Elden Ring: 140B60770 (copies the file), 141A52390 (reads it when it is
/// first used), the reader's methods at 143052448, 141C10460 (fills in the settings).
/// Whether a group or field is one the game knows is not checked: it skips the others.
/// Evidence: Claude/Documentation/File Read Rules (ER)/8. Graphics Settings (GPARAM).md
/// </summary>
public sealed class GparamGameReader : IGameFileReader
{
    // Bytes the game steps for each value, by type (ER 141C112C8). It has no use for type 16
    private static readonly int[] Sizes = [0, 1, 2, 4, 8, 1, 2, 4, 8, 4, 8, 1, 16, 16, 16, 4];

    public bool Handles(string name, GameFile f) => name.EndsWith(".gparam", StringComparison.OrdinalIgnoreCase) || name.EndsWith(".fltparam", StringComparison.OrdinalIgnoreCase);

    public void Check(string name, GameFile f, GameReadReport r)
    {
        if (r.Game.GparamVersions == null)
            return;

        // Dark Souls II has the same with narrow text and no lists of IDs (DS2S 1404C33A0)
        var first = r.Game.GparamVersions[0] == 2;

        if (!f.Has(0, 0x50) || (first ? f.U32(0) != 0x746C6966 : f.I64(0) != 0x0074006C00690066))      // "filt"
        {
            r.Wrong("GPARAM-Format", 0, "This is not a graphics settings file of this game. The game would use none of it, and take its default settings.");
            return;
        }

        var version = f.I32(first ? 4 : 8);

        if (!r.Game.GparamVersions.Contains(version))
        {
            if (first)
                r.Wrong("GPARAM-Version", 4, $"The file has format version {version}, but {r.Game.Name} only uses {r.Game.GparamVersions[0]}. The game would use none of it, and take its default settings.");
            else
                r.Fatal("GPARAM-Version", 8, $"The file has format version {version}, but {r.Game.Name} uses {string.Join(" or ", r.Game.GparamVersions)}. The game doesn't check this. It would read the file wrong, and may crash.");
            return;
        }

        long A(int header) => f.U32(first ? header - 4 : header);
        var groups = (int)A(0x10);

        if (groups < 0 || !f.Has(A(0x18), groups * 4L))
        {
            r.Fatal("GPARAM-Data", 0x10, $"The file says it has {groups} groups, but they do not fit in it.");
            return;
        }

        var idSize = version >= 4 ? 8 : 4;                          // The ID, and from version 4 a time of day
        var names = new HashSet<string>();
        var blocks = new List<(long At, long End, string Name, int Count, int Size)>();
        var lists = r.Game.GparamIdLists != null ? ReadLists(f, r, version, groups) : null;

        for (var g = 0; g < groups; g++)
        {
            var group = A(0x1C) + f.U32(A(0x18) + g * 4L);

            if (!f.Has(group, 8) || Text(f, group + 8, first) is not { } key)
            {
                r.Fatal("GPARAM-Data", group, $"Group {g} is outside the file. The game doesn't check this and will likely crash.");
                continue;
            }

            if (!names.Add(key))
                r.Wrong("GPARAM-SharedGroup", group, $"The file has the group {key} twice. The game only uses the first.");

            var fields = f.I32(group);
            var table = A(0x20) + f.U32(group + 4);

            if (fields < 0 || !f.Has(table, fields * 4L))
            {
                r.Fatal("GPARAM-Data", group, $"The group {key} says it has {fields} fields, but they do not fit in the file.");
                continue;
            }

            // A value counts only if its ID is in the group's list (ER 141C10460)
            HashSet<int>? list = null;
            lists?.TryGetValue(g, out list);
            var unlisted = new SortedSet<int>();

            for (var i = 0; i < fields; i++)
            {
                var field = A(0x24) + f.U32(table + i * 4L);

                if (!f.Has(field, 12) || Text(f, field + 12, first) is not { } fieldKey)
                {
                    r.Fatal("GPARAM-Data", field, $"Field {i} of the group {key} is outside the file. The game doesn't check this and will likely crash.");
                    continue;
                }

                var type = f.U8(field + (version >= 6 ? 10 : 8));
                var count = version >= 6 ? f.U16(field + 8) : f.U8(field + 9);
                var values = A(0x28) + f.U32(field);
                var ids = A(0x2C) + f.U32(field + 4);

                if (type == 0 || type >= Sizes.Length)
                {
                    r.Wrong("GPARAM-Type", field, $"The field {fieldKey} has type {type}, which the game doesn't know. It would leave out its values.");
                    continue;
                }

                if (!f.Has(values, (long)count * Sizes[type]) || !f.Has(ids, (long)count * idSize))
                {
                    r.Fatal("GPARAM-Data", field, $"The {count} values of the field {fieldKey} do not fit in the file. The game doesn't check this and will likely crash.");
                    continue;
                }

                blocks.Add((values, values + (long)count * Sizes[type], fieldKey, count, Sizes[type]));

                var seen = new HashSet<long>();

                for (var v = 0; v < count; v++)
                {
                    var at = ids + (long)v * idSize;
                    var id = f.I32(at);

                    if (lists != null && list?.Contains(id) != true)
                        unlisted.Add(id);

                    if (!first && !seen.Add(idSize == 8 ? f.I64(at) : id))
                        r.Notice("GPARAM-SharedId", at, $"The field {fieldKey} has two values with the ID {id}" + (idSize == 8 ? $" at the time {f.F32(at + 4)}" : "") + ".");
                }
            }

            foreach (var id in unlisted)
                r.Add("GPARAM-IdList", r.Game.GparamIdLists!.Value, group, $"The group {key} has values for the ID {id}, but the group's list of IDs doesn't have it. The game would use its default settings in place of these values.");
        }

        // Before version 6 the count is one byte, so 256 values are written as none
        blocks.Sort((a, b) => a.At.CompareTo(b.At));

        for (var i = 0; i < blocks.Count; i++)
        {
            var (_, end, field, count, size) = blocks[i];
            var next = i + 1 < blocks.Count ? blocks[i + 1].At : A(0x2C);

            if (version < 6 && next - end >= 256L * size && next <= f.Length)
                r.Wrong("GPARAM-Count", end, $"The field {field} has more than 255 values, which this version of the format can't count. The game would only use {count} of them.");
        }
    }

    /// <summary>The IDs each group has values for, and the table of what each ID is mixed from</summary>
    private static Dictionary<int, HashSet<int>> ReadLists(GameFile f, GameReadReport r, int version, int groups)
    {
        var lists = new Dictionary<int, HashSet<int>>();
        var size = version >= 5 ? 16 : 12;
        var (count, at) = (f.I32(0x34), (long)f.U32(0x38));
        var at0 = at;

        if (count < 0 || !f.Has(at, (long)count * size))
        {
            r.Fatal("GPARAM-Data", 0x34, $"The file says it has {count} lists of IDs, but they do not fit in it.");
            return lists;
        }

        for (var i = 0; i < count; i++, at += size)
        {
            var (group, n, ids) = (f.I32(at), f.I32(at + 4), f.U32(0x3C) + (long)f.U32(at + 8));

            if (n < 0 || !f.Has(ids, n * 4L))
                r.Fatal("GPARAM-Data", at, $"The list of IDs of group {group} is outside the file. The game doesn't check this and will likely crash.");
            else
                lists.TryAdd(group, [.. Enumerable.Range(0, n).Select(x => f.I32(ids + x * 4L))]);      // The first is used
        }

        var (rows, table) = (f.I32(0x14), (long)f.U32(0x30));
        var needed = rows == 0 ? 0 : (rows - 1L) * (groups + 1) + (groups + 1L) * 4;        // The game steps bytes, but reads 4 for each (ER 141C1F7D0)

        if (rows < 0 || !f.Has(table, needed) || table + needed > at0)
            r.Wrong("GPARAM-IdTable", 0x14, $"The table of IDs doesn't fit the number of groups ({groups}). The game would read it wrong.");

        return lists;
    }

    private static string? Text(GameFile f, long at, bool narrow)
    {
        for (var end = at; f.Has(end, narrow ? 1 : 2); end += narrow ? 1 : 2)
            if (narrow ? f.U8(end) == 0 : f.U16(end) == 0)
                return narrow ? System.Text.Encoding.Latin1.GetString(f.Data.Span[(int)at..(int)end]) : f.Utf16(at);

        return null;
    }
}
