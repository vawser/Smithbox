using SoulsFormats;

namespace StudioCore.Port;

/// <summary>
/// What differs between ER and NR for the converters that port between them, in either direction (ErNrFlver,
/// ErNrMaterials, ErNrCollision, ErNrAssets): the source and the target game each pass theirs. Both games share the
/// file formats (FLVER2, MATBIN, hk2018, geombnd); they differ in path roots, how MATBINs write paths, the Havok
/// profile, the regulation's encryption, the asset paramdef's name, and where an asset vertex keeps its bone.
/// Depends only on SoulsFormats and Havok, so the offline survey links this file.
/// </summary>
public sealed class ErNrGame
{
    /// <summary>"ER" or "NR", as in the log and in param row names ("ER AEG004_692").</summary>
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

    /// <summary>The regulation.bin's binder.</summary>
    public Func<byte[], BND4> Regulation { get; private init; }

    /// <summary>
    /// An AET texture's path as the game's MATBIN samplers and FLVER textures write it. ER: the full source path
    /// (N:\GR\data\Asset\Environment\texture\AET003\AET003_576_a.tif). NR: the bare file name.
    /// </summary>
    public Func<string, string> AetTexturePath { get; private init; }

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
        Regulation = SFUtil.DecryptNightreignRegulation,
        AetTexturePath = stem => $"{stem}.tif"
    };
}
