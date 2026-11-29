using SoulsFormats;
using StudioCore.Editors.TextureViewer;

namespace StudioCore.Port;

/// <summary>
/// Switch 2 TPFs (DB_NT, platform 0xA) as PC TPFs, for the DB_NT -> ER map port. Each texture is deswizzled to a linear
/// DDS (<see cref="Switch2Headerizer"/>): block-compressed (BC1/4/5/7) textures keep their data and their TPF format
/// byte, which DB_NT numbers as the PC games do (BC1 0/1/108, BC4 103, BC5 104, BC7 102/106/107). ASTC textures (TPF
/// format 207) have no PC form: their decoded pixels are compressed to BC7 (format 102 when sRGB, else 106, the bytes
/// DB_NT itself gives its BC7 textures), with the source's mip count; arrays and cubemaps one layer at a time. A
/// texture that can't be compressed (a top level not divisible by 4) stays uncompressed R8G8B8A8 (format 10).
/// Uses the Texture Editor's encoder (GPU BC7), so it is safe on the port's background thread.
/// </summary>
public sealed class Switch2Textures
{
    public Dictionary<string, int> Notes { get; } = new();

    private void Note(string text) => Notes[text] = Notes.GetValueOrDefault(text) + 1;

    /// <summary>The TPF as a PC TPF; one of another platform is returned as it is.</summary>
    public TPF Convert(TPF tpf)
    {
        if (tpf.Platform != TPF.TPFPlatform.NintendoSwitch2) return tpf;

        var textures = new List<TPF.Texture>();
        foreach (var t in tpf.Textures)
        {
            var dds = Switch2Headerizer.Headerize(t);
            byte format = t.Format;
            if (AstcDecoder.TryGetBlockSize(t.Header.DXGIFormat, out _, out _, out bool srgb))
            {
                var bc7 = ToBc7(dds, srgb, Math.Max(1, (int)t.Mipmaps), out var error);
                if (bc7 != null)
                {
                    dds = bc7;
                    format = srgb ? (byte)102 : (byte)106;
                    Note($"ASTC texture compressed to BC7{(srgb ? " sRGB" : "")}");
                }
                else
                {
                    format = 10;
                    Note($"ASTC texture kept uncompressed (R8G8B8A8): {error}");
                }
            }
            else Note("block-compressed texture deswizzled, format kept");

            textures.Add(new TPF.Texture(t.Name, format, t.Flags1, dds, TPF.TPFPlatform.PC) { Type = t.Type });
        }

        tpf.Textures = textures;
        tpf.Platform = TPF.TPFPlatform.PC;
        return tpf;
    }

    /// <summary>A linear R8G8B8A8 DDS compressed to BC7 with the same mips, layer by layer; null on failure, with why.</summary>
    private static byte[] ToBc7(byte[] rgba, bool srgb, int mips, out string error)
    {
        error = null;
        var source = new DDS(rgba);
        int width = source.dwWidth, height = source.dwHeight;
        int layers = (int)Math.Max(1, source.header10?.arraySize ?? 1);
        bool cube = source.dwCaps2.HasFlag(DDS.DDSCAPS2.CUBEMAP);
        if (cube) layers *= 6;

        int layerSize = 0;
        for (int m = 0; m < mips; m++) layerSize += Math.Max(1, width >> m) * Math.Max(1, height >> m) * 4;
        var pixels = rgba.AsSpan(source.DataOffset);
        if (pixels.Length < layerSize * layers) { error = $"the decoded data is shorter than {layers} layers of {mips} mips"; return null; }

        var request = new TextureEncodeRequest
        {
            TargetFormat = srgb ? TextureEncoder.BC7_UNORM_SRGB : TextureEncoder.BC7_UNORM,
            ForceDx10Header = true,
            MipLevels = mips
        };

        DDS header = null;
        var body = new List<byte>();
        for (int layer = 0; layer < layers; layer++)
        {
            // One layer as its own 2D texture: the encoder only takes those
            var single = new DDS(rgba);
            single.header10.arraySize = 1;
            single.header10.miscFlag = (DDS.RESOURCE_MISC)0;
            single.dwCaps2 = (DDS.DDSCAPS2)0;
            var layerDds = single.Write(pixels.Slice(layer * layerSize, layerSize).ToArray());

            var result = TextureEncoder.Encode(layerDds, ".dds", request);
            if (result.Dds == null) { error = result.Error ?? "the encoder gave no file"; return null; }
            if (result.MipLevels != mips) { error = $"the encoder wrote {result.MipLevels} mips, not {mips}"; return null; }
            header ??= new DDS(result.Dds);
            body.AddRange(result.Dds.AsSpan(header.DataOffset).ToArray());
        }

        header.header10.arraySize = (uint)(cube ? layers / 6 : layers);
        if (cube)
        {
            header.dwCaps |= DDS.DDSCAPS.COMPLEX;
            header.dwCaps2 = source.dwCaps2;
            header.header10.miscFlag = DDS.RESOURCE_MISC.TEXTURECUBE;
        }
        return header.Write(body.ToArray());
    }
}
