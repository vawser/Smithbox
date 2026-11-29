using StudioCore.Application;

namespace StudioCore.Port;

/// <summary>
/// A source game and the game it is ported into (Game Port.md; ER to NR Map Port Plan.md P1). The Map Editor's Port Map
/// tool picks the pair from the loaded project's type, which is the target. Each pair has its own port
/// (<see cref="MapPort.Create"/>), asset folder, manifest and reports.
/// </summary>
public sealed class PortPair
{
    /// <summary>"DS3_ER": names the asset folder, the manifest (.smithbox/port/{Id}.json) and the reports.</summary>
    public string Id { get; private init; }
    public ProjectType Source { get; private init; }
    public ProjectType Target { get; private init; }

    /// <summary>The files the port reads from its asset folder; a missing one stops the port.</summary>
    public IReadOnlyList<string> RequiredAssets { get; private init; } = [];

    /// <summary>
    /// Whether the port is built. A pair that isn't stays out of the tool, so a project of its target type doesn't
    /// show the Port Map tool yet.
    /// </summary>
    public bool Ready { get; private init; }

    /// <summary>
    /// The options only this pair's port reads: the light-blocking shell (an ER catacomb's, ER target only) and
    /// "breakables keep breaking" (DS3 objects, which can be ported static).
    /// </summary>
    public bool HasLightShell { get; private init; }
    public bool HasBreakablesOption { get; private init; }

    /// <summary>Whether the port can bring the source's objects or assets over (off: the option isn't shown).</summary>
    public bool HasObjects { get; private init; } = true;

    /// <summary>
    /// Appended to the keys of option texts that differ by pair (PORT_Objects, PORT_Collision_TT...): "" for the
    /// first pair's texts, "_ER_NR" for ER -> NR.
    /// </summary>
    public string KeySuffix { get; private init; } = "";

    /// <summary>Localization keys: the tool's description, and the source map combo's label.</summary>
    public string DescriptionKey { get; private init; }
    public string SourceMapKey { get; private init; }

    /// <summary>Assets/Game Port/{Id}, beside the executable.</summary>
    public string AssetFolder => Path.Combine(AppContext.BaseDirectory, "Assets", "Game Port", Id);

    public static readonly PortPair Ds3ToEr = new()
    {
        Id = "DS3_ER",
        Source = ProjectType.DS3,
        Target = ProjectType.ER,
        RequiredAssets = ["Materials.json", "HitMaterials.json"],
        Ready = true,
        HasLightShell = true,
        HasBreakablesOption = true,
        DescriptionKey = "MAP_Port_Description",
        SourceMapKey = "PORT_DS3_Map"
    };

    /// <summary>ER to NR Map Port Plan.md (<see cref="ErNrMapPort"/>).</summary>
    public static readonly PortPair ErToNr = new()
    {
        Id = "ER_NR",
        Source = ProjectType.ER,
        Target = ProjectType.NR,
        RequiredAssets = ["Layouts.json", "HitMaterials.json"],
        Ready = true,
        KeySuffix = "_ER_NR",
        DescriptionKey = "MAP_Port_Description_ER_NR",
        SourceMapKey = "PORT_ER_Map"
    };

    /// <summary>ER to NR Map Port Plan.md §5 (<see cref="NrErMapPort"/>): the ER -> NR port run the other way.</summary>
    public static readonly PortPair NrToEr = new()
    {
        Id = "NR_ER",
        Source = ProjectType.NR,
        Target = ProjectType.ER,
        RequiredAssets = ["Layouts.json", "HitMaterials.json"],
        Ready = true,
        KeySuffix = "_NR_ER",
        DescriptionKey = "MAP_Port_Description_NR_ER",
        SourceMapKey = "PORT_NR_Map"
    };

    /// <summary>
    /// Game Port.md (DB_NT -> ER; <see cref="DbntErMapPort"/>): the NR -> ER port's stages from The Duskbloods network
    /// test. Layouts.json is ER's own (a copy of NR_ER's, written by ErNrPortSurvey donors-er).
    /// </summary>
    public static readonly PortPair DbntToEr = new()
    {
        Id = "DB_NT_ER",
        Source = ProjectType.DB_NT,
        Target = ProjectType.ER,
        RequiredAssets = ["Layouts.json", "HitMaterials.json"],
        Ready = true,
        KeySuffix = "_DB_NT_ER",
        DescriptionKey = "MAP_Port_Description_DB_NT_ER",
        SourceMapKey = "PORT_DB_NT_Map"
    };

    /// <summary>
    /// SDT to ER Map Port Plan.md (<see cref="SdtErMapPort"/>): Sekiro map pieces, materials, textures and collision
    /// into an ER map. Objects aren't ported yet (plan P2).
    /// </summary>
    public static readonly PortPair SdtToEr = new()
    {
        Id = "SDT_ER",
        Source = ProjectType.SDT,
        Target = ProjectType.ER,
        RequiredAssets = ["Materials.json", "HitMaterials.json"],
        Ready = true,
        HasObjects = false,
        KeySuffix = "_SDT_ER",
        DescriptionKey = "MAP_Port_Description_SDT_ER",
        SourceMapKey = "PORT_SDT_Map"
    };

    /// <summary>
    /// Game Port.md §4 (BB -> ER; <see cref="Ds3ErMapPort"/>): Bloodborne is the DS3 engine's predecessor (the same FLVER
    /// version, MTD names and hk2014 collision), so the DS3 port runs it, reading MSBB, loose map piece FLVERs, PS4
    /// textures (deswizzled, <see cref="PortTpf"/>) and BB's Havok layouts. Materials.json is DS3_ER's with BB's rules
    /// first (BbErPortSurvey --gen).
    /// </summary>
    public static readonly PortPair BbToEr = new()
    {
        Id = "BB_ER",
        Source = ProjectType.BB,
        Target = ProjectType.ER,
        RequiredAssets = ["Materials.json", "HitMaterials.json"],
        Ready = true,
        HasLightShell = true,
        HasBreakablesOption = true,
        KeySuffix = "_BB_ER",
        DescriptionKey = "MAP_Port_Description_BB_ER",
        SourceMapKey = "PORT_BB_Map"
    };

    /// <summary>
    /// Game Port.md §5 (DS1R -> ER; <see cref="Ds3ErMapPort"/>): Dark Souls Remastered through the DS3 port's stages,
    /// reading MSB1, loose map piece FLVERs (0x2000C: node-space vertices and triangle strips, made ER-shaped by
    /// <see cref="PortFlverDs1"/>), BXF3 texture binders, hk2015 hkp collision meshes and objbnd physics (rebuilt as
    /// hknp bodies by <see cref="PortPhysics.ConvertHkp"/>). Materials.json is DS3_ER's ER shaders with DS1R's rules
    /// (Ds1rErPortSurvey --gen).
    /// </summary>
    public static readonly PortPair Ds1rToEr = new()
    {
        Id = "DS1R_ER",
        Source = ProjectType.DS1R,
        Target = ProjectType.ER,
        RequiredAssets = ["Materials.json", "HitMaterials.json"],
        Ready = true,
        HasLightShell = true,
        HasBreakablesOption = true,
        KeySuffix = "_DS1R_ER",
        DescriptionKey = "MAP_Port_Description_DS1R_ER",
        SourceMapKey = "PORT_DS1R_Map"
    };

    public static IReadOnlyList<PortPair> All { get; } = [Ds3ToEr, ErToNr, NrToEr, DbntToEr, SdtToEr, BbToEr, Ds1rToEr];

    /// <summary>The built pairs that port into this project type (ER: from DS3, NR, DB_NT, SDT, BB and DS1R), in <see cref="All"/>'s order.</summary>
    public static IReadOnlyList<PortPair> ForTarget(ProjectType target) => All.Where(p => p.Ready && p.Target == target).ToList();
}
