#nullable enable

namespace Andre.Formats.GameRead;

/// <summary>
/// Effects (FFX) as the older games read them. Dark Souls Remastered takes FXR files of the first kind: 140536880, 140F60450 (makes a
/// copy with the offsets turned into pointers, and node types into classes by the table at 141CFCE40).
/// Dark Souls II takes a stream of objects: 140F11630 (header, class names), 140F11520 (skips what is left of an object),
/// 140F8B860 (parameter types). Only the 64-bit exe was read.
/// Evidence: Claude/Documentation/File Read Rules (ER)/10. Effects (FXR and FFX).md
/// </summary>
public sealed class FfxGameReader : IGameFileReader
{
    public bool Handles(string name, GameFile f) => name.EndsWith(".ffx", StringComparison.OrdinalIgnoreCase);

    public void Check(string name, GameFile f, GameReadReport r)
    {
        if (r.Game.Ffx == FfxKind.Nodes) Nodes(f, r);
        else if (r.Game.Ffx == FfxKind.Objects) new Objects(f, r).Run();
    }

    private const int NodeTypes = 141;

    private static void Nodes(GameFile f, GameReadReport r)
    {
        if (!f.Has(0, 0x20) || f.U32(0) != 0x00525846 || f.U8(0x1C) != 1 || f.U32(4) > 0x1FFFF)          // "FXR\0"
        {
            r.Fatal("FFX-Format", 0, "This is not an effect file of this game. The game would refuse it, and the effect wouldn't show.");
            return;
        }

        long first = f.I64(8), table = f.U32(0x10), pointers = f.U32(0x14), nodes = f.U32(0x18);

        // The game copies what is between the two
        if (first < 0x20 || first + 8 > table || !f.Has(table, (pointers + nodes) * 8))
        {
            r.Fatal("FFX-Data", 8, "The file is cut short, or its header is damaged. The game doesn't check this and will likely crash.");
            return;
        }

        for (var i = 1L; i < pointers; i++)                              // the first one is the header's own
        {
            var at = f.I64(table + i * 8);

            if (at < first || at + 8 > table)
            {
                r.Fatal("FFX-Data", table + i * 8, "The list of links has one outside the data. The game doesn't check this and will likely crash.");
                return;
            }

            if (f.I64(at) is var to && (to < first || to >= table))
            {
                r.Fatal("FFX-Data", at, $"A part of the effect is said to be at 0x{to:X}, which is outside the data. The game doesn't check this and will likely crash.");
                return;
            }
        }

        for (var i = 0L; i < nodes; i++)
        {
            var at = f.I64(table + (pointers + i) * 8);

            if (at < first || at + 8 > table)
            {
                r.Fatal("FFX-Data", table + (pointers + i) * 8, "The list of nodes has one outside the data. The game doesn't check this and will likely crash.");
                return;
            }

            if ((uint)f.I32(at) >= NodeTypes)
                r.Fatal("FFX-NodeType", at, $"A node has type {f.I32(at)}, but the game only has types 0 to {NodeTypes - 1}. The game doesn't check this and will crash.");
        }
    }

    private sealed class Objects(GameFile f, GameReadReport r)
    {
        private const string Library = "FXSerializable";
        private readonly List<string> classes = [];
        private bool broken;

        public void Run()
        {
            if (!f.Has(0, 0x17) || f.U32(0) != 0x45734C44)               // "DLsE"
            {
                r.Fatal("FFX-Format", 0, "This is not an effect file of this game. The game can't load it, and will likely crash.");
                return;
            }

            if (f.U16(5) != 3)
            {
                r.Fatal("FFX-Version", 5, $"The file has format version {f.U16(5)}, but the effects of this game have 3. The game can't load it, and will likely crash.");
                return;
            }

            long at = 0x17;

            for (var i = 0; i < f.U16(0x15); i++)
            {
                if (!f.Has(at, 4) || !f.Has(at + 4, f.U32(at)))
                {
                    Broken(at, "The list of class names is cut short.");
                    return;
                }

                classes.Add(System.Text.Encoding.ASCII.GetString(f.Span(at + 4, (int)f.U32(at))));
                at += 4 + f.U32(at);
            }

            Object(at, f.Length, Library + "Effect", 5, (body, end) =>
            {
                body += 28;                                              // the ID, and counts that are always the same
                if (Parameters(ref body, end) && Parameters(ref body, end) && Object(ref body, end, Library + "StateMap", 1, States))
                    Object(ref body, end, "FXResourceSet", 1, Resources);
            });
        }

        private void Broken(long at, string why)
        {
            if (!broken) r.Fatal("FFX-Data", at, $"{why} The game can't load the effect, and will likely crash.");
            broken = true;
        }

        private bool Object(long at, long end, string name, int version, Action<long, long> read) => Object(ref at, end, name, version, read);

        private bool Object(ref long at, long end, string name, int version, Action<long, long> read)
        {
            if (broken) return false;

            if (at + 10 > end)
            {
                Broken(at, $"The file ends, or the part around it, where there should be a {name}.");
                return false;
            }

            int index = f.U16(at);
            long length = f.U32(at + 6);

            if (index == 0 || index > classes.Count || classes[index - 1] != name)
            {
                Broken(at, $"There is {(index > 0 && index <= classes.Count ? "a " + classes[index - 1] : "nothing known")} where there should be a {name}.");
                return false;
            }

            if (length < 10 || at + length > end)
            {
                Broken(at + 6, $"A {name} says it takes {length} bytes, which doesn't fit.");
                return false;
            }

            if (f.I32(at + 2) != version)
                r.Wrong("FFX-ObjectVersion", at + 2, $"A {name} has version {f.I32(at + 2)}, but the game's own is {version}. The game may read it wrong.");

            read(at + 10, at + length);
            at += length;
            return !broken;
        }

        private long Count(ref long at, long end, int smallest)
        {
            if (!broken && at + 4 <= end && f.U32(at) is var n && at + 4 + (long)n * smallest <= end)
            {
                at += 4;
                return n;
            }

            Broken(at, "A list says it has more in it than fits.");
            return 0;
        }

        private bool Parameters(ref long at, long end) => Object(ref at, end, Library + "ParamList", 2, (body, stop) =>
        {
            var n = Count(ref body, stop, 10);
            for (body += 4; n > 0 && Object(ref body, stop, Library + "Param", 2, Parameter); n--) { }
        });

        private void Parameter(long at, long end)
        {
            if (at + 4 > end)
                Broken(at, "A parameter has no type.");
            else if (f.I32(at) is < 1 or > 95)                           // 140F8B860
                r.Fatal("FFX-ParameterType", at, $"A parameter has type {f.I32(at)}, but the game only has types 1 to 95. The game can't load the effect, and will likely crash.");
        }

        private void States(long at, long end)
        {
            var n = Count(ref at, end, 10);

            for (; n > 0 && Object(ref at, end, Library + "State", 1, (body, stop) =>
            {
                var actions = Count(ref body, stop, 10);
                var exits = Count(ref body, stop, 10);
                for (; actions > 0 && Object(ref body, stop, Library + "Action", 1, (x, to) => { x += 4; Parameters(ref x, to); }); actions--) { }
                for (; exits > 0 && Object(ref body, stop, Library + "Trigger", 1, (x, to) => Object(x + 4, to, Library + "Evaluatable<dl_int32>", 1, (_, _) => { })); exits--) { }
            }); n--) { }
        }

        private void Resources(long at, long end)
        {
            for (var i = 0; i < 5 && !broken; i++)
            {
                if (at + 6 > end || f.U16(at) is var c && (c == 0 || c > classes.Count || classes[c - 1] != "DLVector"))
                {
                    Broken(at, "One of the five resource lists is missing.");
                    return;
                }

                at += 2;
                var n = Count(ref at, end, 4);
                at += n * 4;
            }
        }
    }
}

public enum FfxKind
{
    None,
    /// <summary>A tree of nodes with a list of its offsets</summary>
    Nodes,
    /// <summary>A stream of objects with class names</summary>
    Objects,
}
