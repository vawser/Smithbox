using Andre.IO.VFS;
using SoulsFormats;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;

namespace StudioCore.Editors.EsdEditor;

/// <summary>Where a merge's other side comes from. Saved as an int in the editor settings (P5).</summary>
public enum EsdMergeSourceType
{
    /// <summary>Another project of the same game: the files in its own folder</summary>
    Project = 0,

    /// <summary>A mod's folder: its talk / chr / menu / ezstate ESD files</summary>
    ModFolder = 1,

    /// <summary>One binder or loose .esd(.dcx), matched by its name</summary>
    File = 2
}

/// <summary>One file holding ESDs that the other side has: a binder of them, or a loose .esd</summary>
public class EsdMergeSourceContainer
{
    /// <summary>Its path without .dcx, lower case, for matching (<see cref="EsdMergeSource.KeyOf"/>)</summary>
    public string Key { get; init; }

    /// <summary>m10_00_00_00.talkesdbnd for a binder, c0000 for a loose file</summary>
    public string Name { get; init; }

    /// <summary>Its path in the source, e.g. /script/talk/m10_00_00_00.talkesdbnd.dcx</summary>
    public string Path { get; init; }

    public bool IsBinder { get; init; }

    /// <summary>The source holds it whole, so a vanilla ESD, machine or state it lacks was deleted</summary>
    public bool Whole { get; init; } = true;

    /// <summary>Its ESDs (read on the worker); null if it can't be read</summary>
    public Func<List<EsdMergeEsd>> Read { get; init; }

    public override string ToString() => Path;
}

/// <summary>
/// The other side of an ESD merge: its containers and the problems found reading it
/// (Claude/Documentation/ESD Merge Plan.md §6). Owns the file system of a mod folder or file, so dispose it once the
/// merge is done (Add Files reads from it). No editor dependencies.
/// </summary>
public class EsdMergeSource : IDisposable
{
    /// <summary>The folders ESD files live in (talk and DES loose talk: script; character: chr; menu; DS2: ezstate)</summary>
    public static readonly string[] Roots = { "/script", "/chr", "/menu", "/ezstate" };

    private static readonly Regex EsdFile = new(@"\.(esd|talkesdbnd|chresdbnd|menuesdbnd)(\.dcx)?$", RegexOptions.IgnoreCase);
    private static readonly Regex Dcx = new(@"\.dcx$", RegexOptions.IgnoreCase);

    public EsdMergeSourceType Type { get; init; }

    /// <summary>The project's name, the folder or the file</summary>
    public string Name { get; init; }

    public List<EsdMergeSourceContainer> Containers { get; } = new();

    public List<EsdMergeProblem> Problems { get; } = new();

    /// <summary>Why the source couldn't be used at all, or null</summary>
    public EsdMergeProblem Error { get; init; }

    public bool IsValid => Error == null;

    public VirtualFileSystem FileSystem { get; init; }

    public bool OwnsFileSystem { get; init; }

    public void Dispose()
    {
        if (OwnsFileSystem)
            FileSystem?.Dispose();
        GC.SuppressFinalize(this);
    }

    public static EsdMergeSource Failed(EsdMergeSourceType type, string name, string code, string detail = null) =>
        new() { Type = type, Name = name, Error = new EsdMergeProblem(code, name, detail) };

    /// <summary>/script/talk/M10_00_00_00.talkesdbnd.dcx → /script/talk/m10_00_00_00.talkesdbnd</summary>
    public static string KeyOf(string path)
    {
        var p = "/" + (path ?? "").Replace('\\', '/').TrimStart('/');
        return Dcx.Replace(p, "").ToLowerInvariant();
    }

    /// <summary>An ESD's key in its container: its name without .esd, lower case</summary>
    public static string EsdKeyOf(string name) =>
        Regex.Replace(System.IO.Path.GetFileName((name ?? "").Replace('\\', '/')), @"\.esd(\.dcx)?$", "", RegexOptions.IgnoreCase).ToLowerInvariant();

    public static bool IsEsdFile(string path) => EsdFile.IsMatch(path ?? "");

    /// <summary>The container's display name: the file name without .dcx, and without .esd for a loose file</summary>
    public static string ContainerName(string path)
    {
        var name = Dcx.Replace(System.IO.Path.GetFileName((path ?? "").Replace('\\', '/')), "");
        return name.EndsWith(".esd", StringComparison.OrdinalIgnoreCase) ? name[..^4] : name;
    }

    public static bool IsBinderPath(string path) =>
        !Regex.IsMatch(path ?? "", @"\.esd(\.dcx)?$", RegexOptions.IgnoreCase);

    /// <summary>Every ESD file under <see cref="Roots"/>, one per path (the .dcx when both are there, as the game reads)</summary>
    public static EsdMergeSource FromFileSystem(EsdMergeSourceType type, string name, VirtualFileSystem fs, bool ownsFileSystem)
    {
        var source = new EsdMergeSource { Type = type, Name = name, FileSystem = fs, OwnsFileSystem = ownsFileSystem };
        var paths = new List<string>();

        foreach (var root in Roots)
        {
            try
            {
                paths.AddRange(fs.GetFileNamesMatchingRecursive(root, EsdFile.ToString())
                    .Select(p => "/" + p.Replace('\\', '/').TrimStart('/')));
            }
            catch (Exception)
            {
                // The folder isn't there
            }
        }

        foreach (var group in paths.Where(IsEsdFile).GroupBy(KeyOf))
        {
            var path = group.OrderByDescending(p => p.EndsWith(".dcx", StringComparison.OrdinalIgnoreCase)).First();
            source.Containers.Add(Container(fs, path));
        }

        if (source.Containers.Count == 0)
            source.Problems.Add(new EsdMergeProblem("No_Files", name));

        return source;
    }

    /// <summary>One loose file or binder, matched to this project's container of the same name</summary>
    public static EsdMergeSource FromFile(string path)
    {
        if (string.IsNullOrEmpty(path) || !System.IO.File.Exists(path))
            return Failed(EsdMergeSourceType.File, path ?? "", "Not_Found");

        if (!IsEsdFile(path))
            return Failed(EsdMergeSourceType.File, path, "Not_Esd");

        var folder = System.IO.Path.GetDirectoryName(System.IO.Path.GetFullPath(path));
        var fs = new RealVirtualFileSystem(folder, true);
        var source = new EsdMergeSource { Type = EsdMergeSourceType.File, Name = path, FileSystem = fs, OwnsFileSystem = true };
        source.Containers.Add(Container(fs, "/" + System.IO.Path.GetFileName(path)));
        return source;
    }

    private static EsdMergeSourceContainer Container(VirtualFileSystem fs, string path)
    {
        var isBinder = IsBinderPath(path);
        var name = ContainerName(path);
        return new EsdMergeSourceContainer
        {
            Key = KeyOf(path),
            Name = name,
            Path = path,
            IsBinder = isBinder,
            Read = () =>
            {
                try
                {
                    var data = fs.ReadFile(path);
                    return data == null ? null : ReadContainer(data.Value, isBinder, name);
                }
                catch (Exception)
                {
                    return null;
                }
            }
        };
    }

    /// <summary>
    /// The ESDs of a stored file: a binder's .esd entries (named by entry, without .esd) or the loose file itself
    /// (named <paramref name="looseName"/>). Bytes as the binder holds them (a loose file's as stored). Throws if the
    /// binder can't be read.
    /// </summary>
    public static List<EsdMergeEsd> ReadContainer(Memory<byte> data, bool isBinder, string looseName)
    {
        var list = new List<EsdMergeEsd>();

        if (!isBinder)
        {
            list.Add(new EsdMergeEsd { Name = looseName, Bytes = data.ToArray() });
            return list;
        }

        var raw = DCX.Is(data) ? DCX.Decompress(data) : data;
        var s = raw.Span;
        using IBinder bnd = s.Length >= 4 && s[0] == 'B' && s[1] == 'N' && s[2] == 'D' && s[3] == '4' ? BND4.Read(raw) : BND3.Read(raw);

        foreach (var f in bnd.Files.Where(f => f.Name.EndsWith(".esd", StringComparison.OrdinalIgnoreCase)))
        {
            var entry = System.IO.Path.GetFileName(f.Name.Replace('\\', '/'));
            list.Add(new EsdMergeEsd { Name = System.IO.Path.GetFileNameWithoutExtension(entry), Bytes = f.Bytes.ToArray() });
        }

        return list;
    }

    /// <summary>
    /// A mod folder's root: the folder chosen, its parent or its grandparent, the first with an ESD file under one of
    /// <see cref="Roots"/>. Null if none has.
    /// </summary>
    public static string ResolveModRoot(string chosen)
    {
        if (string.IsNullOrEmpty(chosen) || !Directory.Exists(chosen))
            return null;

        var dir = new DirectoryInfo(chosen);
        for (var depth = 0; depth < 3 && dir != null; depth++, dir = dir.Parent)
        {
            foreach (var root in Roots)
            {
                var folder = System.IO.Path.Combine(dir.FullName, root.TrimStart('/'));
                if (Directory.Exists(folder) && Directory.EnumerateFiles(folder, "*", SearchOption.AllDirectories).Any(IsEsdFile))
                    return dir.FullName;
            }
        }

        return null;
    }
}
