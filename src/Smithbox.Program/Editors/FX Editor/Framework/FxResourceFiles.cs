using SoulsFormats;

namespace StudioCore.Editors.FxEditor;

/// <summary>
/// Adding textures, models and animations to sfx binders, and building TPFs, the way each game's own binders hold them
/// (FX.md §2.2). One rule for every game, read from the binder and from the game's own files rather than switched by
/// game. Only SoulsFormats is used, so Claude/Tools/SfxResourceAddCheck runs this code over every vanilla binder.
/// </summary>
public static class FxResourceFiles
{
    // Kind bands: binders numbered by kind (DS1, DS1R, DS3, SDT, ER, AC6, NR: effects 0+, tex 100000+, model 200000+,
    // hkx 300000+, ResourceList 400000+; SfxBinderLayout / SfxOldLayout surveys)
    private const int Band = 100000;

    private static string Extension(string name)
    {
        var n = Path.GetFileName(name.Replace('\\', '/'));
        if (n.EndsWith(".dcx", StringComparison.OrdinalIgnoreCase))
            n = n[..^4];
        return Path.GetExtension(n).ToLowerInvariant();
    }

    private static string FileName(string name) => Path.GetFileName(name.Replace('\\', '/'));

    /// <summary>s008500_n.tpf to (8500, "_n"); s0003.flver to (3, ""). Null when the name isn't a resource name.</summary>
    public static (int Id, string Suffix)? ResourceKey(string name)
    {
        var stem = FileName(name);
        int dot = stem.IndexOf('.');
        if (dot > 0)
            stem = stem[..dot];
        if (stem.Length < 2 || stem[0] is not ('s' or 'S'))
            return null;
        int end = 1;
        while (end < stem.Length && char.IsDigit(stem[end]))
            end++;
        if (end == 1 || !int.TryParse(stem[1..end], out var id))
            return null;
        return (id, stem[end..].ToLowerInvariant());
    }

    /// <summary>
    /// Adds a resource file named <paramref name="fileName"/> (s12345_a.tpf, s0003.flver, s008500.flv, s04002.anibnd)
    /// to a binder's files, or replaces the bytes of every file already named so. Returns whether it was added, with
    /// the file's internal name. Where it goes, from the binder's own files of that kind (same extension):
    /// <list type="bullet">
    /// <item>Its name: beside them; else beside <paramref name="template"/> (the same kind's internal name in another
    /// of the game's binders); else under <paramref name="fallbackFolder"/> next to the binder's first file.</item>
    /// <item>Its id: where every file of the kind (and suffix) has the id of its resource plus one offset (DS2's res
    /// binders: s008510.tpf 10, s008500_n.tpf 250, s008500.flv 1250), the same offset; else the next id after the
    /// kind's last file, placed after it, with every later id moved up one when that id is taken (DES: the binder
    /// numbered by position, end-of-kind dummies included); with none of the kind in a binder numbered in kind bands, (or in a game
    /// that numbers them so, <paramref name="bandedGame"/>),
    /// the kind's band (100000 tex, 200000 model, 300000 hkx), else the end.</item>
    /// <item>Its flags and per-file compression: the kind's, else the binder's first file's.</item>
    /// </list>
    /// </summary>
    public static bool AddResourceFile(List<BinderFile> files, string fileName, byte[] bytes, string template, string fallbackFolder, out string internalName, bool bandedGame = false)
    {
        var ext = Extension(fileName);
        var same = files.Where(f => Extension(f.Name) == ext).ToList();

        var existing = files.Where(f => FileName(f.Name).Equals(fileName, StringComparison.OrdinalIgnoreCase)).ToList();
        if (existing.Count > 0)
        {
            foreach (var f in existing)
                f.Bytes = bytes;
            internalName = existing[0].Name;
            return false;
        }

        var stem = fileName[..fileName.IndexOf('.')];
        var fullExt = fileName[stem.Length..];
        string name;
        if (same.Count > 0)
            name = FxBinderOps.SiblingName(same.MaxBy(f => f.ID).Name, stem, fullExt);
        else if (!string.IsNullOrEmpty(template))
            name = FxBinderOps.SiblingName(template, stem, fullExt);
        else
        {
            // ...\sfx\effect\f000620400.fxr to ...\sfx\tex\s12345_a.tpf
            var near = files.FirstOrDefault()?.Name ?? "";
            int slash = near.LastIndexOfAny(new[] { '\\', '/' });
            var dir = slash >= 0 ? near[..slash] : "";
            int parent = dir.LastIndexOfAny(new[] { '\\', '/' });
            char sep = near.Contains('/') && !near.Contains('\\') ? '/' : '\\';
            name = parent >= 0 ? $"{dir[..(parent + 1)]}{fallbackFolder}{sep}{fileName}" : $"{fallbackFolder}{sep}{fileName}";
        }

        var like = same.FirstOrDefault() ?? files.FirstOrDefault();
        var file = new BinderFile(like?.Flags ?? Binder.FileFlags.Flag1, 0, name, bytes);
        if (like != null)
            file.CompressionType = like.CompressionType;
        internalName = name;

        if (OffsetId(files, same, fileName) is int offsetId)
        {
            file.ID = offsetId;
            int at = files.FindIndex(f => f.ID > offsetId);
            files.Insert(at < 0 ? files.Count : at, file);
            return true;
        }

        if (same.Count > 0)
        {
            var last = same.MaxBy(f => f.ID);
            int id = last.ID + 1;
            // Numbered by position: what follows moves up one
            if (files.Any(f => f.ID == id))
                foreach (var f in files)
                    if (f.ID > last.ID)
                        f.ID++;
            file.ID = id;
            files.Insert(files.IndexOf(last) + 1, file);
            return true;
        }

        // Banded when some kind already starts a band. (One vanilla binder mixes both: SDT sfxbnd_m13 numbers its two
        // textures 33-34 after the effects and its model 200000.)
        // (bandedGame: the game's own files of the kind sit in bands, for a binder that shows none: BB patcheffects)
        bool banded = bandedGame || files.Any(f => f.ID >= Band && f.ID % Band == 0);
        int band = ext switch { ".tpf" => Band, ".flver" or ".flv" => 2 * Band, ".anibnd" => 3 * Band, _ => -1 };
        if (banded && band > 0 && !files.Any(f => f.ID == band))
        {
            file.ID = band;
            int at = files.FindIndex(f => f.ID > band);
            files.Insert(at < 0 ? files.Count : at, file);
            return true;
        }

        file.ID = files.Count > 0 ? files.Max(f => f.ID) + 1 : 0;
        files.Add(file);
        return true;
    }

    /// <summary>
    /// The id a file gets where the kind's ids are its resource ids plus one offset per suffix (at least two files
    /// agreeing, none disagreeing), when that id is free and lands among the kind's own files; null otherwise.
    /// </summary>
    private static int? OffsetId(List<BinderFile> files, List<BinderFile> same, string fileName)
    {
        if (ResourceKey(fileName) is not { } key)
            return null;
        // Only where the kind's ids have gaps: a contiguous run (DS1, DS3, ER, DES) is numbered by order, not by resource
        var ids = same.Select(f => f.ID).OrderBy(i => i).ToList();
        if (ids.Count < 2 || ids[^1] - ids[0] + 1 == ids.Count)
            return null;
        var offsets = same.Select(f => (f, k: ResourceKey(f.Name))).Where(x => x.k is { } k && k.Suffix == key.Suffix)
            .Select(x => x.f.ID - x.k.Value.Id).ToList();
        if (offsets.Count < 1 || offsets.Distinct().Count() != 1)
            return null;
        // Every file of the kind follows the rule, whatever its suffix
        foreach (var group in same.Where(f => ResourceKey(f.Name) != null).GroupBy(f => ResourceKey(f.Name).Value.Suffix))
            if (group.Select(f => f.ID - ResourceKey(f.Name).Value.Id).Distinct().Count() != 1)
                return null;

        int id = key.Id + offsets[0];
        if (id < 0 || files.Any(f => f.ID == id))
            return null;
        // Its neighbours in id order are of its kind (it doesn't land inside another kind's run)
        var before = files.Where(f => f.ID < id).MaxBy(f => f.ID);
        var after = files.Where(f => f.ID > id).MinBy(f => f.ID);
        var ext = Extension(fileName);
        bool inside = (before != null && Extension(before.Name) == ext) || (after != null && Extension(after.Name) == ext);
        return inside ? id : null;
    }

    /// <summary>
    /// A TPF holding one texture named <paramref name="name"/> made from a DDS file, built like <paramref name="template"/>
    /// (one of the game's own sfx TPFs): its platform, encoding, flag 2 and compression, and for console platforms its
    /// texture header's extra fields. <paramref name="format"/> is the TPF format byte.
    /// </summary>
    public static byte[] WrapTexture(byte[] dds, string name, TPF template, byte format, byte flags1 = 0)
    {
        var platform = template?.Platform ?? TPF.TPFPlatform.PC;
        var tpf = new TPF
        {
            Platform = platform,
            Encoding = template?.Encoding ?? 1,
            Flag2 = template?.Flag2 ?? 3,
            Compression = template?.Compression ?? DCX.Type.None,
        };
        var texture = new TPF.Texture(name, format, flags1, StudioCore.Editors.TextureViewer.TextureEncoder.WithGameFourCC(dds), platform);
        // DES, DS1 and DS2 store 0 as the mip count whatever the DDS holds; the later games the DDS's count
        if (template?.Textures.FirstOrDefault() is { Mipmaps: 0 })
            texture.Mipmaps = 0;

        var like = template?.Textures.FirstOrDefault(t => t.Header != null);
        if (texture.Header != null && like != null)
        {
            texture.Header.Unk1 = like.Header.Unk1;
            texture.Header.Unk2 = like.Header.Unk2;
            texture.Header.Unk3 = like.Header.Unk3;
            texture.Header.Remap = like.Header.Remap;
        }
        tpf.Textures.Add(texture);
        return tpf.Write();
    }

    /// <summary>A TPF texture as a DDS file: PC textures are one already, console ones are given their header back.</summary>
    public static byte[] ToDds(TPF tpf, TPF.Texture texture) =>
        tpf.Platform == TPF.TPFPlatform.PC ? texture.Bytes : texture.Headerize();
}
