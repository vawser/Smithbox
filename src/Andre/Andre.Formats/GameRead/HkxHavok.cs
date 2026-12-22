#nullable enable
namespace Andre.Formats.GameRead;

/// <summary>The Havok build inside a game, as far as it decides which files the game takes</summary>
/// <param name="Version">The version the game's own files carry (SDKV)</param>
/// <param name="TypeSections">The sections known inside TYPE</param>
/// <param name="Compendiums">The types behind each compendium ID of the game's own binders</param>
/// <param name="Hashes">The type hashes the game's own files carry (THSH), for types without template parameters</param>
/// <param name="OlderVersions">Versions a few of the game's own files still have, though their hashes can't match</param>
/// <param name="FieldExtras">Whether fields with flag 0x80 carry one more number</param>
/// <param name="Streamed">The older in-place loader: it skips the type bodies, takes a section twice, and keeps the pointer table at the size it has</param>
internal sealed record HkxHavok(string Version, string[] TypeSections,
    IReadOnlyDictionary<ulong, HkxKnownTypes.Compendium> Compendiums, IReadOnlyDictionary<string, uint> Hashes, string[] OlderVersions, bool FieldExtras, bool Streamed = false)
{
    /// <summary>Sekiro (sections 14167C070, bodies skipped at 14167C19F)</summary>
    public static readonly HkxHavok V2016 = new("20160200",
        ["TPTR", "TSTR", "FSTR", "ASTR", "TNA1", "TBDY", "THSH", "TPAD", "TSEQ", "TNAM", "TBOD"],
        HkxKnownTypes2016.Compendiums, HkxKnownTypes2016.Hashes, ["20150100"], false, true);

    /// <summary>Elden Ring (section table 142DBC790) and Nightreign</summary>
    public static readonly HkxHavok V2018 = new("20180100",
        ["TPTR", "TSTR", "FSTR", "ASTR", "TNA1", "TBDY", "TSHA", "THSH", "TPRO", "TPHS", "TPAD", "TSEQ", "TNAM", "TBOD"],
        HkxKnownTypes.Compendiums, HkxKnownTypes.Hashes, [], false);

    /// <summary>Armored Core VI (section table 143CC8C00). TST1 and FST1 are read like TSTR and FSTR (141E5A6A0).</summary>
    public static readonly HkxHavok V2019 = new("20190100",
        ["TPTR", "TST1", "FST1", "AST1", "TSTR", "FSTR", "ASTR", "TNA1", "TBDY", "TSHA", "THSH", "TPRO", "TPHS", "TPAD"],
        HkxKnownTypes2019.Compendiums, HkxKnownTypes2019.Hashes, ["20160200"], true);
}
