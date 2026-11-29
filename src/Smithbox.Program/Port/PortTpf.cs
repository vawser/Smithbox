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
