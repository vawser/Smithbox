using SoulsFormats;

namespace StudioCore.Port;

/// <summary>
/// Source TPFs as PC TPFs, for the ports that copy or decode source textures (<see cref="PortTextures"/>,
/// <see cref="PortPieces.Decode"/>). A PS4 TPF (BB) has its textures deswizzled to linear DDS files
/// (<see cref="Headerizer"/>); its block-compressed data is kept, and each texture's format byte is set from its DXGI
/// format as the PC games number them, since BB's bytes (109...) aren't all PC ones. A TPF of another platform is
/// returned as it is.
/// </summary>
public static class PortTpf
{
    public static TPF Read(Memory<byte> bytes) => ToPc(TPF.Read(bytes));

    public static TPF ToPc(TPF tpf)
    {
        if (tpf.Platform != TPF.TPFPlatform.PS4) return tpf;

        var textures = new List<TPF.Texture>();
        foreach (var t in tpf.Textures)
        {
            var dxgi = t.Header?.DXGIFormat ?? 0;
            var dds = Headerizer.Headerize(t);
            textures.Add(new TPF.Texture(t.Name, PcFormat(dxgi, t.Format), t.Flags1, dds, TPF.TPFPlatform.PC) { Type = t.Type });
        }
        tpf.Textures = textures;
        tpf.Platform = TPF.TPFPlatform.PC;
        return tpf;
    }

    /// <summary>
    /// A PC format byte as ER numbers it: DS1R's own numbers for BC4 (24), BC5 (36), BC6H (37) and BC7 (38) become
    /// ER's 103, 104, 100 and 102 (TextureFormats.SuggestFormatByte); the shared ones (DXT1 0 and 1, DXT5 5, and the
    /// later games' 100+) are kept.
    /// </summary>
    public static byte ErFormat(byte format) => format switch
    {
        24 => 103,
        36 => 104,
        37 => 100,
        38 => 102,
        _ => format
    };

    /// <summary>The PC TPF format byte of a DXGI format (BC1 0 / 108, BC4 103, BC5 104, BC7 102 / 106), else the source's.</summary>
    private static byte PcFormat(int dxgi, byte source) => dxgi switch
    {
        72 => 0,      // BC1 sRGB
        71 => 108,    // BC1
        80 => 103,    // BC4
        83 => 104,    // BC5
        99 => 102,    // BC7 sRGB
        98 => 106,    // BC7
        _ => source
    };
}
