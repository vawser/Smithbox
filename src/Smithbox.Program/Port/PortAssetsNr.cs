using Andre.Formats;
using SoulsFormats;
using System.Text.RegularExpressions;

namespace StudioCore.Port;

/// <summary>
/// ER assets into an NR project (ER to NR Map Port Plan.md P6; decided 2026-11-29: every ER asset, also the 15% NR
/// ships under the same name, is ported under a new AEG name, and animated assets keep their anibnd).
/// <list type="bullet">
/// <item>Names: each ER model AEGggg_nnn gets AEG{group}_{n} in a group neither the game, the project nor the loaded
/// asset param uses (<see cref="AegGroupFrom"/> up), kept across runs by the manifest (key "ernr-asset|AEGggg_nnn").</item>
/// <item>geombnd: the FLVERs (#200 intact, #201 broken) through <see cref="ErToNrFlver"/> with their materials ported
/// (<see cref="ErToNrMaterials"/>); grass (#1200), anibnd (#400/#401) and other files copied as they are. Binder entry
/// names take the new name and NR's root (W:\CL\data\Target\INTERROOT_win64).</item>
/// <item>Physics: the _l and _h geomhkxbnd copied as they are (hk2018 tagfiles holding their own types, no compendium),
/// entries renamed.</item>
/// <item>Names inside the files: the ER model's own name (AEG004_692) becomes the asset's (AEG900_000) everywhere,
/// as NR's and ER's own assets name their root node, intact body and skeleton after themselves (and the DS3 port
/// renames them): FLVER nodes through the FLVER, the Havok and TAE files by a same-length byte replacement (ASCII and
/// UTF-16, upper and lower case; both names are 10 characters, so no layout changes). Names of other models that
/// ER's files reuse (AEG217_003_L in AEG004_692) are left as they are, so bodies still find their bones.</item>
/// <item>Param: a row per asset (ID group * 1000 + n) built on NR's row of the ER asset's ID where NR has one, else on
/// NR's first row, with every field both paramdefs share set to ER's value (ER's AssetGeometryParam and NR's
/// AssetEnvironmentGeometryParam differ only in their reserved and ray-tracing tail).</item>
/// </list>
/// Depends on SoulsFormats, Andre.Formats and the other ER -> NR porters, so the offline test links this file.
/// </summary>
public sealed class ErToNrAssets
{
    public const int AegGroupFrom = 900;
    public const string ErRoot = @"N:\GR\data\INTERROOT_win64";
    public const string NrRoot = @"W:\CL\data\Target\INTERROOT_win64";

    /// <summary>The asset param's name in NR (as the Param Editor names it and as the regulation file is named).</summary>
    public const string NrAssetParam = "AssetEnvironmentGeometryParam";

    private readonly Func<string, byte[]> ReadEr;
    private readonly ErToNrMaterials Materials;
    private readonly ErToNrFlver Flvers;
    private readonly Dictionary<string, string> Names;
    private readonly HashSet<int> UsedGroups;

    public int AegGroup { get; private set; }

    /// <summary>ER model -> NR asset name, for the models this run ported.</summary>
    public Dictionary<string, string> Assets { get; } = new(StringComparer.OrdinalIgnoreCase);

    public Dictionary<string, int> Notes { get; } = new();

    /// <param name="names">The manifest's names ("ernr-asset|{ER model}" -> NR asset), updated as names are given.</param>
    /// <param name="paramGroups">The AEG groups (row ID / 1000) the loaded asset param has rows in.</param>
    public ErToNrAssets(Func<string, byte[]> readEr, ErToNrMaterials materials, ErToNrFlver flvers, IEnumerable<string> outputPaths,
        IEnumerable<int> paramGroups, Dictionary<string, string> names, int aegGroup)
    {
        ReadEr = readEr;
        Materials = materials;
        Flvers = flvers;
        Names = names;
        UsedGroups = outputPaths.Select(p => Regex.Match(p, @"^/asset/aeg/aeg(\d{3})/", RegexOptions.IgnoreCase)).Where(m => m.Success)
            .Select(m => int.Parse(m.Groups[1].Value)).Concat(paramGroups ?? []).ToHashSet();
        AegGroup = aegGroup >= 0 ? aegGroup : NewGroup();
    }

    private void Note(string text) => Notes[text] = Notes.GetValueOrDefault(text) + 1;

    private static string GeomStem(string asset) => $"/asset/aeg/{asset[..6].ToLowerInvariant()}/{asset.ToLowerInvariant()}";

    /// <summary>
    /// Ports each ER asset model: writes its geombnd and physics binders through <paramref name="write"/>. Models whose
    /// ER geombnd is missing are noted and left out.
    /// </summary>
    public void Port(IEnumerable<string> models, Action<string, byte[]> write, CancellationToken cancel, Action<float> progress = null)
    {
        var list = models.Distinct(StringComparer.OrdinalIgnoreCase).OrderBy(m => m, StringComparer.OrdinalIgnoreCase).ToList();
        int done = 0;
        foreach (var model in list)
        {
            cancel.ThrowIfCancellationRequested();
            progress?.Invoke(done++ / (float)Math.Max(1, list.Count));
            if (!Regex.IsMatch(model, @"^AEG\d{3}_\d{3}$", RegexOptions.IgnoreCase)) { Note("model not named AEGggg_nnn: left out"); continue; }

            var source = GeomStem(model);
            var geomBytes = ReadEr(source + ".geombnd.dcx");
            if (geomBytes == null) { Note("ER geombnd missing: left out"); continue; }

            var asset = AssetName(model);
            var geom = BND4.Read(geomBytes);
            foreach (var f in geom.Files)
            {
                if (f.Name.EndsWith(".flver", StringComparison.OrdinalIgnoreCase))
                {
                    var flver = FLVER2.Read(f.Bytes);
                    foreach (var m in flver.Materials)
                    {
                        var mtd = Materials.Port(m.MTD);
                        if (mtd != null) m.MTD = mtd;
                        foreach (var t in m.Textures.Where(t => !string.IsNullOrEmpty(t.Path))) t.Path = Materials.TexturePath(t.Path);
                    }
                    foreach (var n in flver.Nodes) n.Name = Regex.Replace(n.Name ?? "", Regex.Escape(model), asset.ToUpperInvariant(), RegexOptions.IgnoreCase);
                    Flvers.Convert(flver, Materials.ShaderOf, asset: true);
                    f.Bytes = flver.Write();
                }
                else if (f.Name.EndsWith(".anibnd", StringComparison.OrdinalIgnoreCase))
                {
                    var anibnd = BND4.Read(f.Bytes);
                    foreach (var inner in anibnd.Files)
                    {
                        inner.Name = Rename(inner.Name, model, asset);
                        inner.Bytes = RenameInside(inner.Bytes.ToArray(), model, asset);
                    }
                    f.Bytes = anibnd.Write();
                    Note("animated: anibnd copied (names renamed, animations as they are)");
                }
                else if (f.Name.EndsWith(".hkx", StringComparison.OrdinalIgnoreCase))
                    f.Bytes = RenameInside(f.Bytes.ToArray(), model, asset);
                f.Name = Rename(f.Name, model, asset);
            }
            write(GeomStem(asset) + ".geombnd.dcx", geom.Write());

            foreach (var suffix in new[] { "_l", "_h" })
            {
                var hkx = ReadEr($"{source}{suffix}.geomhkxbnd.dcx");
                if (hkx == null) continue;
                var bnd = BND4.Read(hkx);
                foreach (var f in bnd.Files)
                {
                    f.Name = Rename(f.Name, model, asset);
                    f.Bytes = RenameInside(f.Bytes.ToArray(), model, asset);
                }
                write($"{GeomStem(asset)}{suffix}.geomhkxbnd.dcx", bnd.Write());
            }

            Note(geom.Files.Any(f => f.Name.EndsWith("_1.flver", StringComparison.OrdinalIgnoreCase)) ? "breakable" : "static");
            Assets[model] = asset;
        }
    }

    /// <summary>
    /// An ER binder entry name for the new asset: the model's name (AEG001_003) and its group folder (\AEG001\) replaced,
    /// ER's root changed to NR's.
    /// </summary>
    public static string Rename(string name, string model, string asset)
    {
        var s = Regex.Replace(name ?? "", Regex.Escape(model), asset.ToUpperInvariant(), RegexOptions.IgnoreCase);
        s = Regex.Replace(s, $@"\\{Regex.Escape(model[..6])}\\", $@"\{asset[..6].ToUpperInvariant()}\", RegexOptions.IgnoreCase);
        return Regex.Replace(s, Regex.Escape(ErRoot), NrRoot.Replace("$", "$$"), RegexOptions.IgnoreCase);
    }

    /// <summary>
    /// A file's bytes with the model's name replaced by the asset's, as ASCII and UTF-16LE, upper and lower case, in
    /// place (DCX files decompressed and compressed again with their own type). Both names have the same length
    /// (AEGggg_nnn), so offsets and sizes in the file stay valid.
    /// </summary>
    public static byte[] RenameInside(byte[] data, string model, string asset)
    {
        if (model.Length != asset.Length) throw new ArgumentException("model and asset names must be the same length");
        var dcx = DCX.Is(data);
        DCX.Type type = DCX.Type.None;
        var raw = dcx ? DCX.Decompress(data, out type) : (byte[])data.Clone();
        var changed = false;
        foreach (var (from, to) in new[] { (model.ToUpperInvariant(), asset.ToUpperInvariant()), (model.ToLowerInvariant(), asset.ToLowerInvariant()) })
            foreach (var encoding in new System.Text.Encoding[] { System.Text.Encoding.ASCII, System.Text.Encoding.Unicode })
            {
                var a = encoding.GetBytes(from);
                var b = encoding.GetBytes(to);
                for (int i = raw.AsSpan().IndexOf(a); i >= 0;)
                {
                    b.CopyTo(raw, i);
                    changed = true;
                    var next = raw.AsSpan(i + a.Length).IndexOf(a);
                    i = next < 0 ? -1 : i + a.Length + next;
                }
            }
        if (!changed) return data;
        return dcx ? DCX.Compress(raw, type).ToArray() : raw;
    }

    private string AssetName(string model)
    {
        var key = $"ernr-asset|{model}".ToLowerInvariant();
        if (Names.TryGetValue(key, out var known)) return known;
        var taken = Names.Where(n => n.Key.StartsWith("ernr-asset|") && int.Parse(n.Value[3..6]) == AegGroup).Select(n => int.Parse(n.Value[7..])).ToHashSet();
        if (taken.Count >= 1000)
        {
            AegGroup = NewGroup();
            taken.Clear();
            Note("AEG group full (1000 assets): continued in the next free group");
        }
        var n = 0;
        while (taken.Contains(n)) n++;
        return Names[key] = $"AEG{AegGroup:000}_{n:000}";
    }

    private int NewGroup()
    {
        var mine = Names.Where(n => n.Key.StartsWith("ernr-asset|")).Select(n => int.Parse(n.Value[3..6])).ToHashSet();
        return Enumerable.Range(AegGroupFrom, 1000 - AegGroupFrom).Concat(Enumerable.Range(1, AegGroupFrom - 1))
            .First(g => !UsedGroups.Contains(g) && !mine.Contains(g) && g != AegGroup);
    }

    // ---- params -------------------------------------------------------------------------------------------------

    /// <summary>
    /// The asset rows: per ported asset, NR's row of the ER asset's ID where NR has one (else NR's first row) with ER's
    /// values for every field both have. <paramref name="erRegulation"/> is ER's regulation.bin, <paramref name="erDef"/>
    /// ER's AssetGeometryParam paramdef, <paramref name="nrRowIds"/> the IDs NR's asset param has.
    /// </summary>
    public PortParamPlan BuildParamPlan(byte[] erRegulation, PARAMDEF erDef, IReadOnlyCollection<int> nrRowIds, out string summary)
    {
        var reg = SFUtil.DecryptERRegulation(erRegulation);
        var file = reg.Files.First(f => Path.GetFileNameWithoutExtension(f.Name).Equals(NrAssetParam, StringComparison.OrdinalIgnoreCase));
        var erParam = Param.Read(file.Bytes);
        erParam.ApplyParamdef(erDef);
        var nrIds = nrRowIds.ToHashSet();
        var fallback = nrRowIds.Min();

        var plan = new PortParamPlan { ParamName = NrAssetParam };
        int values = 0, noErRow = 0, onSameId = 0;
        foreach (var (model, asset) in Assets.OrderBy(a => a.Value, StringComparer.OrdinalIgnoreCase))
        {
            var erId = int.Parse(model[3..6]) * 1000 + int.Parse(model[7..10]);
            var row = new PortParamRow
            {
                Id = int.Parse(asset[3..6]) * 1000 + int.Parse(asset[7..10]),
                Name = $"ER {model}",
                TemplateId = nrIds.Contains(erId) ? erId : fallback
            };
            if (nrIds.Contains(erId)) onSameId++;

            var erRow = erParam[erId];
            if (erRow == null) noErRow++;
            else
                foreach (var cell in erRow.Cells)
                {
                    if (cell.Def.InternalType == "dummy8") continue;
                    row.Values[cell.Def.InternalName] = cell.Value;
                    values++;
                }
            plan.Rows.Add(row);
        }
        summary = $"{plan.Rows.Count} rows planned ({onSameId} on NR's row of the same asset, the others on NR row {fallback}), {values} ER values"
            + (noErRow > 0 ? $"; {noErRow} ER assets have no row" : "");
        return plan;
    }
}
