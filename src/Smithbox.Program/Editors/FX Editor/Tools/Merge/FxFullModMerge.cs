using SoulsFormats;
using StudioCore.Editors.FxEditor.Model;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;

namespace StudioCore.Editors.FxEditor;

/// <summary>A conflict the Full Mod merge has to resolve: one sfx binder entry both mods changed differently.</summary>
public sealed class FxFullModConflict
{
    /// <summary>"binder entry" path, as the binder merge names entries.</summary>
    public string InternalPath { get; init; }

    /// <summary>Both_Changed or Both_Added (effects); Resource_Changed / Resource_Added (textures, models, anibnds).</summary>
    public string Reason { get; init; }

    public string ExistingValue { get; init; }
    public string IncomingValue { get; init; }
}

/// <summary>How an sfx binder entry was merged, for the summary.</summary>
public enum FxFullModOutcome
{
    /// <summary>The later mod's copy is the game's, or the same content as the earlier result: the earlier kept.</summary>
    KeptEarlier,
    /// <summary>The earlier result is the game's: the later mod's change taken.</summary>
    TookLater,
    /// <summary>ffxreslists both changed: the lines of both (a resource list only ever needs more).</summary>
    Unioned,
    /// <summary>A conflict, decided by the caller.</summary>
    Conflict,
}

/// <summary>
/// FX Merge for the Param Editor's Full Mod merge (Claude/Documentation/FX Merge Plan.md §8, P6): an entry of an
/// effect binder (.ffxbnd) that two mods hold differently is merged three-way against the game's copy of that entry,
/// instead of being a whole-entry conflict. Effects compare with the D3 ladder (bytes, then the layout-free form, then
/// the model), so a mod that ships an effect unchanged, or saved by another tool, isn't a conflict; whole effects
/// only (D1). ffxreslists are unioned. Never removes (a later mod leaving something out isn't asking for it to go).
/// SoulsFormats + the FX model only.
/// </summary>
public static class FxFullModMerge
{
    /// <summary>An effect binder by its path in the mod (sfx/…/x.ffxbnd, DCX or not).</summary>
    public static bool IsSfxBinder(string relativePath)
    {
        if (string.IsNullOrWhiteSpace(relativePath))
            return false;
        var p = relativePath.Replace('\\', '/').ToLowerInvariant().TrimStart('/');
        return (p.StartsWith("sfx/") || p.Contains("/sfx/")) && (p.EndsWith(".ffxbnd") || p.EndsWith(".ffxbnd.dcx"));
    }

    public static bool IsEffectEntry(string name, FxMergeFormat format) =>
        name != null && name.EndsWith(format.EffectExtension, StringComparison.OrdinalIgnoreCase);

    public static bool IsResourceList(string name) => name != null && name.EndsWith(".ffxreslist", StringComparison.OrdinalIgnoreCase);

    /// <summary>
    /// The merge format of a game for the Full Mod merge: no schema is needed for bytes and the layout-free form; the
    /// model step needs one and is skipped without (FxMergeFormat.ModelSame then says "different").
    /// </summary>
    public static FxMergeFormat FormatFor(string game, FxrSchema fxrSchema = null, FfxSchema ffxSchema = null) => game switch
    {
        "DES" or "DS2" or "DS2S" => new FxMergeFormat(FxFormat.Dlse, ffxSchema, Enum.Parse<FfxGame>(game)),
        "DS1" or "DS1R" or "BB" => new FxMergeFormat(FxFormat.Fxr1, ffxSchema, Enum.Parse<FfxGame>(game)),
        _ => Enum.TryParse<FxrGame>(game, out var g) ? new FxMergeFormat(fxrSchema, g) : null,
    };

    /// <summary>
    /// Merges one entry the two sides hold differently. <paramref name="vanilla"/> is the game's copy of the entry
    /// (null when the game has none: two-way). <paramref name="takeTheirs"/> decides a conflict (true: the later mod's).
    /// <paramref name="merged"/> is the bytes to keep (the earlier result's object when it is kept). False when the
    /// entry isn't one this merge knows (the caller's own rules apply then).
    /// </summary>
    public static bool TryMergeEntry(byte[] existing, byte[] incoming, FxVanillaBinder vanillaBinder, string name, string internalPath,
        FxMergeFormat format, Func<FxFullModConflict, bool> takeTheirs, out byte[] merged, out FxFullModOutcome outcome)
    {
        merged = existing;
        outcome = FxFullModOutcome.KeptEarlier;
        if (format == null || name == null)
            return false;
        var vanilla = vanillaBinder?.Bytes.GetValueOrDefault(name);
        var vanillaHash = vanillaBinder?.Hashes.GetValueOrDefault(name);

        if (IsResourceList(name))
        {
            if (Same(incoming, existing) || vanilla != null && Same(incoming, vanilla))
                return true;
            if (vanilla != null && Same(existing, vanilla))
            {
                merged = incoming;
                outcome = FxFullModOutcome.TookLater;
                return true;
            }
            merged = Union(existing, incoming);
            outcome = FxFullModOutcome.Unioned;
            return true;
        }

        bool effect = IsEffectEntry(name, format);
        bool resource = FxBinderIndex.TryParseTexture(name, out _) || FxBinderIndex.TryParseModel(name, out _) || FxBinderIndex.TryParseAnibnd(name, out _);
        if (!effect && !resource)
            return false;

        // Effects by the D3 ladder; resources by content (against the game's by hash)
        bool inGame = effect ? vanilla != null : vanillaHash != null;
        bool IsGame(byte[] b) => effect ? format.Same(b, vanilla) : FxMerge.HashOf(b) == vanillaHash;
        bool Equal(byte[] a, byte[] b) => effect ? format.Same(a, b) : Same(a, b);

        if (Equal(incoming, existing) || inGame && IsGame(incoming))
            return true;
        if (inGame && IsGame(existing))
        {
            merged = incoming;
            outcome = FxFullModOutcome.TookLater;
            return true;
        }

        outcome = FxFullModOutcome.Conflict;
        var conflict = new FxFullModConflict
        {
            InternalPath = internalPath,
            Reason = effect ? (inGame ? "Both_Changed" : "Both_Added") : (inGame ? "Resource_Changed" : "Resource_Added"),
            ExistingValue = Describe(existing, effect, format),
            IncomingValue = Describe(incoming, effect, format),
        };
        if (takeTheirs(conflict))
            merged = incoming;
        return true;
    }

    private static bool Same(byte[] a, byte[] b) => a.AsSpan().SequenceEqual(b);

    /// <summary>The earlier list's lines, then the later's lines it lacks (CRLF, as the build tool writes them).</summary>
    public static byte[] Union(byte[] existing, byte[] incoming)
    {
        static List<string> Lines(byte[] b) => Encoding.ASCII.GetString(b).Split("\r\n", StringSplitOptions.RemoveEmptyEntries).ToList();
        var lines = Lines(existing);
        var present = new HashSet<string>(lines, StringComparer.OrdinalIgnoreCase);
        foreach (var l in Lines(incoming))
            if (present.Add(l))
                lines.Add(l);
        return Encoding.ASCII.GetBytes(string.Concat(lines.Select(l => l + "\r\n")));
    }

    /// <summary>A side for the conflict table: an effect's id and size; a resource's size.</summary>
    private static string Describe(byte[] bytes, bool effect, FxMergeFormat format)
    {
        if (effect)
        {
            try
            {
                var id = FfxEffectFile.GetId(format.Read(bytes));
                return $"f{id} ({bytes.Length:N0} bytes)";
            }
            catch
            {
                return $"({bytes.Length:N0} bytes, unreadable)";
            }
        }
        return $"{bytes.Length:N0} bytes";
    }

    /// <summary>
    /// The file id an entry added to an effect binder gets when its own id is taken there: effects the next after
    /// the binder's last effect, ffxreslists the next after its last list, anything else the next after the highest
    /// id, moved up until free. Two mods adding different effects both take the next free id after the vanilla ones,
    /// so the later one's would sit on the earlier one's (FX.md §2.1: effects take the next id after the last FXR).
    /// </summary>
    public static int FreeIdFor(List<BinderFile> files, BinderFile added, FxMergeFormat format)
    {
        var taken = files.Select(f => f.ID).ToHashSet();
        if (!taken.Contains(added.ID))
            return added.ID;
        IEnumerable<BinderFile> kind = IsEffectEntry(added.Name, format) ? files.Where(f => IsEffectEntry(f.Name, format))
            : IsResourceList(added.Name) ? files.Where(f => IsResourceList(f.Name))
            : files;
        int id = (kind.Any() ? kind.Max(f => f.ID) : files.Max(f => f.ID)) + 1;
        while (taken.Contains(id))
            id++;
        return id;
    }

    /// <summary>
    /// The game's copy of an sfx binder, read once per binder: effects' and lists' bytes, and every entry's hash (a
    /// binder's textures can be hundreds of MB, so only their hashes are kept).
    /// </summary>
    public static FxVanillaBinder ReadVanilla(byte[] binderBytes, FxMergeFormat format)
    {
        var reader = FxBinderIndex.Open(binderBytes, format.IsFfx);
        var result = new FxVanillaBinder();
        foreach (var f in reader.Files)
        {
            var bytes = reader.ReadFile(f).ToArray();
            result.Hashes.TryAdd(f.Name, FxMerge.HashOf(bytes));
            if (IsEffectEntry(f.Name, format) || IsResourceList(f.Name))
                result.Bytes.TryAdd(f.Name, bytes);
        }
        return result;
    }
}

/// <summary>The game's copy of an sfx binder for the Full Mod merge (see <see cref="FxFullModMerge.ReadVanilla"/>).</summary>
public sealed class FxVanillaBinder
{
    public readonly Dictionary<string, byte[]> Bytes = new(StringComparer.OrdinalIgnoreCase);
    public readonly Dictionary<string, string> Hashes = new(StringComparer.OrdinalIgnoreCase);
}
