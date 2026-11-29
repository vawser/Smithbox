using SoulsFormats;

namespace StudioCore.Port;

/// <summary>
/// What differs between ER and NR for the converters that port between them, in either direction (ErNrFlver,
/// ErNrMaterials, ErNrCollision, ErNrAssets): the source and the target game each pass theirs. Both games share the
/// file formats (FLVER2, MATBIN, hk2018, geombnd); they differ in path roots, how MATBINs write paths, the Havok
/// profile, the regulation's encryption, the asset paramdef's name, and where an asset vertex keeps its bone. DB_NT
/// (a source for ER) adds its own Havok layout, Switch 2 textures and relative asset entry names.
/// Depends only on SoulsFormats and Havok, so the offline survey links this file.
/// </summary>
public sealed class ErNrGame
{
    /// <summary>"ER", "NR" or "DB_NT", as in the log and in param row names ("ER AEG004_692").</summary>
    public string Name { get; private init; }

    /// <summary>The root binder entry names start with.</summary>
    public string Root { get; private init; }

    public global::Havok.HavokProfile Havok { get; private init; }

    /// <summary>
    /// Where an asset's rigid vertex names its bone when its layout has no bone members. ER: in NormalW (most of its
    /// asset layouts have none). NR: nowhere, as its layouts have them (both halves of BoneIndices0 UShort2, NormalW 0).
    /// With bone members, both games hold the bone there and NormalW 0.
    /// </summary>
    public bool BoneInNormalW { get; private init; }

    /// <summary>
    /// Whether the game's shaders read one vertex buffer per attribute, each with its input stream (NR), rather than one
    /// interleaved buffer (ER). Only picks the layout for a shader the game has no donor for.
    /// </summary>
    public bool SplitBuffers { get; private init; }

    /// <summary>The file name of the asset param's paramdef in Assets/PARAM/{Name}/Defs (the param is AssetEnvironmentGeometryParam in both).</summary>
    public string AssetParamDef { get; private init; }

    /// <summary>The binder of <see cref="ParamBinderPath"/>, decrypted where the game encrypts it.</summary>
    public Func<byte[], BND4> Regulation { get; private init; }

    /// <summary>
    /// An AET texture's path as the game's MATBIN samplers and FLVER textures write it. ER: the full source path
    /// (N:\GR\data\Asset\Environment\texture\AET003\AET003_576_a.tif). NR: the bare file name.
    /// </summary>
    public Func<string, string> AetTexturePath { get; private init; }

    /// <summary>The game path of the binder that holds the asset param (ER, NR: the regulation; DB_NT: gameparam_nt).</summary>
    public string ParamBinderPath { get; private init; } = "/regulation.bin";

    /// <summary>The folder of the game's paramdefs, Assets/PARAM/{ParamDefFolder}/Defs.</summary>
    public string ParamDefFolder { get; private init; }

    /// <summary>
    /// Whether asset binder entries carry the full source path (ER, NR: {Root}\asset\aeg\AEG001\AEG001_003\sib\...).
    /// DB_NT names them relative to the asset (sib\AEG099_210.flver, AEG099_000_L.hkx).
    /// </summary>
    public bool FullAssetEntryNames { get; private init; } = true;

    /// <summary>
    /// Whether the game's Havok files have their own memory layout (DB_NT: a clang build), so they are read with the
    /// game's profile and written again with the target's instead of being copied.
    /// </summary>
    public bool OwnHavokLayout { get; private init; }

    /// <summary>Whether the game's TPFs are Switch 2 textures (block linear, ASTC), converted for a PC target.</summary>
    public bool Switch2Textures { get; private init; }

    /// <summary>The allmaterial root, ending in \matbin\.</summary>
    public string MatbinRoot => $@"{Root}\material\matbin\";

    /// <summary>A lower-case key for the pair (manifest keys "ernr|aet210_013", "nrer-asset|aeg001_003").</summary>
    public static string Key(ErNrGame source, ErNrGame target) => $"{source.Name}{target.Name}".ToLowerInvariant();

    public static readonly ErNrGame ER = new()
    {
        Name = "ER",
        Root = @"N:\GR\data\INTERROOT_win64",
        Havok = global::Havok.HavokProfile.ER,
        BoneInNormalW = true,
        SplitBuffers = false,
        AssetParamDef = "AssetGeometryParam.xml",
        ParamDefFolder = "ER",
        Regulation = SFUtil.DecryptERRegulation,
        AetTexturePath = stem => $@"N:\GR\data\Asset\Environment\texture\{stem[..6].ToUpperInvariant()}\{stem}.tif"
    };

    public static readonly ErNrGame NR = new()
    {
        Name = "NR",
        Root = @"W:\CL\data\Target\INTERROOT_win64",
        Havok = global::Havok.HavokProfile.NR,
        BoneInNormalW = false,
        SplitBuffers = true,
        AssetParamDef = "AssetEnvironmentGeometryParam.xml",
        ParamDefFolder = "NR",
        Regulation = SFUtil.DecryptNightreignRegulation,
        AetTexturePath = stem => $"{stem}.tif"
    };

    /// <summary>
    /// The Duskbloods network test (Switch 2), as a source only (DB_NT -> ER). NR's formats (FLVER 0x20022 with one
    /// buffer per attribute, bare-name MATBIN paths, hk2018 compressed mesh collision), with its own Havok layout,
    /// Switch 2 textures, relative asset entry names, and its params in an unencrypted gameparam_nt binder.
    /// </summary>
    public static readonly ErNrGame DB_NT = new()
    {
        Name = "DB_NT",
        Root = @"W:\PHX\data\Target\INTERROOT_ounce",
        Havok = global::Havok.HavokProfile.DB_NT,
        BoneInNormalW = false,
        SplitBuffers = true,
        AssetParamDef = "AssetEnvironmentGeometryParam.xml",
        ParamDefFolder = "DB_NT",
        ParamBinderPath = "/param/gameparam/gameparam_nt.parambnd.dcx",
        Regulation = bytes => BND4.Read(bytes),
        AetTexturePath = stem => $@"W:\PHX\data\Asset\Environment\texture\{stem[..6].ToUpperInvariant()}\{stem}.tif",
        FullAssetEntryNames = false,
        OwnHavokLayout = true,
        Switch2Textures = true
    };

    /// <summary>
    /// Sekiro, as a source only (SDT -> ER), for the collision converter: its hk2016 compressed meshes don't copy into
    /// hk2018 and are rebuilt from their triangles. Its map pieces and materials go through <see cref="SdtErMapPort"/>'s
    /// own converter (MTDs, not MATBINs).
    /// </summary>
    public static readonly ErNrGame SDT = new()
    {
        Name = "SDT",
        Root = @"N:\NTC\data\Target\INTERROOT_win64",
        Havok = global::Havok.HavokProfile.SDT,
        BoneInNormalW = true,
        SplitBuffers = false,
        AssetParamDef = "ObjectParam.xml",
        ParamDefFolder = "SDT",
        ParamBinderPath = "/param/gameparam/gameparam.parambnd.dcx",
        Regulation = bytes => BND4.Read(bytes),
        AetTexturePath = stem => stem
    };
}
