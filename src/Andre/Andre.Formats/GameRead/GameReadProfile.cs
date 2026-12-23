#nullable enable

using System.Text.RegularExpressions;
using Andre.Core;

namespace Andre.Formats.GameRead;

/// <summary>
/// Where the games' executables differ in how they read the same formats. Everything else is one set of rules, and what
/// depends on a file's own version is decided by that version, not here.
/// Evidence: Claude/Documentation/File Read Rules (ER), File Read Rules (NR), File Read Rules (AC6),
/// File Read Rules (SDT), File Read Rules (DS3), File Read Rules (DS1R) and File Read Rules (DS2)
/// </summary>
public sealed class GameReadProfile
{
    /// <summary>The game's name, for messages</summary>
    public required string Name { get; init; }

    /// <summary>Whether text and event files have 64-bit offsets</summary>
    public bool WideFiles { get; init; } = true;

    /// <summary>Whether the way the game reads event files (EMEVD) is known</summary>
    public bool ReadsEmevd { get; init; } = true;

    /// <summary>How the game lays out its map files (MSB), or null if that is not known</summary>
    public MsbLayout? Msb { get; init; }

    /// <summary>What two entries of one type with the same entity ID are: a notice where the game's own maps have them</summary>
    public GameReadSeverity MsbSharedIds { get; init; } = GameReadSeverity.Notice;

    /// <summary>How the game finds the rows of a param</summary>
    public ParamLookup ParamLookup { get; init; }

    /// <summary>Where the rows of a param are and how far apart, or null if the game goes by the file's format version</summary>
    public (int At, int Size)? ParamRows { get; init; }

    /// <summary>Whether the name of a param's type is looked at before it is used</summary>
    public bool ParamTypeChecked { get; init; }

    /// <summary>Whether any param may have rows that share an ID, as many of the game's own do</summary>
    public bool ParamIdsAreShared { get; init; }

    /// <summary>The game's own params with rows that share an ID</summary>
    public Regex? ParamsWithSharedIds { get; init; }

    /// <summary>Params in the game's own files that it can't read, and so doesn't use</summary>
    public Regex? ParamsUnused { get; init; }

    /// <summary>Format versions of graphics settings (GPARAM) the game can read, or null if that is not known</summary>
    public IReadOnlyList<int>? GparamVersions { get; init; }

    /// <summary>What a value in graphics settings is whose ID is not in its group's list, or null if the game doesn't use the list</summary>
    public GameReadSeverity? GparamIdLists { get; init; }

    /// <summary>Format version of state machines (ESD) the game takes, or null if that is not known</summary>
    public int? EsdVersion { get; init; }

    /// <summary>Whether the numbers and offsets in state machines are 64 bit</summary>
    public bool EsdIsWide { get; init; } = true;

    /// <summary>Arguments the game has room for in a command of a state machine</summary>
    public int EsdMaxArguments { get; init; } = 60;

    /// <summary>The one operation in the expressions of state machines that the game has no code for</summary>
    public byte EsdMissingOp { get; init; } = 0xBB;

    /// <summary>What the game takes in effects (FXR), or null when it has none</summary>
    public FxrRules? Fxr { get; init; }

    /// <summary>How the game reads its navigation files</summary>
    public NavRules? Nav { get; init; }

    /// <summary>How the game reads its cutscenes (MQB), or null when it has none</summary>
    public CutsceneRules? Cutscenes { get; init; }

    /// <summary>How the game reads the light files of maps</summary>
    public LightRules? Lights { get; init; }

    /// <summary>What kind of older effect file (FFX) the game takes</summary>
    public FfxKind Ffx { get; init; }

    /// <summary>The game, to open its regulation</summary>
    public Game? Id { get; init; }

    /// <summary>Whether the game reads material definitions (MTD). Later games use MATBIN</summary>
    public bool ReadsMtd { get; init; }

    /// <summary>The values of g_BlendMode in the game's own MTD files</summary>
    public IReadOnlyList<int> MtdBlendModes { get; init; } = [];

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
    /// The oldest FLVER loader: it checks no version and no flags, never looks at the buffer layouts, and takes any index size but 16
    /// for 32
    /// </summary>
    public bool FlverPlain { get; init; }

    /// <summary>Whether a model is refused without bit 4 of the header value at 0x68 (before version 0x2001E)</summary>
    public bool FlverUnk68 { get; init; } = true;

    /// <summary>Whether the nodes are placed in the order of the file, instead of following their parents</summary>
    public bool FlverFileOrder { get; init; }

    /// <summary>Whether each index list and vertex buffer is taken on its own, wherever the geometry block ends</summary>
    public bool FlverSeparateParts { get; init; }

    /// <summary>Whether the index size only comes from the header, and the length of an index list from the length stored beside it</summary>
    public bool FlverIndexLengths { get; init; }

    /// <summary>Whether the bounding boxes of meshes are read</summary>
    public bool FlverMeshBounds { get; init; } = true;

    /// <summary>Highest value the first byte of a face set (triangle strip) can have</summary>
    public int FlverTopologies { get; init; } = 2;

    /// <summary>Whether an item with the ID 0 ends a material's GX list too</summary>
    public bool FlverGxZeroEnds { get; init; }

    /// <summary>
    /// Whether the game picks the files in an archive by name instead of by ID: the model, for one, must have the archive's own name.
    /// It also unpacks files that are compressed inside an archive.
    /// </summary>
    public bool BinderNames { get; init; }

    /// <summary>Whether the game has Havok animations and the time acts the reader knows, in an anibnd</summary>
    public bool HavokAnimations { get; init; } = true;

    /// <summary>How many bones a mesh can use, the rest of its list being dropped, or 0 for no limit</summary>
    public int FlverMeshBones { get; init; }

    /// <summary>Entries in the vertex semantic table</summary>
    public required uint FlverSemantics { get; init; }

    /// <summary>Which vertex types can be used, for a game that draws with Direct3D 9 (0 for none), or null for the usual table</summary>
    public IReadOnlyList<byte>? FlverTypes { get; init; }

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

    /// <summary>Whether D3DX 9 loads the textures: from the DDS file alone, with the older formats only</summary>
    public bool TpfD3dx9 { get; init; }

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

    /// <param name="inner">The file itself, when the saved one holds it</param>
    internal bool IsOwnMistake(string rule, string file, string inner)
    {
        foreach (var (known, files) in OwnMistakes)
            if ((known.Length == 0 || known == rule) && files.IsMatch(file)) return true;
            else if (known == rule && files.IsMatch(inner[(inner.LastIndexOfAny(['/', '\\']) + 1)..])) return true;
        return false;
    }

    private static Regex Files(string pattern) => new(pattern, RegexOptions.IgnoreCase | RegexOptions.CultureInvariant);

    public static readonly GameReadProfile ER = new()
    {
        Id = Game.ER,
        Nav = new(7, uint.MaxValue) { NavmeshVersions = [2, 3, 4], MapConnections = true, BinderIds = true },
        Lights = new(18),
        Cutscenes = new(),
        Fxr = FxrRules.ER,
        EsdVersion = 3,
        Name = "Elden Ring",
        ParamsWithSharedIds = Files(@"^RandomAppearParam\.param"),
        MsbSharedIds = GameReadSeverity.Wrong,
        GparamVersions = [3, 4, 5],
        GparamIdLists = GameReadSeverity.Wrong,
        Msb = new([                                      // 140CF92E0
            new("MODEL_PARAM_ST", 8, 11, [0, 0x10], []),
            new("EVENT_PARAM_ST", 0xC, 26, [0, 0x18, 0x20, 0x28], [], 0x18, 8),
            new("POINT_PARAM_ST", 8, 56, [0, 0x30, 0x38, 0x48, 0x50, 0x58, 0x60], [0x50], 0x50, 4),
            new("PARTS_PARAM_ST", 0xC, 14, [0, 0x18, 0x50, 0x58, 0x60, 0x68, 0x70, 0x78, 0x80, 0x88, 0x90, 0x98, 0xA0], [0x60], 0x60, 0),
            new("LAYER_PARAM_ST", 0xC, 7, [0], []),
            new("ROUTE_PARAM_ST", 0x10, 5, [0], []),
        ], 0x14, 0x18, (0x20, 0x14), 4, 0x20, 8),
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
        Id = Game.NR,
        Nav = new(8, 8) { NavmeshVersions = [4], MapConnections = true, BinderIds = true },
        Lights = new(19),
        Cutscenes = new(PlainNamesOnly: true),
        Fxr = FxrRules.NR,
        EsdVersion = 3,
        Name = "Nightreign",
        ParamsWithSharedIds = Files(@"^((AttachEffect|Item|Magic|NPCBot|SwordArts)Table|BuddyStone|MenuPropertyLayout|RandomAppear)Param\.param|^Ceremony\.param"),     // the tables have a row for each choice
        ParamTypeChecked = true,
        GparamVersions = [3, 4, 5, 6],
        Msb = new([                                      // 140E3DCE0
            new("MODEL_PARAM_ST", 8, 11, [0, 0x10], []),
            new("EVENT_PARAM_ST", 0xC, 28, [0, 0x18, 0x20, 0x28], [], 0x18, 8),
            new("POINT_PARAM_ST", 8, 61, [0, 0x30, 0x38, 0x48, 0x50, 0x58, 0x60], [0x50], 0x50, 4),
            new("PARTS_PARAM_ST", 0xC, 14, [0, 0x18, 0x50, 0x58, 0x60, 0x68, 0x70, 0x78, 0x80, 0x88, 0x90, 0x98, 0xA0, 0xA8], [0x60], 0x60, 0),
            new("LAYER_PARAM_ST", 0xC, 7, [0], []),
            new("ROUTE_PARAM_ST", 0x10, 5, [0], []),
        ], 0x14, 0x18, (0x20, 0x14), 4, 0x20, 8),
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
        Id = Game.AC6,
        Nav = new(5, 7) { NavmeshVersions = [2, 3], SectionTypes = 12, MapConnections = true, Flying = true },
        Lights = new(18),
        Cutscenes = new(),
        Fxr = FxrRules.AC6,
        EsdVersion = 3,
        Name = "Armored Core VI",
        ParamIdsAreShared = true,      // 38 of its own params
        ParamTypeChecked = true,
        GparamVersions = [3, 4, 5],
        Msb = new([                                      // 141557FE0
            new("MODEL_PARAM_ST", 8, 11, [0, 0x10], []),
            new("EVENT_PARAM_ST", 0xC, 25, [0, 0x18, 0x20], [], 0x18, 8),
            new("POINT_PARAM_ST", 8, 57, [0, 0x30, 0x38, 0x48, 0x50, 0x58, 0x60], [0x50], 0x50, 4),
            new("PARTS_PARAM_ST", 8, 14, [0, 0x18, 0x50, 0x58, 0x60, 0x68, 0x70, 0x78, 0x80, 0x88, 0x90, 0x98, 0xA0], [0x60], 0x60, 0),
            new("LAYER_PARAM_ST", 0xC, 7, [0], []),
            new("ROUTE_PARAM_ST", 0x10, 5, [0], []),
        ], 0x10, 0x18, (0x20, 0x14), 4, 0x20, 8),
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
        Id = Game.SDT,
        Nav = new(4, 5) { NavmeshVersions = [2, 3, 4], GateVersions = [1, 2], FixedOrder = true, CompactNavmeshes = true, AnyGates = true },
        Lights = new(16),
        Cutscenes = new(),
        Fxr = FxrRules.SDT,
        EsdVersion = 3,
        EsdMaxArguments = 30,
        Name = "Sekiro",
        ParamsWithSharedIds = Files(@"^(Cutscene|ModelSfx|Object|Phantom|ShopLineup|Talk|UpperArm)Param\.param"),
        ParamsUnused = Files(@"^default_(AIStandardInfo|EnemyBehavior)Bank\.param"),     // left over from an older game
        ParamLookup = ParamLookup.SortedFileCount,
        GparamVersions = [3, 4, 5],
        GparamIdLists = GameReadSeverity.Notice,      // some of its own files have them
        Msb = new([                                      // 1410957C0
            new("MODEL_PARAM_ST", 8, 10, [0, 0x10, 0x20], []),
            new("EVENT_PARAM_ST", 0xC, 26, [0, 0x18, 0x20], [], 0x18, 8),
            new("POINT_PARAM_ST", 8, 27, [0, 0x30, 0x38, 0x48, 0x50, 0x58], [0x50], 0x50, 4),
            new("PARTS_PARAM_ST", 8, 12, [0, 0x18, 0x50, 0x58, 0x60, 0x68, 0x70, 0x78], [0x60], 0x60, 0),
            new("LAYER_PARAM_ST", 0xC, 8, [0], []),
            new("ROUTE_PARAM_ST", 0x10, 5, [0], []),
        ], 0x10, 0x18, (0x20, 0x14), 4, 0x20, 8),
        ReadsMtd = true,
        MtdBlendModes = [0, 2, 3, 4, 5],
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
            ("FXR-Action", Files(@"^f00080004[234]\.fxr")),            // still as Dark Souls III has them
            ("TAE-ImportMissing", Files(@"^c(9520|9800|9820)\.anibnd")),
            ("TAE-NoSource", Files(@"^c9820\.anibnd")),
        ],
    };

    public static readonly GameReadProfile DS3 = new()
    {
        Id = Game.DS3,
        Nav = new(3, 4) { NavmeshVersions = [2, 3], FixedOrder = true },
        Lights = new(6, Atlases: true, HasDirectional: true),
        Cutscenes = new(),
        Fxr = FxrRules.DS3,
        EsdVersion = 3,
        EsdMaxArguments = 30,
        Name = "Dark Souls III",
        ParamLookup = ParamLookup.SortedFileCount,
        GparamVersions = [3],
        GparamIdLists = GameReadSeverity.Notice,      // some of its own files have them
        Msb = new([                                      // 140E14540
            new("MODEL_PARAM_ST", 8, 10, [0, 0x10, 0x20], []),
            new("EVENT_PARAM_ST", 0xC, 18, [0, 0x18, 0x20], [], 0x18, 8),
            new("POINT_PARAM_ST", 8, 22, [0, 0x30, 0x38, 0x48, 0x50, 0x58], [0x50], 0x50, 4),
            new("PARTS_PARAM_ST", 8, 12, [0, 0x18, 0xB0, 0xB8, 0xC0, 0xC8], [0xB0], 0xB0, 0),
            new("LAYER_PARAM_ST", 0xC, 8, [0], []),
        ], 0x10, 0x18, (0x20, 0x14), 4, 0x20, 8),
        ReadsMtd = true,
        MtdBlendModes = [0, 2, 3, 4, 5],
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
            ("GPARAM-IdTable", Files(@"^s_template\.gparam")),
            ("ESD-Version", Files(@"^t(100000|200701|201000|30070[56]|300720|350793|40079[0-2])\.esd")),     // unused, of an older build
            ("ESD-Format", Files(@"^dummy\.esd")),       // a text file
            ("TAE-NoSource", Files(@"^c0000")),
            ("TAE-ImportMissing", Files(@"^c(0000|6100|6230)\.anibnd")),
            ("TAE-ImportLoop", Files(@"^c(2070|3021)\.anibnd")),
            ("TPF-Header", Files(@"^c6330\.texbnd")),                 // an Xbox One texture pack
        ],
    };

    public static readonly GameReadProfile DS1R = new()
    {
        Id = Game.DS1R,
        Ffx = FfxKind.Nodes,
        EsdVersion = 1,
        EsdMaxArguments = 30,
        Name = "Dark Souls Remastered",
        ParamsWithSharedIds = Files(@"^(LockCam|Object|SpEffectVfx)Param\.param|^default_AIStandardInfoBank\.param"),
        ParamLookup = ParamLookup.SortedFileCount,
        ParamRows = (0x30, 12),
        Msb = new([                                      // 14051E040
            new("MODEL_PARAM_ST", 4, 9, [0, 0xC], []),
            new("EVENT_PARAM_ST", 8, 13, [0, 0x10, 0x14], [], 0x10, 8),
            new("POINT_PARAM_ST", 4, 1, [0, 0x28, 0x2C, 0x30, 0x34], [0x34], 0x34, 0),
            new("PARTS_PARAM_ST", 4, 12, [0, 0x10, 0x58, 0x5C], [0x58], 0x58, 0),
        ], 0xC, 0x10, (0x14, 0x10), 4, 0x14, 4) { Wide = false, Utf16 = false, Shape = (0xC, 0x30) },
        WideFiles = false,
        ReadsMtd = true,
        MtdBlendModes = [0, 1, 2, 3, 4, 5, 7, 9, 32, 36],
        FlverNewest = uint.MaxValue,        // 14020D910 compares the version only with 0x20008
        FlverOwn = 0x2000C,
        FlverOldest = 0x20009,
        FlverKnown = 0x2000D,
        FlverPlain = true,                  // 14020D910, 14022D340
        FlverFileOrder = true,              // 14022C600
        FlverSeparateParts = true,          // 14022D340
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
            ("NVM-Format", Files(@"^n\d{4}B\dA99\.nvm")),          // in the byte order of the consoles, in a test map
            ("TAE-ImportMissing", Files(@"^c5290\.anibnd")),
            ("HKX-NoSkeleton", Files(@"^(c3290\.anibnd|o7220\.objbnd)")),
            ("TPF-Format", Files(@"^HR_F_0010(_M)?\.partsbnd")),      // one texture, HR_F_0010_tail_s
            ("TPF-Pixels", Files(@"^HR_F_0010(_M)?\.partsbnd")),
            ("BND-Endian", Files(@"^m99_99_97_00\.nvmbnd")),          // a test map, in the byte order of consoles
        ],
    };

    public static readonly GameReadProfile DS2S = new()
    {
        Id = Game.DS2S,
        Nav = new() { Graph = 2 },
        Lights = new(2, Wide: false, Atlases: true, HasDirectional: true),
        Ffx = FfxKind.Objects,
        EsdVersion = 2,
        EsdMaxArguments = 30,
        EsdMissingOp = 0xBC,
        Name = "Dark Souls II",
        ParamLookup = ParamLookup.FileOrder,
        ParamRows = (0x40, 24),
        GparamVersions = [2],
        Msb = new([                                      // 1404A61E0. It doesn't count the types here
            new("MODEL_PARAM_ST", 8, 0, [0, 0x10], []),
            new("EVENT_PARAM_ST", 0xC, 0, [0, 0x10], []),
            new("POINT_PARAM_ST", 8, 0, [0, 0x60, 0x68], []),
            new("PARTS_PARAM_ST", 8, 0, [0, 0x70], []),
            new("LAYER_PARAM_ST", 8, 0, [0], []),
        ], 0xC, 0, (0x10, 0x10)) { Small = true },
        WideFiles = false,
        ReadsEmevd = false,                 // Another event system
        ReadsMtd = true,
        MtdBlendModes = [0, 2, 4, 5, 6, 7],
        FlverNewest = 0x20010,              // 140B658B0
        FlverOwn = 0x20010,
        FlverOldest = 0x20009,              // 140B64110: smaller face sets before
        FlverKnown = 0x20010,
        FlverUnk68 = false,                 // 140B36040
        FlverFileOrder = true,              // 140B61BD0
        FlverSeparateParts = true,          // 140B64110, 140B65300
        FlverIndexLengths = true,           // 140B64110
        FlverMeshBounds = false,            // 140B630D0
        FlverTopologies = 4,                // 140B64110
        FlverGxZeroEnds = true,             // 140302C30
        FlverSemantics = 0x0B,              // 1409670F0
        FlverSharedBuffers = true,          // 140B65300
        OodleLevels = -1,                   // only DFLT and EDGE (1408E89A0, 1408E9740)
        Zstd = false,
        BinderNames = true,                 // 1402FB1F0, 140912290, 140AF780C
        TaeLinks = false,
        HavokAnimations = false,            // Morpheme
        Havok = HkxHavok.V2014,             // 1406E0D20
    };

    /// <summary>The original release. Its exe is 32-bit and draws with Direct3D 9, but reads models and archives as Scholar does.</summary>
    public static readonly GameReadProfile DS2 = new()
    {
        Id = Game.DS2,
        Nav = new() { Graph = 1 },
        Lights = new(2, Wide: false, Atlases: true, HasDirectional: true),
        Ffx = FfxKind.Objects,
        EsdVersion = 2,
        EsdIsWide = false,
        EsdMaxArguments = 30,
        EsdMissingOp = 0xBC,
        Name = "Dark Souls II",
        ParamLookup = ParamLookup.FileOrder,
        ParamRows = (0x40, 12),
        GparamVersions = [2],
        Msb = new([                                      // 8B0D20
            new("MODEL_PARAM_ST", 4, 0, [0, 8], []),
            new("EVENT_PARAM_ST", 4, 0, [0, 0xC], []),
            new("POINT_PARAM_ST", 4, 0, [0, 0x54, 0x58], []),
            new("PARTS_PARAM_ST", 4, 0, [0, 0x6C], []),
            new("LAYER_PARAM_ST", 4, 0, [0], []),
        ], 8, 0, (0xC, 0xC)) { Wide = false, Small = true },
        WideFiles = false,
        ReadsEmevd = false,                 // Another event system
        ReadsMtd = true,
        MtdBlendModes = [0, 2, 4, 5, 6, 7],
        FlverNewest = 0x20010,              // E5BD60
        FlverOwn = 0x20010,
        FlverOldest = 0x20009,              // E5D2C0
        FlverKnown = 0x20010,
        FlverUnk68 = false,                 // E38EE0
        FlverFileOrder = true,              // E5EB30
        FlverSeparateParts = true,          // E5D2C0
        FlverIndexLengths = true,           // E5D2C0
        FlverMeshBounds = false,            // E5D7B0
        FlverTopologies = 4,                // E5D2C0
        FlverGxZeroEnds = true,             // 730990
        FlverSemantics = 0x0E,              // 12ED930
        FlverTypes =                        // 12ED870, D3DDECLTYPE + 1
        [
            1, 2, 3, 4, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 5, 6, 0, 9, 0, 7, 8, 0, 0, 10, 11, 12, 13, 14, 0, 0,
            15, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 16, 17, 0,
        ],
        FlverSharedBuffers = true,
        OodleLevels = -1,
        Zstd = false,
        TpfD3dx9 = true,                    // 9246F0
        BinderNames = true,
        TaeLinks = false,
        HavokAnimations = false,            // Morpheme
        Havok = HkxHavok.V2012,
        OwnMistakes = [("BND-ModelName", Files(@"^o19_1010\.bnd"))],     // holds o19_1001.flv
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
        Game.DS2S => DS2S,
        Game.DS2 => DS2,
        _ => null,
    };
}
