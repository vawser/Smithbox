using SoulsFormats;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;

namespace StudioCore.Editors.MapEditor;

/// <summary>
/// The byte level part of making a variant of an older game's object (DS3, SDT, BB, DS1R: obj/oNNNNNN.objbnd.dcx),
/// Claude/Documentation/Model Variants Plan.md §8. One binder holds the model, collision, animations and the object's
/// own textures, so it is forked in one go. Only SoulsFormats is used, so Claude/Tools/ObjectVariantSurvey compiles
/// this file to check it against every vanilla object.
/// </summary>
public static class ObjectVariantFork
{
    public const string BinderSuffix = ".objbnd.dcx";

    /// <summary>The binder ID and flags of an object's own TPF, the same in all four games.</summary>
    private const int TpfFileId = 100;

    private static readonly Regex ObjectName = new(@"^o(\d{4}|\d{6})$", RegexOptions.IgnoreCase | RegexOptions.Compiled);

    /// <summary>A texture given to the variant under a name of its own.</summary>
    public sealed class TextureFork
    {
        /// <summary>The name the source's model uses (file name without extension).</summary>
        public string OldName { get; init; }

        public string NewName { get; init; }

        /// <summary>The texture's data from outside the object's own TPF; null when the object's own TPF holds it.</summary>
        public TPF.Texture Data { get; init; }

        /// <summary>
        /// Keep the old name in the variant's TPF as well: a material shared with the source (an SDT MTD) names it.
        /// </summary>
        public bool KeepOld { get; init; }
    }

    /// <summary>Whether a name is an object name: o and 6 digits, or 4 in DS1R.</summary>
    public static bool IsObjectName(string name) => name != null && ObjectName.IsMatch(name);

    /// <summary>The object's number, which is its ObjectParam row (o001300 → 1300).</summary>
    public static int Number(string name) => IsObjectName(name) ? int.Parse(name[1..]) : -1;

    /// <summary>The digits an object name of a game has.</summary>
    public static string MakeName(int number, int digits) => "o" + number.ToString().PadLeft(digits, '0');

    public static string PathOf(string name) => $"/obj/{name.ToLowerInvariant()}{BinderSuffix}";

    /// <summary>The texture's name as TPFs hold it: the file name of a texture path, without its extension.</summary>
    public static string TextureName(string path)
    {
        if (string.IsNullOrEmpty(path))
            return "";

        var file = path[(path.LastIndexOfAny(['\\', '/']) + 1)..];
        var dot = file.LastIndexOf('.');
        return dot >= 0 ? file[..dot] : file;
    }

    /// <summary>
    /// The variant's name for a texture: the source's name replaced in it (o331200_01_a → o331201_01_a), else the
    /// variant's name in front (m33_Plant_3_n → o331201_m33_Plant_3_n), which keeps the suffix that tells what it holds.
    /// </summary>
    public static string TextureForkName(string texture, string oldName, string newName)
    {
        return texture.Contains(oldName, StringComparison.OrdinalIgnoreCase)
            ? AssetVariantFork.ReplaceKeepingCase(texture, oldName, newName)
            : $"{newName.ToLowerInvariant()}_{texture}";
    }

    /// <summary>
    /// A texture path naming the variant's copy, in the variant's own tex folder (…\Model\obj\o33\o331201\tex\X.tif;
    /// DS1R has no group folder), where the renderer looks for it too. The root and the extension are kept.
    /// </summary>
    public static string TexturePath(string oldPath, string newTexture, string variant)
    {
        var name = variant.ToLowerInvariant();
        var extension = Path.GetExtension(oldPath[(oldPath.LastIndexOfAny(['\\', '/']) + 1)..]);
        var model = oldPath.IndexOf(@"\model\", StringComparison.OrdinalIgnoreCase);
        var group = name.Length == 7 ? name[..3] + "\\" : "";

        // A path without the usual root (N:\LiveTokyo\...) still needs one the game's tools would have written
        var root = model >= 0 ? oldPath[..(model + 7)] : @"N:\data\Model\";
        return $@"{root}obj\{group}{name}\tex\{newTexture}{extension}";
    }

    public static IBinder ReadBinder(Memory<byte> data)
    {
        var raw = DCX.Is(data) ? DCX.Decompress(data) : data;

        // Read from the original bytes, so the binder writes back with the same DCX
        return raw.Length >= 4 && raw.Span[..4].SequenceEqual("BND3"u8) ? BND3.Read(data) : BND4.Read(data);
    }

    public static byte[] WriteBinder(IBinder binder) => binder is BND3 bnd3 ? bnd3.Write() : ((BND4)binder).Write();

    public static bool IsFlver(BinderFile file) => file.Name.EndsWith(".flver", StringComparison.OrdinalIgnoreCase);
    public static bool IsTpf(BinderFile file) => file.Name.EndsWith(".tpf", StringComparison.OrdinalIgnoreCase);

    /// <summary>The object's own TPF, or null when its binder has none (most objects).</summary>
    public static TPF ReadTpf(IBinder binder)
    {
        var file = binder.Files.FirstOrDefault(IsTpf);
        return file == null ? null : TPF.Read(file.Bytes);
    }

    /// <summary>
    /// The whole fork: the binder renamed (<see cref="RenameBinder" />), its FLVERs pointed at forked MTDs (old short
    /// name → new) and at the forked textures, which go into the variant's own TPF. With neither, nothing but the
    /// object's name changes.
    /// </summary>
    public static byte[] Fork(Memory<byte> objbnd, string oldName, string newName,
        IReadOnlyDictionary<string, string> materials, IReadOnlyList<TextureFork> textures)
    {
        var binder = ReadBinder(objbnd);
        RenameBinder(binder, oldName, newName);

        var textureNames = textures.ToDictionary(t => t.OldName, t => t.NewName, StringComparer.OrdinalIgnoreCase);

        if (materials.Count > 0 || textures.Count > 0)
        {
            foreach (var file in binder.Files.Where(IsFlver))
            {
                var flver = FLVER2.Read(file.Bytes);

                if (Retarget(flver, newName, materials, textureNames))
                    file.Bytes = flver.Write();
            }
        }

        if (textures.Count > 0)
            ForkTextures(binder, newName, textures);

        return WriteBinder(binder);
    }

    /// <summary>
    /// Every entry renamed: names (with the group folder, o33, and SDT's e331200.edge), and the object's name inside
    /// each file, also in the files of a nested binder (anibnd). Texture and material paths are kept: they name files
    /// shared with the source until they are forked. Entries named after another object keep that name.
    /// </summary>
    private static void RenameBinder(IBinder binder, string oldName, string newName)
    {
        foreach (var file in binder.Files)
        {
            file.Name = RenamePath(file.Name, oldName, newName);

            // A TPF holds texture names, which change only with the texture forks
            if (!IsTpf(file))
                file.Bytes = AssetVariantFork.RenameInner(file.Bytes, oldName, newName);
        }
    }

    private static string RenamePath(string path, string oldName, string newName)
    {
        var result = AssetVariantFork.ReplaceKeepingCase(path, oldName, newName);

        if (oldName.Length == 7 && !string.Equals(oldName[..3], newName[..3], StringComparison.OrdinalIgnoreCase))
            result = AssetVariantFork.ReplaceKeepingCase(result, $@"\{oldName[..3]}\", $@"\{newName[..3]}\");

        if (result != null && result.EndsWith(".edge", StringComparison.OrdinalIgnoreCase))
            result = AssetVariantFork.ReplaceKeepingCase(result, "e" + oldName[1..] + ".edge", "e" + newName[1..] + ".edge");

        return result;
    }

    /// <summary>A FLVER's materials pointed at forked MTDs, and every texture slot at a forked texture.</summary>
    private static bool Retarget(FLVER2 flver, string newName, IReadOnlyDictionary<string, string> materials,
        IReadOnlyDictionary<string, string> textures)
    {
        var changed = false;

        foreach (var material in flver.Materials)
        {
            var path = material.MTD ?? "";
            var old = AssetVariantFork.MaterialShortName(path);
            var match = materials.Keys.FirstOrDefault(k => string.Equals(k, old, StringComparison.OrdinalIgnoreCase));

            if (match != null)
            {
                var cut = path.LastIndexOfAny(['\\', '/']) + 1;
                material.MTD = path[..cut] + materials[match] + path[(cut + old.Length)..];
                changed = true;
            }

            foreach (var texture in material.Textures)
            {
                if (textures.TryGetValue(TextureName(texture.Path), out var fork))
                {
                    texture.Path = TexturePath(texture.Path, fork, newName);
                    changed = true;
                }
            }
        }

        return changed;
    }

    /// <summary>
    /// The forked textures in the variant's TPF: its own ones renamed (or copied, when the old name is still needed),
    /// the others added. A binder without a TPF gets one as the game's are: ID 100, named after the object.
    /// </summary>
    private static void ForkTextures(IBinder binder, string newName, IReadOnlyList<TextureFork> textures)
    {
        var file = binder.Files.FirstOrDefault(IsTpf);
        var tpf = file == null ? null : TPF.Read(file.Bytes);

        if (tpf == null)
        {
            var like = textures.FirstOrDefault(t => t.Data != null)
                ?? throw new InvalidDataException("The object has no textures of its own to fork.");

            // Every vanilla object TPF: encoding 1 (2 in DS1R, whose binders are BND3), flag 3
            tpf = new TPF { Platform = like.Data.Platform, Encoding = (byte)(binder is BND3 ? 2 : 1), Flag2 = 3 };
        }

        foreach (var fork in textures)
        {
            var source = fork.Data ?? tpf.Textures.FirstOrDefault(t => string.Equals(t.Name, fork.OldName, StringComparison.OrdinalIgnoreCase))
                ?? throw new InvalidDataException($"The texture {fork.OldName} wasn't found.");

            if (fork.Data == null && !fork.KeepOld)
                source.Name = fork.NewName;
            else
                tpf.Textures.Add(source.CopyAs(fork.NewName));
        }

        var bytes = tpf.Write();

        if (file != null)
        {
            file.Bytes = bytes;
            return;
        }

        var model = binder.Files.First(IsFlver);
        var folder = model.Name[..(model.Name.LastIndexOfAny(['\\', '/']) + 1)];
        var id = TpfFileId;

        while (binder.Files.Any(f => f.ID == id))
            id++;

        var at = binder.Files.FindIndex(f => f.ID > id);
        binder.Files.Insert(at < 0 ? binder.Files.Count : at, new BinderFile(model.Flags, id, $"{folder}{newName.ToLowerInvariant()}.tpf", bytes));
    }

    /// <summary>
    /// Those of the named textures a container holds, by name: an objbnd's own TPF, another binder or a loose TPF, or
    /// a map's texture binder (<paramref name="bdt" /> given), whose files are TPFs named after their texture.
    /// </summary>
    public static Dictionary<string, TPF.Texture> FindTextures(Memory<byte> data, Memory<byte>? bdt, IReadOnlyCollection<string> names)
    {
        var wanted = names.ToHashSet(StringComparer.OrdinalIgnoreCase);
        var found = new Dictionary<string, TPF.Texture>(StringComparer.OrdinalIgnoreCase);

        void Take(TPF tpf)
        {
            foreach (var texture in tpf.Textures.Where(t => wanted.Contains(t.Name)))
                found.TryAdd(texture.Name, texture);
        }

        if (bdt == null && TPF.Is(data.ToArray()))
        {
            Take(TPF.Read(data));
            return found;
        }

        IBinder binder = bdt == null ? ReadBinder(data)
            : data.Span[..4].SequenceEqual("BHF3"u8) ? BXF3.Read(data, bdt.Value) : BXF4.Read(data, bdt.Value);

        // A map binder holds thousands of TPFs, each named after its texture
        foreach (var file in binder.Files.Where(f => f.Name.Contains(".tpf", StringComparison.OrdinalIgnoreCase))
            .Where(f => bdt == null || wanted.Contains(StemOf(f.Name))))
            Take(TPF.Read(file.Bytes));

        return found;
    }

    private static string StemOf(string name)
    {
        var file = name[(name.LastIndexOfAny(['\\', '/']) + 1)..];
        var at = file.IndexOf(".tpf", StringComparison.OrdinalIgnoreCase);
        return at >= 0 ? file[..at] : file;
    }

    /// <summary>
    /// The variant's binder with some of its textures replaced (Colour Shift): every other file, and any edit saved to
    /// the binder since, is kept. Whole textures, not only their data, so undo puts the header back as it was read.
    /// </summary>
    public static byte[] ReplaceTextures(Memory<byte> objbnd, IReadOnlyDictionary<string, TPF.Texture> textures)
    {
        var binder = ReadBinder(objbnd);

        foreach (var file in binder.Files.Where(IsTpf))
        {
            var tpf = TPF.Read(file.Bytes);
            var changed = false;

            for (var i = 0; i < tpf.Textures.Count; i++)
            {
                if (!textures.TryGetValue(tpf.Textures[i].Name, out var texture))
                    continue;

                tpf.Textures[i] = texture.CopyAs(tpf.Textures[i].Name);
                changed = true;
            }

            if (changed)
                file.Bytes = tpf.Write();
        }

        return WriteBinder(binder);
    }
}
