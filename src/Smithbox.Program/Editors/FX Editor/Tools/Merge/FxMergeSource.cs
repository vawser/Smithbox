using Andre.IO.VFS;
using SoulsFormats;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading;

namespace StudioCore.Editors.FxEditor;

/// <summary>Where FX Merge reads the other side from (FX Merge Plan §4). Saved as an int by the panel (P4).</summary>
public enum FxMergeSourceType
{
    /// <summary>Another project of the same game: its folder holds the binders it saved.</summary>
    Project = 0,
    /// <summary>A mod's folder (sfx/ under it, its parent or grandparent).</summary>
    ModFolder = 1,
    /// <summary>One .ffxbnd(.dcx).</summary>
    Binder = 2,
    /// <summary>.fxr / .ffx files (as Export writes), or a folder of them.</summary>
    LooseFiles = 3,
}

/// <summary>
/// Reads merge sides from a file system: the other side from a project or mod folder, a binder or loose files, and the
/// game's (or the project's) copies of a set of binders. Editor-free; the editor builds the mine side from its bank.
/// </summary>
public static class FxMergeSource
{
    private const string BinderPattern = @"(?i)\.ffxbnd(\.dcx)?$";

    /// <summary>
    /// The side held by the given binders of <paramref name="fs"/> (paths as the file system names them), read in
    /// <see cref="FxBinderIndex.ReadOrder(IEnumerable{string}, bool)"/>. A binder that doesn't read is a problem; the rest are read.
    /// </summary>
    public static FxMergeSide ReadBinders(VirtualFileSystem fs, IEnumerable<string> paths, FxMergeFormat format, string name,
        bool whole, CancellationToken token = default, bool resources = true, Func<string, string> sourceOf = null)
    {
        var side = new FxMergeSide { Name = name, Whole = whole };
        foreach (var path in FxBinderIndex.ReadOrder(paths, format.IsFfx))
        {
            token.ThrowIfCancellationRequested();
            try
            {
                var data = fs.ReadFile(path.Replace('\\', '/'));
                if (data == null)
                    continue;
                var key = FxMerge.BinderKey(path);
                side.BinderPaths[key] = path.Replace('\\', '/');
                AddBinder(side, key, FxBinderIndex.Open(data.Value, format.IsFfx), format, resources, sourceOf?.Invoke(path));
            }
            catch (Exception e) when (e is not OperationCanceledException)
            {
                side.Problems.Add(new FxMergeProblem("Unreadable_Binder", path, e.Message));
            }
        }
        return side;
    }

    /// <summary>
    /// One binder into the side: its effects (bytes, reslists), its tables, and (with <paramref name="resources"/>)
    /// each texture, model and anibnd's hash, with <paramref name="source"/> (the binder's file on disk) to read it again.
    /// </summary>
    private static void AddBinder(FxMergeSide side, string key, BinderReader reader, FxMergeFormat format, bool resources = true, string source = null)
    {
        var files = FxBinderIndex.Classify(reader, format.EffectExtension);
        var lists = files.Where(f => f.Kind == FxBinderFileKind.ResourceList).GroupBy(f => f.Key, StringComparer.OrdinalIgnoreCase)
            .ToDictionary(g => g.Key, g => g.First().Header, StringComparer.OrdinalIgnoreCase);
        side.Binders.Add(key);
        foreach (var f in files)
        {
            switch (f.Kind)
            {
                case FxBinderFileKind.Effect:
                    var stem = Path.GetFileNameWithoutExtension(f.Name.Replace('\\', '/'));
                    byte[] list = lists.TryGetValue(stem, out var header) ? reader.ReadFile(header).ToArray() : null;
                    side.Add(f.Id, key, reader.ReadFile(f.Header).ToArray(), stem, list);
                    break;
                case FxBinderFileKind.EffectTable:
                    try
                    {
                        if (!side.Tables.TryGetValue(key, out var tables))
                            side.Tables[key] = tables = new(StringComparer.OrdinalIgnoreCase);
                        tables[f.Name] = Model.FfxEffectTable.Read(reader.ReadFile(f.Header).Span);
                    }
                    catch (Exception e)
                    {
                        side.Problems.Add(new FxMergeProblem("Unreadable_Table", $"{key}:{f.Name}", e.Message));
                    }
                    break;
                case FxBinderFileKind.Texture or FxBinderFileKind.Model or FxBinderFileKind.Animation when resources:
                    var kind = ResourceKind(f.Kind);
                    side.Resources.TryAdd((kind, f.Key.ToLowerInvariant(), key), new FxMergeResource
                    {
                        Kind = kind,
                        Name = f.Key,
                        Binder = key,
                        InternalName = f.Name,
                        Hash = FxMerge.HashOf(reader.ReadFile(f.Header).ToArray()),
                        Source = source,
                    });
                    break;
            }
        }
    }

    /// <summary>The schemas' resource kind of a binder file kind.</summary>
    public static string ResourceKind(FxBinderFileKind kind) => kind switch
    {
        FxBinderFileKind.Texture => "texture",
        FxBinderFileKind.Model => "model",
        _ => "anibnd",
    };

    /// <summary>
    /// The bytes of resources of theirs, read again from their binders on disk (each binder opened once). A resource
    /// whose binder can't be read is left out (the caller reports it).
    /// </summary>
    public static Dictionary<FxMergeResource, byte[]> LoadResources(IEnumerable<FxMergeResource> wanted, FxMergeFormat format)
    {
        var result = new Dictionary<FxMergeResource, byte[]>(ReferenceEqualityComparer.Instance);
        foreach (var group in wanted.Where(r => r.Source != null).GroupBy(r => r.Source, StringComparer.OrdinalIgnoreCase))
        {
            try
            {
                var reader = FxBinderIndex.Open(File.ReadAllBytes(group.Key), format.IsFfx);
                var byName = reader.Files.GroupBy(f => f.Name, StringComparer.OrdinalIgnoreCase).ToDictionary(g => g.Key, g => g.First(), StringComparer.OrdinalIgnoreCase);
                foreach (var r in group)
                    if (byName.TryGetValue(r.InternalName, out var header))
                    {
                        var bytes = reader.ReadFile(header).ToArray();
                        // Only the content that was analysed
                        if (FxMerge.HashOf(bytes) == r.Hash)
                            result[r] = bytes;
                    }
            }
            catch
            {
                // Reported by the caller as not loaded
            }
        }
        return result;
    }

    /// <summary>Every sfx binder path of a file system.</summary>
    public static List<string> FindBinders(VirtualFileSystem fs) =>
        fs.DirectoryExists("/sfx")
            ? fs.GetFileNamesMatchingRecursive("/sfx", BinderPattern).Select(p => p.Replace('\\', '/')).ToList()
            : new();

    /// <summary>
    /// The folder a mod's binders are under: the chosen folder, its parent or grandparent holding one of
    /// <paramref name="expectedBinders"/> (this project's binder paths), else the first holding any sfx binder;
    /// a PS4 dump's <c>Loose/dvdroot_ps4</c> or <c>dvdroot_ps4</c> under the chosen folder is tried too (BB).
    /// Null when none.
    /// </summary>
    public static string ResolveRoot(string chosen, IEnumerable<string> expectedBinders)
    {
        if (string.IsNullOrEmpty(chosen) || !Directory.Exists(chosen))
            return null;
        var candidates = new List<string>();
        for (var dir = new DirectoryInfo(chosen); dir != null && candidates.Count < 3; dir = dir.Parent)
            candidates.Add(dir.FullName);
        foreach (var sub in new[] { Path.Combine("Loose", "dvdroot_ps4"), "dvdroot_ps4" })
            if (Directory.Exists(Path.Combine(chosen, sub)))
                candidates.Insert(0, Path.Combine(chosen, sub));

        var expected = expectedBinders.Select(p => p.Replace('\\', '/').TrimStart('/')).ToList();
        foreach (var c in candidates)
            if (expected.Any(p => File.Exists(Path.Combine(c, p)) || File.Exists(Path.Combine(c, p.EndsWith(".dcx") ? p[..^4] : p + ".dcx"))))
                return c;
        foreach (var c in candidates)
            if (Directory.Exists(Path.Combine(c, "sfx")) && Directory.EnumerateFiles(Path.Combine(c, "sfx"), "*.ffxbnd*", SearchOption.AllDirectories).Any())
                return c;
        return null;
    }

    /// <summary>A project or mod folder: every sfx binder under its root, whole (what its binders lack was removed).</summary>
    public static FxMergeSide FromFolder(FxMergeSourceType type, string chosen, IEnumerable<string> expectedBinders, FxMergeFormat format,
        CancellationToken token = default)
    {
        var root = type == FxMergeSourceType.Project ? chosen : ResolveRoot(chosen, expectedBinders);
        if (root == null || !Directory.Exists(root))
            return Failed(chosen, "No_Binders");
        using var fs = new RealVirtualFileSystem(root, true);
        var paths = FindBinders(fs);
        if (paths.Count == 0)
            return Failed(chosen, "No_Binders");
        var side = ReadBinders(fs, paths, format, Path.GetFileName(root.TrimEnd('\\', '/')), whole: true, token,
            resources: true, sourceOf: p => Path.Combine(root, p.Replace('\\', '/').TrimStart('/')));
        side.Root = root;
        return side;
    }

    /// <summary>
    /// One binder file, matched to this project's binder of the same file name (its path inside the game isn't
    /// stored). Not whole: a binder on its own never removes anything (FX Merge Plan §4).
    /// </summary>
    public static FxMergeSide FromBinder(string file, IEnumerable<string> projectBinders, FxMergeFormat format)
    {
        if (!File.Exists(file))
            return Failed(file, "Not_Found");
        var name = Path.GetFileName(file);
        var match = projectBinders.FirstOrDefault(p => FxMerge.BinderKey(Path.GetFileName(p)) == FxMerge.BinderKey(name));
        var key = FxMerge.BinderKey(match ?? "/sfx/" + name);
        var side = new FxMergeSide { Name = name, Whole = false };
        // Where Add Binder would put it: this project's path for a matched binder, else under /sfx with its own name
        side.BinderPaths[key] = (match ?? "/sfx/" + name).Replace('\\', '/');
        try
        {
            AddBinder(side, key, FxBinderIndex.Open(File.ReadAllBytes(file), format.IsFfx), format, resources: true, source: file);
        }
        catch (Exception e)
        {
            side.Problems.Add(new FxMergeProblem("Unreadable_Binder", file, e.Message));
        }
        if (match == null)
            side.Problems.Add(new FxMergeProblem("Unknown_Binder", name));
        return side;
    }

    /// <summary>
    /// Loose effect files (a folder is searched for them): matched by the id in their name; no binder information,
    /// so changed effects keep mine's binders and added ones need binders picked. Not whole.
    /// </summary>
    public static FxMergeSide FromLooseFiles(IEnumerable<string> paths, FxMergeFormat format)
    {
        var side = new FxMergeSide { Name = "", Whole = false };
        var files = new List<string>();
        foreach (var p in paths)
        {
            if (Directory.Exists(p))
                files.AddRange(Directory.EnumerateFiles(p, "*", SearchOption.AllDirectories));
            else
                files.Add(p);
        }
        side.Name = files.Count == 1 ? Path.GetFileName(files[0]) : $"{files.Count} files";
        foreach (var file in files.OrderBy(f => f, StringComparer.OrdinalIgnoreCase))
        {
            var name = Path.GetFileName(file);
            var plain = name.EndsWith(".dcx", StringComparison.OrdinalIgnoreCase) ? name[..^4] : name;
            if (!(plain.EndsWith(".fxr", StringComparison.OrdinalIgnoreCase) || plain.EndsWith(".ffx", StringComparison.OrdinalIgnoreCase)))
                continue;
            if (!FxBinderIndex.TryParseId(plain, Path.GetExtension(plain), out var id))
            {
                side.Problems.Add(new FxMergeProblem("No_Id", name));
                continue;
            }
            try
            {
                Memory<byte> data = File.ReadAllBytes(file);
                if (DCX.Is(data))
                    data = DCX.Decompress(data);
                var bytes = data.ToArray();
                if (!format.Reads(bytes))
                {
                    side.Problems.Add(new FxMergeProblem("Unreadable_Effect", name));
                    continue;
                }
                side.Add(id, null, bytes, Path.GetFileNameWithoutExtension(plain), null);
            }
            catch (Exception e)
            {
                side.Problems.Add(new FxMergeProblem("Unreadable_Effect", name, e.Message));
            }
        }
        if (side.Effects.Count == 0 && side.Problems.Count == 0)
            side.Problems.Add(new FxMergeProblem("No_Effects", side.Name));
        return side;
    }

    private static FxMergeSide Failed(string subject, string code)
    {
        var side = new FxMergeSide { Name = subject ?? "", Whole = false };
        side.Problems.Add(new FxMergeProblem(code, subject ?? ""));
        side.Failed = true;
        return side;
    }
}
