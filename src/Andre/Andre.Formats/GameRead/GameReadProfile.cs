#nullable enable

using System.Text.RegularExpressions;
using Andre.Core;

namespace Andre.Formats.GameRead;

/// <summary>
/// Where the games' executables differ in how they read the same formats. Everything else is one set of rules, and what
/// depends on a file's own version is decided by that version, not here.
/// Evidence: Claude/Documentation/File Read Rules (ER), File Read Rules (NR), File Read Rules (AC6),
/// File Read Rules (SDT), File Read Rules (DS3) and File Read Rules (DS1R)
/// </summary>
public sealed class GameReadProfile
{
    /// <summary>The game's name, for messages</summary>
    public required string Name { get; init; }

    /// <summary>Highest FLVER version the game accepts</summary>
    public required uint FlverNewest { get; init; }

    /// <summary>FLVER version of the game's own models</summary>
    public required uint FlverOwn { get; init; }

    /// <summary>Highest FLVER version whose tables are placed the way the reader knows</summary>
    public required uint FlverKnown { get; init; }

    /// <summary>A version below the newest that the game refuses, or 0</summary>
    public uint FlverRefused { get; init; }

    /// <summary>Lowest FLVER version whose tables are placed the way the reader knows</summary>
    public uint FlverOldest { get; init; } = 0x20014;

    /// <summary>
    /// The oldest FLVER loader: it checks no version and no flags, never looks at the buffer layouts, takes the index size from the
    /// header alone, and places the nodes in the order of the file
    /// </summary>
    public bool FlverPlain { get; init; }

    /// <summary>How many bones a mesh can use, the rest of its list being dropped, or 0 for no limit</summary>
    public int FlverMeshBones { get; init; }

    /// <summary>Entries in the vertex semantic table</summary>
    public required uint FlverSemantics { get; init; }

    /// <summary>Whether a vertex buffer can use another one's data (bit 0x10000000)</summary>
    public required bool FlverSharedBuffers { get; init; }

    /// <summary>Highest compression level the Oodle decoder takes, or -1 when the game has none</summary>
    public required int OodleLevels { get; init; }

    /// <summary>Whether the game can unpack ZSTD</summary>
    public bool Zstd { get; init; } = true;

    /// <summary>
    /// The newer time act loader: animations can share data (it marks what it has converted) and can point at another time act
    /// </summary>
    public required bool TaeLinks { get; init; }

    /// <summary>Whether event groups can hold 64-bit offsets, which the loader looks up in the file info</summary>
    public bool TaeWideGroups { get; init; }

    /// <summary>Format version of the game's own time acts, which it doesn't check</summary>
    public uint TaeVersion { get; init; } = 0x1000D;

    /// <summary>
    /// The first generation of archives and time acts: BND3 and BHF3, 32-bit offsets, 10,000 animations in a time act instead of
    /// 1,000,000, and imports that only concern the motion
    /// </summary>
    public bool FirstGeneration { get; init; }

    /// <summary>
    /// Texture formats by the number in the texture pack, for a game that takes them from there and not from the DDS file (DXGI numbers,
    /// 0 for none)
    /// </summary>
    public IReadOnlyList<byte>? TpfFormats { get; init; }

    /// <summary>How many time acts an anibnd can hold</summary>
    public int TaeSlots { get; init; } = 999;

    /// <summary>Events which are read while the animations are loaded, without a check that they have parameters</summary>
    public IReadOnlySet<uint> TaeEarlyEvents { get; init; } = new HashSet<uint> { 17 };

    /// <summary>How many models a chrbnd can hold, from ID 200</summary>
    public int ChrModels { get; init; } = 1;

    /// <summary>The Havok build in the game</summary>
    internal HkxHavok Havok { get; init; } = HkxHavok.V2018;

    /// <summary>Animations that import a missing one in the game's own files</summary>
    public IReadOnlySet<uint> BrokenImports { get; init; } = new HashSet<uint>();

    /// <summary>
    /// Rules that the game's own files break, by the name of the saved file, and "" for files the game never opens. The problem is
    /// then only a notice, so an edit to such a file is never held for what was wrong with it before.
    /// </summary>
    private (string Rule, Regex File)[] OwnMistakes { get; init; } = [];

    internal bool IsOwnMistake(string rule, string file)
    {
        foreach (var (known, files) in OwnMistakes)
            if ((known.Length == 0 || known == rule) && files.IsMatch(file)) return true;
        return false;
    }

    private static Regex Files(string pattern) => new(pattern, RegexOptions.IgnoreCase | RegexOptions.CultureInvariant);

    public static readonly GameReadProfile ER = new()
    {
        Name = "Elden Ring",
        FlverNewest = 0x2001B,              // 141A9A5F0
        FlverOwn = 0x2001A,
        FlverKnown = 0x2001A,
        FlverSemantics = 0x18,              // 143C2B6F8
        FlverSharedBuffers = true,          // 141B0D240
        OodleLevels = 8,                    // 142407CE0
        TaeLinks = false,                   // 142652810
        OwnMistakes = [("HKX-TypeHash", Files(@"^f60_\d\d_\d\d_00\.hkxbhd"))],     // 80 of the 521 have compendiums of an older build
    };

    public static readonly GameReadProfile NR = new()
    {
        Name = "Nightreign",
        FlverNewest = 0x20021,              // 141C4F970
        FlverOwn = 0x20021,
        FlverKnown = 0x20021,
        FlverRefused = 0x2001E,             // 141C4F970
        FlverSemantics = 0x10,              // 143AB0D40
        FlverSharedBuffers = false,         // 141CC6A00
        OodleLevels = 9,                    // 14259BFF0
        TaeLinks = true,                    // 1427D0940
        TaeWideGroups = true,               // 1427D0D00
        BrokenImports = new HashSet<uint> { 23034091 },     // c0000, imports 30091
    };

    public static readonly GameReadProfile AC6 = new()
    {
        Name = "Armored Core VI",
        FlverNewest = 0x2001F,              // 1424227A0
        FlverOwn = 0x2001B,
        FlverKnown = 0x2001B,
        FlverRefused = 0x2001E,             // 1424227A0
        FlverSemantics = 0x18,              // 144D6FFC8
        FlverSharedBuffers = false,         // 14248D470
        OodleLevels = 9,                    // 142EF0350
        TaeLinks = true,                    // 14321A060
        ChrModels = 4,                      // 14042240E
        Havok = HkxHavok.V2019,
    };

    public static readonly GameReadProfile SDT = new()
    {
        Name = "Sekiro",
        FlverNewest = 0x2001A,              // 1401CFCA0
        FlverOwn = 0x2001A,
        FlverKnown = 0x2001A,
        FlverSemantics = 0x0B,              // 1432495E0
        FlverSharedBuffers = true,          // 1402187B0
        OodleLevels = 8,                    // 141DE6300
        TaeLinks = false,                   // 1425E5A80
        TaeSlots = 600,                     // 1406550E0
        TaeEarlyEvents = new HashSet<uint> { 16, 17 },      // 1409842ED, 140984309
        Havok = HkxHavok.V2016,
        OwnMistakes =
        [
            // Left over from older builds, with Havok 2010 and 2014 animations. The exe has no name for them (parts: 142A5A580,
            // 142A420D0; anibnds: 1429DC6E8, 142A272D0 to 142A27A80).
            ("", Files(@"\.2010$|_m\.partsbnd(\.dcx)?$|^c0010_c5000\.anibnd")),
            ("BND-FileId", Files(@"^wp_a_950[1-4](_l)?\.partsbnd")),     // models under 204 and 205
            ("TAE-NoParameters", Files(@"^c0000")),                     // event 943
            ("TAE-ImportMissing", Files(@"^c(9520|9800|9820)\.anibnd")),
            ("TAE-NoSource", Files(@"^c9820\.anibnd")),
        ],
    };

    public static readonly GameReadProfile DS3 = new()
    {
        Name = "Dark Souls III",
        FlverNewest = 0x20014,              // 14009EAC0
        FlverOwn = 0x20014,
        FlverKnown = 0x20014,
        FlverSemantics = 0x0B,              // 144749ED0
        FlverSharedBuffers = true,          // 1401FAE9C
        OodleLevels = -1,                   // the exe has no such decoder, only DFLT and EDGE (14188C5B0, 14188E380)
        Zstd = false,
        TaeLinks = false,                   // 142341830
        TaeVersion = 0x1000C,
        Havok = HkxHavok.V2014,
        OwnMistakes =
        [
            ("TAE-NoSource", Files(@"^c0000")),
            ("TAE-ImportMissing", Files(@"^c(0000|6100|6230)\.anibnd")),
            ("TAE-ImportLoop", Files(@"^c(2070|3021)\.anibnd")),
            ("TPF-Header", Files(@"^c6330\.texbnd")),                 // an Xbox One texture pack
        ],
    };

    public static readonly GameReadProfile DS1R = new()
    {
        Name = "Dark Souls Remastered",
        FlverNewest = uint.MaxValue,        // 14020D910 compares the version only with 0x20008
        FlverOwn = 0x2000C,
        FlverOldest = 0x20009,
        FlverKnown = 0x2000D,
        FlverPlain = true,                  // 14020D910, 14022C600, 14022D340
        FlverMeshBones = 38,                // 14022E1E2
        FlverSemantics = 0,                 // the layouts are not used
        FlverSharedBuffers = true,          // 14020DB25
        OodleLevels = -1,                   // only DFLT and EDGE (140CA8BD0, 140CAA9E0)
        Zstd = false,
        FirstGeneration = true,             // 140D9D8E0, 140443DA0
        TaeLinks = false,
        TaeVersion = 0x1000B,
        TaeSlots = 300,                     // 1404437E7
        TaeEarlyEvents = new HashSet<uint>(),
        TpfFormats =                        // 1414AA7E0
        [
            71, 71, 74, 74, 74, 77, 86, 115, 85, 87, 87, 0, 113, 114, 0, 0, 65, 0, 0, 0, 2, 41, 10, 77, 71, 71, 61, 0, 0, 0, 71, 77, 71, 77,
            88, 34, 83, 95, 98,
        ],
        Havok = HkxHavok.V2015,
        OwnMistakes =
        [
            ("TAE-NoParameters", Files(@"\.remobnd")),              // event 161, in cutscenes
            ("TAE-ImportMissing", Files(@"^c5290\.anibnd")),
            ("HKX-NoSkeleton", Files(@"^(c3290\.anibnd|o7220\.objbnd)")),
            ("TPF-Format", Files(@"^HR_F_0010(_M)?\.partsbnd")),      // one texture, HR_F_0010_tail_s
            ("TPF-Pixels", Files(@"^HR_F_0010(_M)?\.partsbnd")),
            ("BND-Endian", Files(@"^m99_99_97_00\.nvmbnd")),          // a test map, in the byte order of consoles
        ],
    };

    /// <summary>Null when the game's reading rules are not known yet</summary>
    public static GameReadProfile? For(Game? game) => game switch
    {
        Game.ER => ER,
        Game.NR => NR,
        Game.AC6 => AC6,
        Game.SDT => SDT,
        Game.DS3 => DS3,
        Game.DS1R => DS1R,
        _ => null,
    };
}
