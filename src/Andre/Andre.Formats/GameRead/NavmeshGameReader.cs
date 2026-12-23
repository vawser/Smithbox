#nullable enable

namespace Andre.Formats.GameRead;

/// <summary>
/// The navigation files with sections: NVA (the navmeshes of a map), NVC (connections between maps) and AC6's NVVA and NVVE (flying).
/// The games copy the file and keep a pointer to each section. A section with a version they don't know is skipped without a word.
/// NVA: ER 140C8D940, NR 140DC6780, AC6 1414DBD90, SDT 1410AE8E0, DS3 140E1EBF0. NVC: ER 140C90D80, NR 140DCA380, AC6 1414DD8C0.
/// NVVA: AC6 1414D7580. NVVE: AC6 1414DAA30. Gates: ER 140C2F000. Connectors: ER 140C8DCC0, 140C8DEC0.
/// Evidence: Claude/Documentation/File Read Rules (ER)/12. Navmeshes (NVA, NVC, NGP, NVM, MCG and MCP).md
/// </summary>
public sealed class NavmeshGameReader : IGameFileReader
{
    private const int Navmeshes = 0, FaceData = 1, Connectors = 4, Edges = 5, Nodes = 6, Gates = 8;

    /// <summary>Places for gates in a navmesh, ER 140C2D0F1: 16 of 0x70 bytes, filled without a check of the number</summary>
    private const int MaxGates = 16;

    private readonly record struct Section(long At, long Count, uint Version);

    public bool Handles(string name, GameFile f) => Kind(name) is not null;

    private static string? Kind(string name) =>
        new[] { "NVA", "NVC", "NVVA", "NVVE" }.FirstOrDefault(x => name.EndsWith("." + x, StringComparison.OrdinalIgnoreCase));

    public void Check(string name, GameFile f, GameReadReport r)
    {
        if (r.Game.Nav is not { } own || Kind(name) is not { } kind) return;

        // The file's magic, the versions taken, the first section type not known, and the version of a section
        (string Magic, uint Min, uint Max, uint Types)? rules = kind switch
        {
            "NVA" => ("NVMA", own.MinVersion, own.MaxVersion, own.SectionTypes),
            "NVC" when own.MapConnections => ("NVMC", 1, 3, 5),
            "NVVA" when own.Flying => ("NVVA", 1, 1, 12),
            "NVVE" when own.Flying => ("NVVE", 2, 2, 2),
            _ => null
        };
        if (rules is not { } rule) return;

        if (!f.Has(0, 0x10) || !f.Span(0, 4).SequenceEqual(System.Text.Encoding.ASCII.GetBytes(rule.Magic)))
        {
            r.Fatal(kind + "-Format", 0, $"This is not a {kind} file. The game ignores it, so the map would have no navigation from it.");
            return;
        }
        if (f.U32(4) is var version && (version < rule.Min || version > rule.Max))
        {
            r.Fatal(kind + "-Version", 4, $"The file has version {version}, which this game doesn't take. It would ignore the file, and enemies would not find their way.");
            return;
        }

        var sections = own.FixedOrder && kind == "NVA" ? InOrder(f, r, own, version) : ByType(f, r, own, kind, rule.Types);
        if (sections is null || kind == "NVVE") return;

        if (kind != "NVC") Entries(f, r, own, sections, kind, version);
        // A connector's own records: NVC has the same three sections under 0 to 2
        Connections(f, r, sections, kind);
    }

    private static uint[] VersionsOf(string kind, uint type, NavRules own) => (kind, type) switch
    {
        ("NVA", Navmeshes) => own.NavmeshVersions,
        ("NVA", Gates) => own.GateVersions,
        ("NVVA", Navmeshes) => [3],
        ("NVVE", 0) => [2],
        _ => [1]
    };

    private static long SizeOf(string kind, uint type, uint version, NavRules own) => (kind, type) switch
    {
        ("NVVE", 0) or ("NVVE", 1) => 0x10,
        ("NVC", 0) => 0x20,
        ("NVC", 1) or ("NVC", 3) => 0x10,
        ("NVC", 2) => 8,
        ("NVC", _) or ("NVVE", _) => 0,
        (_, Navmeshes) => own.CompactNavmeshes && version == 4 ? 0x60 : 0x90,
        (_, FaceData) or (_, Nodes) => 8,
        (_, 2) => 0x210,
        (_, 3) => 0x80,
        (_, Connectors) or (_, 7) => 0x20,
        (_, Edges) or (_, 11) => 0x10,
        (_, Gates) => version == 2 ? 0x20 : 0x30,
        _ => 0
    };

    /// <summary>Whether the section fits. Neither its length nor its count is checked by the games.</summary>
    private static bool Fits(GameFile f, GameReadReport r, string kind, long header, long needed)
    {
        long length = f.U32(header + 8);
        if (f.Has(header + 0x10, length) && needed <= length) return true;

        r.Fatal(kind + "-Data", header, $"Section {f.U32(header)} says it has {f.U32(header + 0xC)} records in {length} bytes, which don't fit. The game doesn't check this and will likely crash.");
        return false;
    }

    private static Dictionary<uint, Section>? ByType(GameFile f, GameReadReport r, NavRules own, string kind, uint types)
    {
        var sections = new Dictionary<uint, Section>();
        var at = 0x10L;
        var stopped = false;

        for (var left = f.U32(0xC); left > 0; left--)
        {
            if (!f.Has(at, 0x10))
            {
                r.Fatal(kind + "-Data", 0xC, $"The file should have {left} more sections, but it ends. The game doesn't check this and will likely crash.");
                return null;
            }

            var (type, version, count) = (f.U32(at), f.U32(at + 4), f.U32(at + 0xC));
            var known = type < types && VersionsOf(kind, type, own).Contains(version);

            if (!Fits(f, r, kind, at, known ? count * SizeOf(kind, type, version, own) : 0)) return null;

            if (stopped)
            {
                if (type < types && count > 0 && SizeOf(kind, type, version, own) > 0)
                    r.Wrong(kind + "-Section", at, $"Section {type} comes after one of a kind this game doesn't know. The game stops reading there, so this section is lost.");
            }
            else if (type >= types)
                stopped = true;
            else if (known)
                sections[type] = new(at + 0x10, count, version);
            else if (count > 0)
                r.Wrong(kind + "-Section", at + 4, $"Section {type} has version {version}, which this game doesn't know. The game skips the section with its {count} records.");

            at += 0x10 + f.U32(at + 8);
        }

        return sections;
    }

    /// <summary>SDT and DS3 expect section 0, then 1, and so on. They don't look at the number of sections.</summary>
    private static Dictionary<uint, Section>? InOrder(GameFile f, GameReadReport r, NavRules own, uint version)
    {
        var sections = new Dictionary<uint, Section>();
        var at = 0x10L;

        for (var type = 0u; type < (version < 4 ? 8 : 9); type++)
        {
            if (!f.Has(at, 0x10))
            {
                r.Fatal("NVA-Data", at, $"The file ends where section {type} should be. The game doesn't check this and will likely crash.");
                return null;
            }

            var (found, present) = (f.U32(at + 4), f.U32(at));
            if (present != type || !VersionsOf("NVA", type, own).Contains(found))
            {
                // The step to the next section is then 0x10 bytes short, which only ends well at the last one
                r.Fatal("NVA-Section", at, $"The game expects section {type} here, but finds section {present} of version {found}. It would read the rest of the file wrong.");
                return null;
            }

            var count = f.U32(at + 0xC);
            if (!Fits(f, r, "NVA", at, count * SizeOf("NVA", type, found, own))) return null;

            sections[type] = new(at + 0x10, count, found);
            at += 0x10 + f.U32(at + 8);
        }

        return sections;
    }

    private static void Entries(GameFile f, GameReadReport r, NavRules own, Dictionary<uint, Section> sections, string kind, uint version)
    {
        var navmeshes = sections.GetValueOrDefault<uint, Section>(Navmeshes);
        var gates = sections.GetValueOrDefault<uint, Section>(Gates);
        var size = SizeOf(kind, Navmeshes, navmeshes.Version, own);
        var names = new HashSet<uint>();

        for (var i = 0L; i < navmeshes.Count; i++)
        {
            var at = navmeshes.At + i * size;
            var name = f.U32(at + 0x30);

            // ER 140C8D830 walks through all of them and takes the first
            if (!names.Add(name))
                r.Notice(kind + "-Name", at + 0x30, $"Two navmeshes have the name ID {name}. The game only finds the first by that ID.");

            // SDT 1410AE990
            if (size == 0x60 && f.U32(at + 0x44) is var connected && connected > 0 && !f.Has(f.U32(at + 0x50), connected * 4L))
                r.Fatal(kind + "-Data", at + 0x50, $"The list of navmeshes connected to {name} is not in the file. The game doesn't check this and will likely crash.");

            // ER 140C2F019. Earlier versions work the gates out in another way
            if (kind != "NVA" || version < 4) continue;

            uint first = f.U16(at + 0x48), count = f.U16(at + 0x4A);

            if (count > MaxGates && !own.AnyGates)
                r.Fatal("NVA-Gates", at + 0x4A, $"Navmesh {name} has {count} gates, but the game only has room for {MaxGates}. The rest would overwrite other memory, and the game will likely crash.");

            if (count > 0 && first + count > gates.Count)
                r.Wrong("NVA-Gates", at + 0x48, $"Navmesh {name} uses gates {first} to {first + count - 1}, but the file has {gates.Count}. Enemies would not find a way through the missing ones.");
        }

        if (kind != "NVA") return;

        for (var i = 0L; i < gates.Count; i++)
        {
            var at = gates.At + i * SizeOf(kind, Gates, gates.Version, own);

            if (f.I16(at + 0xC) is var target && target >= navmeshes.Count)
                r.Wrong("NVA-Gates", at + 0xC, $"Gate {i} leads to navmesh {target}, but the file has {navmeshes.Count}. Enemies would not use it.");

            if (gates.Version == 2 && f.U32(at + 0x10) is var costs && costs > 0 && !f.Has(f.U32(at + 0x18), costs * 2L))
                r.Fatal("NVA-Data", at + 0x18, $"The {costs} costs of gate {i} are not in the file. The game doesn't check this and will likely crash.");
        }

        var connectors = sections.GetValueOrDefault<uint, Section>(Connectors);
        for (var i = 0L; i < connectors.Count; i++)
            if (f.U32(connectors.At + i * 0x20) is var name && !names.Contains(name))
                r.Wrong("NVA-Connector", connectors.At + i * 0x20, $"Connector {i} belongs to navmesh {name}, which is not in the file. The game skips it, so enemies would not cross there.");
    }

    /// <summary>ER 140C8E013 only checks that the first connection exists, then copies all of them</summary>
    private static void Connections(GameFile f, GameReadReport r, Dictionary<uint, Section> sections, string kind)
    {
        uint first = kind == "NVC" ? 0u : Connectors;
        var connectors = sections.GetValueOrDefault(first);

        for (var i = 0L; i < connectors.Count; i++)
        {
            var at = connectors.At + i * 0x20;

            foreach (var (part, what, count, start) in new[] { (1u, "edges", f.U32(at + 8), f.U32(at + 0x10)), (2u, "graph nodes", f.U32(at + 0xC), f.U32(at + 0x18)) })
            {
                var all = sections.GetValueOrDefault(first + part).Count;
                if (count == 0 || (long)start + count <= all) continue;

                var message = $"Connector {i} uses {count} {what} from {start} on, but the file has {all}.";
                if (start < all) r.Fatal(kind + "-Connector", at, message + " The game would read past them and likely crash.");
                else r.Wrong(kind + "-Connector", at, message + " The game skips them, so enemies would not cross there.");
            }
        }
    }

    /// <summary>ER 140BF08B8, NR 140D30E01: the ID of a file says which navmeshes it has. Others are not registered.</summary>
    internal static bool IsBinderId(int id) => id is >= 10000 and < 30000 or >= 40000 and < 44000;
}

/// <summary>What a game's readers of navigation files take</summary>
/// <param name="MinVersion">Oldest version of an NVA</param>
/// <param name="MaxVersion">Newest version of an NVA</param>
public sealed record NavRules(uint MinVersion = 0, uint MaxVersion = 0)
{
    public uint[] NavmeshVersions { get; init; } = [];
    public uint[] GateVersions { get; init; } = [1];

    /// <summary>The first section type of an NVA at which the game stops reading</summary>
    public uint SectionTypes { get; init; } = 14;

    /// <summary>Whether the sections must come in the order of their types</summary>
    public bool FixedOrder { get; init; }

    /// <summary>Whether version 4 navmeshes take 0x60 bytes, with their list of connected ones elsewhere</summary>
    public bool CompactNavmeshes { get; init; }

    /// <summary>Whether a navmesh may have more than 16 gates (SDT 14102A747 grows its list)</summary>
    public bool AnyGates { get; init; }

    /// <summary>Whether connections between maps have their own files (NVC)</summary>
    public bool MapConnections { get; init; }

    /// <summary>Whether there are files for flying (NVVA, NVVE)</summary>
    public bool Flying { get; init; }

    /// <summary>Whether the IDs in a .nvmhktbnd are known to say what a file is</summary>
    public bool BinderIds { get; init; }

    /// <summary>The version of the .ngp files of Dark Souls II, 0 in other games</summary>
    public uint Graph { get; init; }
}
