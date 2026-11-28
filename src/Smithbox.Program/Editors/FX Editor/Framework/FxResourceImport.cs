using SoulsFormats;
using StudioCore.Editors.TextureViewer;

namespace StudioCore.Editors.FxEditor;

/// <summary>
/// Turns a file the user picks into an sfx texture, model or animation as the game's binders hold them (FX.md §2.2),
/// built like one of the game's own files of that kind (<see cref="FxResourceSample"/>), so no game is switched on:
/// <list type="bullet">
/// <item>Textures: one texture named like the file in a TPF made like the sample (PC for most games, PS3 for DES),
/// in a format the game's sfx textures use (BC7 only where they do), with the format byte they give it.</item>
/// <item>Models: a FLVER of the sample's kind (FLVER0 for DES, FLVER2 for the rest), stored as the sample is.</item>
/// <item>Animations: an anibnd (a BND3 or BND4 of HKX files), stored as the sample is.</item>
/// </list>
/// </summary>
public static class FxResourceImport
{
    public static readonly string[] TextureFilters = ["tpf", "dds", "png", "tga", "tif", "tiff", "bmp", "jpg", "jpeg", "webp", "dcx"];
    public static readonly string[] ModelFilters = ["flver", "flv", "dcx"];
    public static readonly string[] AnimationFilters = ["anibnd", "dcx"];

    public static string[] FiltersFor(string kind) => kind switch
    {
        "model" => ModelFilters,
        "anibnd" => AnimationFilters,
        _ => TextureFilters,
    };

    private const int BC3 = 77, BC7 = 98, BC7Srgb = 99;

    /// <summary>The picked file as the kind's bytes for a binder, named <paramref name="stem"/>. Null with an error when it can't be used.</summary>
    public static byte[] Build(string kind, string path, string stem, FxResourceSample sample, ProjectType game, out string error) => kind switch
    {
        "model" => BuildModel(path, sample, out error),
        "anibnd" => BuildAnimation(path, sample, out error),
        _ => BuildTexture(path, stem, sample, game, out error),
    };

    /// <summary>
    /// A TPF holding the picked file's texture, named <paramref name="stem"/>: a TPF's first texture, a DDS, or an image
    /// (encoded with mips). A texture in a format the game's sfx textures don't use, or an uncompressed one for a
    /// console TPF (PS3 stores those in another channel order), is encoded again: BC7 where the game uses it, else DXT5.
    /// </summary>
    public static byte[] BuildTexture(string path, string stem, FxResourceSample sample, ProjectType game, out string error)
    {
        error = null;
        try
        {
            var bytes = File.ReadAllBytes(path);
            var ext = Extension(path);
            if (DCX.Is(bytes))
                bytes = DCX.Decompress(bytes).ToArray();

            var formats = sample?.Formats ?? new();
            bool console = sample?.Tpf != null && sample.Tpf.Platform != TPF.TPFPlatform.PC;
            int target = formats.ContainsKey(BC7) || formats.ContainsKey(BC7Srgb) || formats.Count == 0 && !console ? BC7 : BC3;

            byte[] dds;
            if (ext == ".tpf" || TPF.Is(bytes))
            {
                var source = TPF.Read(bytes);
                if (source.Textures.Count == 0)
                    return Fail(out error, LOC.Get("FX_Resource_Import_Empty_Tpf"));
                dds = FxResourceFiles.ToDds(source, source.Textures[0]);
            }
            else if (ext == ".dds")
                dds = bytes;
            else
            {
                var encoded = TextureEncoder.Encode(bytes, ext, new TextureEncodeRequest { TargetFormat = target });
                if (encoded.Dds == null)
                    return Fail(out error, encoded.Error);
                dds = encoded.Dds;
            }

            int dxgi = (int)new DDS(dds).GetDXGIFormat();
            bool usable = (formats.Count == 0 || formats.ContainsKey(dxgi)) && !(console && !IsBlockCompressed(dxgi));
            if (!usable)
            {
                var encoded = TextureEncoder.Encode(dds, ".dds", new TextureEncodeRequest { TargetFormat = target, MipLevels = 0 });
                if (encoded.Dds == null)
                    return Fail(out error, encoded.Error);
                dds = encoded.Dds;
                dxgi = (int)new DDS(dds).GetDXGIFormat();
            }

            byte format = formats.TryGetValue(dxgi, out var known) ? known : TextureFormats.SuggestFormatByte(game, null, dxgi);
            return FxResourceFiles.WrapTexture(dds, stem, sample?.Tpf, format);
        }
        catch (Exception e)
        {
            return Fail(out error, e.Message);
        }
    }

    /// <summary>The picked FLVER, of the kind the game's sfx models are, stored as the sample is. Null with an error otherwise.</summary>
    public static byte[] BuildModel(string path, FxResourceSample sample, out string error)
    {
        error = null;
        try
        {
            var bytes = File.ReadAllBytes(path);
            if (DCX.Is(bytes))
                bytes = DCX.Decompress(bytes).ToArray();
            string kind = FLVER2.Is(bytes) ? "FLVER2" : FLVER0.Is(bytes) ? "FLVER0" : null;
            if (kind == null)
                return Fail(out error, LOC.Get("FX_Resource_Import_Not_Flver"));
            if (sample != null)
            {
                string want = FLVER2.Is(sample.Bytes) ? "FLVER2" : FLVER0.Is(sample.Bytes) ? "FLVER0" : null;
                if (want != null && want != kind)
                    return Fail(out error, LOC.Get("FX_Resource_Import_Wrong_Flver", kind, want));
            }
            return Store(bytes, sample);
        }
        catch (Exception e)
        {
            return Fail(out error, e.Message);
        }
    }

    /// <summary>The picked anibnd (a binder of HKX files), stored as the sample is. Null with an error when it isn't one.</summary>
    public static byte[] BuildAnimation(string path, FxResourceSample sample, out string error)
    {
        error = null;
        try
        {
            var bytes = File.ReadAllBytes(path);
            if (DCX.Is(bytes))
                bytes = DCX.Decompress(bytes).ToArray();
            if (!BND4.Is(bytes) && !BND3.Is(bytes))
                return Fail(out error, LOC.Get("FX_Resource_Import_Not_Anibnd"));
            return Store(bytes, sample);
        }
        catch (Exception e)
        {
            return Fail(out error, e.Message);
        }
    }

    // Compressed as the game's own file of the kind is in its binder
    private static byte[] Store(byte[] plain, FxResourceSample sample) =>
        sample is { Dcx: not DCX.Type.None and not DCX.Type.Unknown } ? DCX.Compress(plain, sample.Dcx) : plain;

    private static bool IsBlockCompressed(int dxgi) => dxgi is >= 70 and <= 84 or >= 94 and <= 99;

    // s88300.flver.dcx to .flver; s88300_a.tpf to .tpf
    private static string Extension(string path)
    {
        var name = Path.GetFileName(path);
        if (name.EndsWith(".dcx", StringComparison.OrdinalIgnoreCase))
            name = name[..^4];
        return Path.GetExtension(name).ToLowerInvariant();
    }

    private static byte[] Fail(out string error, string message)
    {
        error = message;
        return null;
    }
}
