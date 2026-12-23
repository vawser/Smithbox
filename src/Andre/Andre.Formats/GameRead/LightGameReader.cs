#nullable enable

namespace Andre.Formats.GameRead;

/// <summary>
/// The light files of maps as the games read them: lights (BTL), light atlases (BTAB) and light probes (BTPB). The games turn the offsets
/// into pointers without a check, then go through the records.
/// Lights: ER 1419F8E20 (the version decides the size of a record), 141A29690 (makes the lights); DS3 140003EE0, 140018490; DS2 140403680, 1403C5390.
/// Atlases: DS3 140001000, DS2 140402F40. Probes: DS3 140003FB0, DS2 140404500.
/// Evidence: Claude/Documentation/File Read Rules (ER)/11. Lights (BTL, BTAB and BTPB).md
/// </summary>
public sealed class LightGameReader : IGameFileReader
{
    private const int Header = 0x3C;

    public bool Handles(string name, GameFile f) => Is(name, ".btl") || Is(name, ".btab") || Is(name, ".btpb");

    private static bool Is(string name, string extension) => name.EndsWith(extension, StringComparison.OrdinalIgnoreCase);

    public void Check(string name, GameFile f, GameReadReport r)
    {
        if (r.Game.Lights is not { } own) return;

        if (!f.Has(0, Header))
            r.Fatal("BTL-Format", 0, "The file is too short to be a light file of this game. The game doesn't check this and will likely crash.");
        else if (Is(name, ".btl"))
            Lights(f, r, own);
        else if (own.Atlases)
        {
            if (Is(name, ".btab")) Atlas(f, r, own);
            else Probes(f, r, own);
        }
    }

    private static (uint Kind, uint Version) VersionOf(GameFile f) => (f.U32(0), f.U32(4));

    /// <summary>The records follow the names, whose length is in the header. Returns where they start.</summary>
    private static long? Records(GameFile f, GameReadReport r, string rule, string what, int size)
    {
        var start = Header + (long)f.U32(0xC);
        var count = f.U32(8);

        if (!f.Has(start, count * (long)size))
        {
            r.Fatal(rule, 8, $"The file should hold {count} {what} of {size} bytes each, but it is shorter. The game doesn't check this and will likely crash.");
            return null;
        }

        // The game ignores it, and goes by the version
        if (f.U32(0x14) is var own && own != size)
        {
            r.Fatal(rule, 0x14, $"The {what} take {own} bytes each, but the game reads them as {size} bytes because of the file's version. It would read nonsense, and likely crash.");
            return null;
        }

        return start;
    }

    private static bool NameAt(GameFile f, long offset)
    {
        for (var at = Header + offset; offset >= 0 && f.Has(at, 2); at += 2)
            if (f.U16(at) == 0) return true;

        return false;
    }

    private static void Lights(GameFile f, GameReadReport r, LightRules own)
    {
        var version = VersionOf(f);

        if (own.Wide ? version.Kind > 2 : version.CompareTo((1, 2)) < 0 || version.Kind > 2)
        {
            r.Fatal("BTL-Version", 0, $"The file has version {version.Kind}.{version.Version}, which the game doesn't take. It would refuse the file or read nonsense, and no light of it would show.");
            return;
        }

        if (f.U8(0x18) != 0 && own.Wide)
        {
            r.Fatal("BTL-Format", 0x18, "The file is marked as already loaded, so the game would take its offsets for pointers and crash.");
            return;
        }

        var size = !own.Wide ? 0xC0 : version.CompareTo((2, 1)) < 0 ? 0x88
            : version.CompareTo((2, 8)) < 0 || own.Newest < 8 ? 0xC8 : version.CompareTo((2, 0xD)) < 0 ? 0xD8 : version == (2, 0xF) ? 0xF0 : 0xE8;

        if (Records(f, r, "BTL-Data", "lights", size) is not { } start) return;

        if (version.CompareTo((2, own.Newest)) > 0)
            r.Notice("BTL-Version", 4, $"The file has version {version.Version}, from a newer game. The newest this game knows is {own.Newest}, and it reads the lights as if they had that one.");

        for (var i = 0L; i < f.U32(8); i++)
        {
            var at = start + i * size;

            if (!NameAt(f, own.Wide ? f.I64(at + 0x10) : f.U32(at + 0x10)))
            {
                r.Fatal("BTL-Data", at + 0x10, $"The name of light {i} is not in the file. The game doesn't check this and will likely crash.");
                continue;
            }

            var type = f.U32(at + (own.Wide ? 0x18 : 0x14));

            if (type > 1)
            {
                var why = $"Light {i} has type {type}{(type == 2 ? " (directional)" : "")}, and the game only makes point and spot lights from this file. It won't show.";

                if (type == 2 && own.HasDirectional) r.Notice("BTL-Type", at, why);
                else r.Wrong("BTL-Type", at, why);
            }

            if (size <= 0x88 || !own.Wide || f.U8(at + 0xA8) == 0) continue;

            // ER 141A47740 reads the name without a look at whether there is one
            if (f.I64(at + 0xB0) is var texture && texture == 0 && type == 1)
                r.Fatal("BTL-Texture", at + 0xA8, $"Light {i} is set to project a texture, but has no texture name. The game will crash. Set a name, or turn the projection off.");
            else if (texture != 0 && !NameAt(f, texture))
                r.Fatal("BTL-Data", at + 0xB0, $"The texture name of light {i} is not in the file. The game doesn't check this and will likely crash.");
        }
    }

    private static void Atlas(GameFile f, GameReadReport r, LightRules own)
    {
        if (VersionOf(f) != (1, 0))
        {
            r.Fatal("BTAB-Version", 0, $"The file has version {f.U32(0)}.{f.U32(4)}, but the game only takes 1.0. It would refuse the file, and the map would be lit wrong.");
            return;
        }

        var size = own.Wide ? 0x28 : 0x1C;
        if (Records(f, r, "BTAB-Data", "entries", size) is not { } start) return;

        for (var i = 0L; i < f.U32(8); i++)
        {
            var at = start + i * size;
            var (part, material) = own.Wide ? (f.I64(at), f.I64(at + 8)) : (f.U32(at), f.U32(at + 4));

            if (!NameAt(f, part) || !NameAt(f, material))
                r.Fatal("BTAB-Data", at, $"The part or material name of entry {i} is not in the file. The game doesn't check this and will likely crash.");
        }
    }

    private static void Probes(GameFile f, GameReadReport r, LightRules own)
    {
        var version = VersionOf(f);

        if (!own.Wide && version.CompareTo((1, 2)) < 0)
        {
            r.Fatal("BTPB-Version", 0, $"The file has version {version.Kind}.{version.Version}, which the game refuses. The light probes of the map would be missing.");
            return;
        }

        var size = !own.Wide ? 0x40 : version.CompareTo((3, 0)) < 0 ? 0x48 : 0x98;
        var probe = own.Wide ? 0x48 : 0x1C;
        if (Records(f, r, "BTPB-Data", "probe groups", size) is not { } start) return;

        if (f.U32(0x18) != probe)
        {
            r.Fatal("BTPB-Data", 0x18, $"The light probes take {f.U32(0x18)} bytes each, but the game reads them as {probe} bytes. It would read nonsense, and likely crash.");
            return;
        }

        for (var i = 0L; i < f.U32(8); i++)
        {
            var at = start + i * size;
            var offsets = own.Wide ? (Kind: 8, Count: 0xC, Probes: 0x40) : (Kind: 4, Count: 8, Probes: 0x3C);

            if (f.I32(at + offsets.Kind) == 1 && !NameAt(f, own.Wide ? f.I64(at) : f.U32(at)))
                r.Fatal("BTPB-Data", at, $"The name of probe group {i} is not in the file. The game doesn't check this and will likely crash.");

            var count = f.I32(at + offsets.Count);
            var probes = own.Wide ? f.I64(at + offsets.Probes) : f.U32(at + offsets.Probes);

            if (count > 0 && !(probes >= 0 && f.Has(Header + probes, count * (long)probe)))
                r.Fatal("BTPB-Data", at + offsets.Count, $"The {count} probes of group {i} don't fit in the file. The game doesn't check this and will likely crash.");
        }
    }
}

/// <summary>What a game's readers of light files take</summary>
/// <param name="Newest">The newest version of lights the game tells apart</param>
/// <param name="Wide">Whether offsets take 8 bytes</param>
/// <param name="Atlases">Whether the game's maps have atlases and probes</param>
/// <param name="HasDirectional">Whether the game's own files hold directional lights, which it skips</param>
public sealed record LightRules(uint Newest, bool Wide = true, bool Atlases = false, bool HasDirectional = false);
