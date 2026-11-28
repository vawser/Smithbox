using SoulsFormats;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace StudioCore.Editors.FxEditor;

/// <summary>What a file in an sfx binder is, as indexing sorts it.</summary>
public enum FxBinderFileKind
{
    Other,
    /// <summary>An effect (f&lt;id&gt;.fxr / .ffx); <see cref="FxBinderFile.Id"/> is its id.</summary>
    Effect,
    /// <summary>s&lt;id&gt;[_type].tpf; <see cref="FxBinderFile.Key"/> is s88610_a.</summary>
    Texture,
    /// <summary>s&lt;id&gt;.flver / DS2 .flv; key s88300.</summary>
    Model,
    /// <summary>s&lt;id&gt;.anibnd; key s88760.</summary>
    Animation,
    /// <summary>f&lt;id&gt;.ffxreslist (ER, AC6, NR); key the effect's stem (f000620400).</summary>
    ResourceList,
    /// <summary>A per-effect table (.sfxparam: DS2, DS2S).</summary>
    EffectTable,
}

/// <summary>One file of an sfx binder, sorted by <see cref="FxBinderIndex.Classify"/>.</summary>
public sealed record FxBinderFile(BinderFileHeader Header, FxBinderFileKind Kind, string Key, int Id)
{
    public string Name => Header.Name;
}

/// <summary>
/// Reading sfx binders without the editor: which binders to read, opening them, and sorting their files into effects,
/// resources, resource lists and tables. The FX Editor's bank indexes the project through it, and FX Merge reads a
/// mod folder, another project or the game's copy the same way (FX Merge Plan §4). SoulsFormats + BCL only, so the
/// check tools link it.
/// </summary>
public static class FxBinderIndex
{
    /// <summary>The effect files' extension: .ffx in the older games except Bloodborne, else .fxr.</summary>
    public static string EffectExtension(bool ffx, bool bloodborne) => ffx && !bloodborne ? ".ffx" : ".fxr";

    /// <summary>
    /// The binders to read, in path order. With <paramref name="ffx"/> a plain x.ffxbnd is left out when x.ffxbnd.dcx
    /// is there too: DES and DS2 ship some binders twice with the same files, and the .dcx is the one read (DS2S
    /// ships only the .dcx copies).
    /// </summary>
    public static List<string> ReadOrder(IEnumerable<string> paths, bool ffx) => ReadOrder(paths, p => p, ffx);

    public static List<T> ReadOrder<T>(IEnumerable<T> binders, Func<T, string> path, bool ffx)
    {
        var list = binders.OrderBy(path, StringComparer.OrdinalIgnoreCase).ToList();
        if (!ffx)
            return list;
        var set = list.Select(path).ToHashSet(StringComparer.OrdinalIgnoreCase);
        return list.Where(b => !(path(b).EndsWith(".ffxbnd", StringComparison.OrdinalIgnoreCase) && set.Contains(path(b) + ".dcx"))).ToList();
    }

    /// <summary>
    /// Opens a binder: BND4 for the FXR3 games; for the older ones a BND3 (DES, DS1, DS1R) or BND4 (DS2, BB),
    /// compressed or not.
    /// </summary>
    public static BinderReader Open(Memory<byte> bytes, bool ffx)
    {
        if (!ffx)
            return new BND4Reader(bytes);
        if (DCX.Is(bytes))
            bytes = DCX.Decompress(bytes);
        return bytes.Length >= 4 && bytes.Span[..4].SequenceEqual("BND3"u8) ? new BND3Reader(bytes) : new BND4Reader(bytes);
    }

    /// <summary>Every file of the binder, sorted, in binder order.</summary>
    public static List<FxBinderFile> Classify(BinderReader reader, string effectExtension)
    {
        var result = new List<FxBinderFile>(reader.Files.Count);
        foreach (var file in reader.Files)
            result.Add(Classify(file, effectExtension));
        return result;
    }

    public static FxBinderFile Classify(BinderFileHeader file, string effectExtension)
    {
        var name = file.Name;
        if (name.EndsWith(".sfxparam", StringComparison.OrdinalIgnoreCase))
            return new(file, FxBinderFileKind.EffectTable, null, 0);
        if (name.EndsWith(".ffxreslist", StringComparison.OrdinalIgnoreCase))
            return new(file, FxBinderFileKind.ResourceList, Path.GetFileNameWithoutExtension(name.Replace('\\', '/')), 0);
        if (TryParseTexture(name, out var texture))
            return new(file, FxBinderFileKind.Texture, texture, 0);
        if (TryParseAnibnd(name, out var anibnd))
            return new(file, FxBinderFileKind.Animation, anibnd, 0);
        if (TryParseModel(name, out var model))
            return new(file, FxBinderFileKind.Model, model, 0);
        if (TryParseId(name, effectExtension, out var id))
            return new(file, FxBinderFileKind.Effect, null, id);
        return new(file, FxBinderFileKind.Other, null, 0);
    }

    /// <summary>A binder's effects' bytes by internal name.</summary>
    public static Dictionary<string, byte[]> ReadEffects(BinderReader reader, string effectExtension)
    {
        var result = new Dictionary<string, byte[]>(StringComparer.OrdinalIgnoreCase);
        foreach (var file in reader.Files)
            if (file.Name.EndsWith(effectExtension, StringComparison.OrdinalIgnoreCase))
                result[file.Name] = reader.ReadFile(file).ToArray();
        return result;
    }

    /// <summary>f000620400.fxr, or f0000030.ffx with <paramref name="extension"/> ".ffx" (with any folder), to the id.</summary>
    public static bool TryParseId(string internalName, string extension, out int id)
    {
        id = 0;
        var name = Path.GetFileName(internalName.Replace('\\', '/'));
        if (!name.EndsWith(extension, StringComparison.OrdinalIgnoreCase) || name.Length < 2 || name[0] is not ('f' or 'F'))
            return false;
        return int.TryParse(name[1..^extension.Length], out id);
    }

    /// <summary>s88300.flver(.dcx), or DS2's s000010.flv, with any folder, to s88300.</summary>
    public static bool TryParseModel(string internalName, out string name)
    {
        name = Path.GetFileName(internalName.Replace('\\', '/'));
        if (name.EndsWith(".dcx", StringComparison.OrdinalIgnoreCase))
            name = name[..^4];
        if (name.EndsWith(".flver", StringComparison.OrdinalIgnoreCase))
            name = name[..^6];
        else if (name.EndsWith(".flv", StringComparison.OrdinalIgnoreCase))
            name = name[..^4];
        else
            return false;
        return name.Length > 1 && name[0] is 's' or 'S';
    }

    /// <summary>s88760.anibnd(.dcx), with any folder, to s88760.</summary>
    public static bool TryParseAnibnd(string internalName, out string name)
    {
        name = Path.GetFileName(internalName.Replace('\\', '/'));
        if (name.EndsWith(".dcx", StringComparison.OrdinalIgnoreCase))
            name = name[..^4];
        if (!name.EndsWith(".anibnd", StringComparison.OrdinalIgnoreCase))
            return false;
        name = name[..^7];
        return name.Length > 1 && name[0] is 's' or 'S';
    }

    /// <summary>s88610_a.tpf(.dcx), with any folder, to s88610_a.</summary>
    public static bool TryParseTexture(string internalName, out string name)
    {
        name = Path.GetFileName(internalName.Replace('\\', '/'));
        if (name.EndsWith(".dcx", StringComparison.OrdinalIgnoreCase))
            name = name[..^4];
        if (!name.EndsWith(".tpf", StringComparison.OrdinalIgnoreCase))
            return false;
        name = name[..^4];
        return name.Length > 1 && name[0] is 's' or 'S';
    }
}
