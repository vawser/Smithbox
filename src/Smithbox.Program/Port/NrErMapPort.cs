using Andre.Formats;
using SoulsFormats;
using System.Collections;
using System.Numerics;
using System.Text.Json;
using System.Text.RegularExpressions;

namespace StudioCore.Port;

/// <summary>
/// A whole NR map into an existing ER map (ER to NR Map Port Plan.md §5, NR -> ER): every map piece, collision and
/// asset the NR MSB places, with materials, textures and asset params, at their NR transforms plus the offset. The
/// reverse of <see cref="ErNrMapPort"/>, through the same converters run NR -> ER: <see cref="ErNrFlver"/> with ER's
/// layouts (Assets/Game Port/NR_ER/Layouts.json), <see cref="ErNrMaterials"/>, <see cref="ErNrCollision"/> with
/// NR_ER/HitMaterials.json, <see cref="ErNrAssets"/>; this class reads and writes the files and builds the MSBE parts.
/// Enemies, regions and events are not ported. Reads the input project, writes the output project's folder only.
/// Runs on a background thread. <see cref="DbntErMapPort"/> runs the same stages from DB_NT: it gives its own
/// <see cref="Src"/> and <see cref="ReadSource"/>.
/// </summary>
public class NrErMapPort : MapPort
{
    /// <summary>The source game (NR here).</summary>
    protected virtual ErNrGame Src => ErNrGame.NR;
    private static readonly ErNrGame Dst = ErNrGame.ER;

    /// <summary>A source MSB part, as the port reads it: name, model and transform.</summary>
    protected sealed record SourcePart(string Name, string ModelName, Vector3 Position, Vector3 Rotation, Vector3 Scale, byte HitFilter = 8);

    /// <summary>The source map's parts the port places: map pieces, collisions and assets.</summary>
    protected sealed class SourceMap
    {
        public List<SourcePart> MapPieces = new();
        public List<SourcePart> Collisions = new();
        public List<SourcePart> Assets = new();
    }

    /// <summary>The source map's MSB as <see cref="SourceMap"/> (NR: MSB_NR).</summary>
    protected virtual SourceMap ReadSource(string source)
    {
        var msb = MSB_NR.Read(Input.Read($"/map/mapstudio/{source}.msb.dcx") ?? throw new InvalidOperationException($"{source}.msb.dcx not found in the {Src.Name} project"));
        static SourcePart P(MSB_NR.Part p) => new(p.Name, p.ModelName, p.Position, p.Rotation, p.Scale);
        return new SourceMap
        {
            MapPieces = msb.Parts.MapPieces.Select(P).ToList(),
            Collisions = msb.Parts.Collisions.Select(c => P(c) with { HitFilter = c.HitFilterID }).ToList(),
            Assets = msb.Parts.Assets.Select(P).ToList()
        };
    }

    /// <summary>ER's own FLVER version, which every ported FLVER reads back as.</summary>
    private const int ErFlverVersion = 0x2001A;

    private ErNrMaterials Materials;
    private ErNrFlver Flvers;

    protected override void Execute(CancellationToken cancel)
    {
        var source = Request.SourceMap;
        var target = Request.TargetMap;

        Step("Opening projects", 0);
        var assetFolder = Request.Pair.AssetFolder;
        var layouts = JsonSerializer.Deserialize(File.ReadAllText(Path.Combine(assetFolder, "Layouts.json")), PortJsonContext.Default.NrLayoutConfig);
        layouts.Shaders = new Dictionary<string, NrLayoutDonor>(layouts.Shaders, StringComparer.OrdinalIgnoreCase);
        var hit = JsonSerializer.Deserialize(File.ReadAllText(Path.Combine(assetFolder, "HitMaterials.json")), PortJsonContext.Default.HitMaterialConfig);
        OpenProjects();
        Log.Line($"Input  {Request.Input.ProjectName}: {Request.Input.ProjectPath} over {Request.Input.DataPath}");
        Log.Line($"Output {Request.Output.ProjectName}: {Request.Output.ProjectPath} over {Request.Output.DataPath}");
        Log.Line($"{source} -> {target}, offset {Request.Offset}, clear {Request.ClearTarget}, collision {Request.Collision}, assets {Request.Objects}");
        Log.Line($"Layouts.json: {layouts.Generated}; {layouts.Shaders.Count} ER shaders");

        var nrMsb = ReadSource(source);
        var targetMsbPath = $"/map/mapstudio/{target}.msb.dcx";
        var vanilla = MSBE.Read(Output.ReadVanilla(targetMsbPath) ?? Output.Read(targetMsbPath));
        var msb = MSBE.Read(Output.Read(targetMsbPath));
        Log.Line($"{Src.Name} MSB: {nrMsb.MapPieces.Count} map pieces, {nrMsb.Collisions.Count} collisions, {nrMsb.Assets.Count} assets");

        Flvers = new ErNrFlver(layouts, Dst);
        var folders = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
        Materials = new ErNrMaterials(Src, Dst, ErNrMaterials.ReadAll(Input.Read, folders), ErNrMaterials.ReadAll(Output.Read), folders, Output.Paths, Manifest.AetIds, Manifest.AetGroup);
        Manifest.AetGroup = Materials.AetGroup;

        // Map pieces
        Step("Map pieces", 0.02f);
        var pieceNumbers = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
        var pieceBoxes = new Dictionary<string, (Vector3 Min, Vector3 Max)>(StringComparer.OrdinalIgnoreCase);
        PortPieces(nrMsb, source, target, pieceNumbers, pieceBoxes, cancel);

        // Assets
        var assets = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
        if (Request.Objects)
        {
            Step("Assets", 0.35f);
            assets = PortAssets(nrMsb, cancel);
        }

        // MATBINs into allmaterial, then the AET containers they name
        Step("Materials", 0.55f);
        WriteMatbins();
        Step("Textures", 0.6f);
        var switch2 = Src.Switch2Textures ? new Switch2Textures() : null;
        var written = Materials.WriteTextures(Input.Read, Output.Write, cancel, switch2 == null ? null : switch2.Convert,
            p => { Progress = 0.6f + 0.2f * p; Stage = $"Textures ({p:P0})"; });
        Manifest.AetGroup = Materials.AetGroup;
        Log.Line($"AET: {Materials.Containers.Count} {Src.Name} containers copied as {written} files (with their _l twins), group {Materials.AetGroup:000}");
        LogNotes("Material and texture notes", Materials.Notes);
        if (switch2 != null) LogNotes("Switch 2 texture notes", switch2.Notes);
        LogNotes("Model notes", Flvers.Notes);

        // Collision
        var collisionNumbers = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
        var collision = new ErNrCollision(Src, Dst, hit.Remap);
        if (Request.Collision)
        {
            Step("Collision", 0.8f);
            PortCollision(nrMsb, source, target, collision, collisionNumbers, cancel);
        }

        // MSB
        Step("MSB", 0.92f);
        WriteMsb(nrMsb, vanilla, msb, target, pieceNumbers, collisionNumbers, pieceBoxes, collision.Boxes, assets);
    }

    protected void LogNotes(string title, Dictionary<string, int> notes)
    {
        if (notes.Count == 0) return;
        Log.Line($"{title}:");
        foreach (var (text, count) in notes.OrderByDescending(n => n.Value))
            Log.Line($"  {count,5}  {text}");
    }

    // ---- map pieces ---------------------------------------------------------------------------------------------

    /// <summary>
    /// Each NR map piece model: its binder (FLVER, and grass if it has one) with the entries renamed for the target
    /// (model number, map folder, ER's root), the FLVER converted, in the layout of the target's own binders.
    /// </summary>
    private void PortPieces(SourceMap nrMsb, string source, string target, Dictionary<string, string> numbers,
        Dictionary<string, (Vector3 Min, Vector3 Max)> boxes, CancellationToken cancel)
    {
        var models = nrMsb.MapPieces.Select(p => p.ModelName).Distinct(StringComparer.OrdinalIgnoreCase).OrderBy(m => m).ToList();
        var templatePath = Output.MapPieces(target).FirstOrDefault(p => Output.ReadVanilla(p) != null)
            ?? throw new InvalidOperationException($"{target} has no vanilla map piece to take the binder layout from");

        int done = 0, ported = 0;
        foreach (var model in models)
        {
            cancel.ThrowIfCancellationRequested();
            Progress = 0.02f + 0.33f * done++ / Math.Max(1, models.Count);
            Stage = $"Map pieces ({done}/{models.Count})";

            var sourceStem = $"{source}_{model[1..]}";
            var bytes = Input.Read($"{Input.MapFolder(source)}{sourceStem}.mapbnd.dcx");
            if (bytes == null) { Log.Warn($"{model}: {sourceStem}.mapbnd.dcx not found"); continue; }

            var number = ModelNumber(target, model, n => Output.Exists($"{Output.MapFolder(target)}{target}_{n}.mapbnd.dcx"), numbers.Values);
            numbers[model] = number;
            var newStem = $"{target}_{number}";

            var nrBnd = BND4.Read(bytes);
            var outBnd = BND4.Read(Output.Read(templatePath));
            outBnd.Files = new List<BinderFile>();
            FLVER2 original = null;
            foreach (var f in nrBnd.Files)
            {
                var data = f.Bytes.ToArray();
                if (f.Name.EndsWith(".flver", StringComparison.OrdinalIgnoreCase))
                {
                    original = FLVER2.Read(data);
                    var flver = FLVER2.Read(data);
                    boxes[model] = (flver.Header.BoundingBoxMin, flver.Header.BoundingBoxMax);
                    foreach (var m in flver.Materials)
                    {
                        var mtd = Materials.Port(m.MTD);
                        Materials.PortTextures(m, m.MTD);
                        if (mtd != null) m.MTD = mtd;
                    }
                    foreach (var n in flver.Nodes) n.Name = n.Name?.Replace(sourceStem, newStem, StringComparison.OrdinalIgnoreCase);
                    Flvers.Convert(flver, Materials.ShaderOf, asset: false);
                    PortFlverEr.Normalize(flver);
                    data = flver.Write();
                }
                outBnd.Files.Add(new BinderFile(f.Flags, f.ID, RenameEntry(f.Name, sourceStem, newStem, source, target), data) { CompressionType = f.CompressionType });
            }
            var outPath = $"{Output.MapFolder(target)}{newStem}.mapbnd.dcx";
            Output.Write(outPath, outBnd.Write());

            // Read back: the FLVER is ER's version, every mesh keeps its vertices
            var back = BND4.Read(Output.Read(outPath));
            var backFlver = back.Files.Where(f => f.Name.EndsWith(".flver", StringComparison.OrdinalIgnoreCase)).Select(f => FLVER2.Read(f.Bytes)).FirstOrDefault();
            if (original != null)
                Log.Check(backFlver != null && backFlver.Header.Version == ErFlverVersion && backFlver.Meshes.Count == original.Meshes.Count
                    && backFlver.Meshes.Zip(original.Meshes).All(z => z.First.Vertices.Count == z.Second.Vertices.Count), $"{model} ({newStem}): read back as ER's FLVER with every vertex");
            ported++;
        }
        Log.Line($"Ported {ported} of {models.Count} map piece models");
    }

    /// <summary>
    /// A source map piece binder entry for the target: model stem, map folder and root. ER nests a map's folder in its
    /// area (\map\m30\m30_00_00_00\), as NR does; DB_NT doesn't (\map\m81_00_00_00\).
    /// </summary>
    private string RenameEntry(string name, string sourceStem, string newStem, string source, string target)
    {
        var s = Regex.Replace(name ?? "", Regex.Escape(sourceStem), newStem, RegexOptions.IgnoreCase);
        var targetFolder = $@"\map\{target[..3]}\{target}\";
        s = Regex.Replace(s, $@"\\map\\({Regex.Escape(source[..3])}\\)?{Regex.Escape(source)}\\", targetFolder.Replace("$", "$$"), RegexOptions.IgnoreCase);
        s = Regex.Replace(s, $@"\\{Regex.Escape(source)}\\", $@"\{target}\", RegexOptions.IgnoreCase);
        return ErNrAssets.ChangeRoot(s, Src, Dst);
    }

    // ---- assets -------------------------------------------------------------------------------------------------

    private Dictionary<string, string> PortAssets(SourceMap nrMsb, CancellationToken cancel)
    {
        var models = nrMsb.Assets.Select(p => p.ModelName).Distinct(StringComparer.OrdinalIgnoreCase).ToList();
        Log.Line($"{Src.Name} MSB: {nrMsb.Assets.Count} assets of {models.Count} models");
        var porter = new ErNrAssets(Src, Dst, Input.Read, Materials, Flvers, Output.Paths, Request.AssetParamGroups, Manifest.Models, Manifest.AegGroup);
        porter.Port(models, Output.Write, cancel, p => { Progress = 0.35f + 0.2f * p; Stage = $"Assets ({p:P0})"; });
        Manifest.AegGroup = porter.AegGroup;
        Log.Line($"Ported {porter.Assets.Count} of {models.Count} asset models into AEG group {porter.AegGroup:000}");
        LogNotes("Asset notes", porter.Notes);

        // Each written geombnd reads back with its FLVERs in ER's version
        foreach (var asset in porter.Assets.Values)
        {
            var path = $"/asset/aeg/{asset[..6].ToLowerInvariant()}/{asset.ToLowerInvariant()}.geombnd.dcx";
            var bnd = BND4.Read(Output.Read(path));
            Log.Check(bnd.Files.Where(f => f.Name.EndsWith(".flver", StringComparison.OrdinalIgnoreCase)).All(f => FLVER2.Read(f.Bytes).Header.Version == ErFlverVersion), $"{asset}: FLVERs read back as ER's");
        }

        // The param rows, from the source's params (NR's regulation, DB_NT's gameparam_nt) onto ER's rows; applied
        // through the Param Editor afterwards
        if (porter.Assets.Count > 0)
        {
            var nrReg = Input.Read(Src.ParamBinderPath) ?? throw new InvalidOperationException($"{Src.Name} {Src.ParamBinderPath} not found");
            var erReg = Dst.Regulation(Output.Read("/regulation.bin") ?? throw new InvalidOperationException("ER regulation.bin not found"));
            var erParam = Param.Read(erReg.Files.First(f => Path.GetFileNameWithoutExtension(f.Name).Equals(ErNrAssets.AssetParam, StringComparison.OrdinalIgnoreCase)).Bytes);
            var nrDef = PARAMDEF.XmlDeserialize(Path.Combine(AppContext.BaseDirectory, "Assets", "PARAM", Src.ParamDefFolder, "Defs", Src.AssetParamDef));
            ParamPlan = porter.BuildParamPlan(nrReg, nrDef, erParam.Rows.Select(r => r.ID).ToList(), out var summary);
            Log.Line($"{ErNrAssets.AssetParam}: {summary}. Applied through the Param Editor when the port finishes.");
        }
        return porter.Assets;
    }

    // ---- materials ----------------------------------------------------------------------------------------------

    private void WriteMatbins()
    {
        const string path = "/material/allmaterial.matbinbnd.dcx";
        var bnd = BND4.Read(Output.ReadProjectOnly(path) ?? Output.Read(path));
        var (kept, added, replaced) = Materials.MergeInto(bnd);
        Output.Write(path, bnd.Write());
        Log.Line($"allmaterial: {kept} kept + {added} ported ({replaced} replaced from an earlier run)");

        var back = BND4.Read(Output.Read(path));
        Log.Check(back.Files.Select(f => f.ID).Distinct().Count() == back.Files.Count, "allmaterial: binder ids unique");
        Log.Check(back.Files.Select(f => f.Name).Distinct(StringComparer.OrdinalIgnoreCase).Count() == back.Files.Count, "allmaterial: names unique");
        Log.Check(Materials.Matbins.Values.All(m => back.Files.Any(f => f.Name == m.BinderName)), "allmaterial: every ported MATBIN present");
    }

    // ---- collision ----------------------------------------------------------------------------------------------

    protected void PortCollision(SourceMap nrMsb, string source, string target, ErNrCollision collision, Dictionary<string, string> numbers, CancellationToken cancel)
    {
        var models = nrMsb.Collisions.Select(p => p.ModelName).Distinct(StringComparer.OrdinalIgnoreCase).OrderBy(m => m).ToList();
        var naming = Editors.MapEditor.CollisionEditorNaming.For("ER");
        // l first: ER plays on the l collision (the h is mostly for foot IK); its boxes size the GI bounds, and a model
        // with l or h collision gets its collision part
        var builtAny = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        foreach (var type in new[] { "l", "h" })
        {
            cancel.ThrowIfCancellationRequested();
            var nrBhd = $"{Input.MapFolder(source)}{type}{source[1..]}.hkxbhd";
            var erBhd = $"{Output.MapFolder(target)}{type}{target[1..]}.hkxbhd";
            if (!Input.Exists(nrBhd)) { Log.Warn($"{type}: {Src.Name} {nrBhd} not found"); continue; }
            if (!Output.Exists(erBhd)) { Log.Warn($"{type}: ER {erBhd} not found; {target} gets no {type} collision"); continue; }

            var nrBinder = BXF4.Read(Input.Read(nrBhd), Input.Read(Path.ChangeExtension(nrBhd, ".hkxbdt")));
            var erBinder = BXF4.Read(Output.Read(erBhd), Output.Read(Path.ChangeExtension(erBhd, ".hkxbdt")));
            var existing = erBinder.Files.Select(f => Path.GetFileName(f.Name.Replace('\\', '/'))).ToHashSet(StringComparer.OrdinalIgnoreCase);
            string NumberOf(string model)
            {
                if (numbers.TryGetValue(model, out var known)) return known;
                return numbers[model] = ModelNumber(target, model, n => existing.Contains(naming.FileName(type, target, n)), numbers.Values);
            }

            var r = collision.PortLayer(type, nrBinder, source, erBinder, target, models, NumberOf, cancel);
            erBinder.Write(out byte[] bhd, out byte[] bdt);
            Output.Write(erBhd, bhd);
            Output.Write(Path.ChangeExtension(erBhd, ".hkxbdt"), bdt);
            foreach (var p in r.Problems) Log.Warn(p);
            Log.Line($"{type}: {r.Copied} with {Src.Name}'s shape, {r.Rebuilt} rebuilt from triangles, {r.Failed} failed, into {erBhd}");
            builtAny.UnionWith(r.Built);
        }

        // A collision part needs its collision: models with neither an l nor an h file built get no part
        foreach (var model in numbers.Keys.Where(m => !builtAny.Contains(m)).ToList())
        {
            numbers.Remove(model);
            Log.Warn($"{model}: no l or h collision built, so it gets no collision part");
        }
        LogNotes("Collision notes", collision.Notes);
    }

    // ---- MSB ----------------------------------------------------------------------------------------------------

    protected void WriteMsb(SourceMap nrMsb, MSBE vanilla, MSBE msb, string target, Dictionary<string, string> pieceNumbers,
        Dictionary<string, string> collisionNumbers, Dictionary<string, (Vector3 Min, Vector3 Max)> pieceBoxes,
        Dictionary<string, (Vector3 Min, Vector3 Max)> collisionBoxes, Dictionary<string, string> assets)
    {
        // Templates from the vanilla map (before any clear): parts with no entity ID or entity groups. A map without a
        // part of a kind takes it from another ER map
        static bool Plain(MSBE.Part p) => p.EntityID == 0 && (p.EntityGroupIDs == null || p.EntityGroupIDs.All(g => g == 0));
        var (pieceTemplate, pieceModelTemplate) = Template(vanilla, target, "map piece", m => m.Parts.MapPieces, m => m.Models.MapPieces, p => Plain(p));
        if (pieceTemplate == null) throw new InvalidOperationException("No ER map has a map piece part to copy");
        var (colTemplate, colModelTemplate) = Template(vanilla, target, "collision", m => m.Parts.Collisions, m => m.Models.Collisions, p => Plain(p));
        var (assetTemplate, assetModelTemplate) = Template(vanilla, target, "asset", m => m.Parts.Assets, m => m.Models.Assets, a => Plain(a));

        // An earlier run's parts and models go first, so a re-run replaces them
        var ourModels = pieceNumbers.Values.Select(n => $"m{n}").Concat(collisionNumbers.Values.Select(n => $"h{n}")).Concat(assets.Values).ToHashSet(StringComparer.OrdinalIgnoreCase);
        var portModels = Manifest.Models.Where(m => m.Key.StartsWith(target + "|", StringComparison.OrdinalIgnoreCase))
            .Select(m => $"{m.Key.Split('|')[^1][0]}{m.Value}")
            .Concat(Manifest.Models.Where(m => m.Key.StartsWith(ErNrAssets.AssetKeyPrefix(Src, Dst), StringComparison.OrdinalIgnoreCase)).Select(m => m.Value))
            .Concat(ourModels).ToHashSet(StringComparer.OrdinalIgnoreCase);
        var removed = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        var earlier = RemoveParts(msb, p => portModels.Contains(p.ModelName ?? ""), removed);
        msb.Models.MapPieces.RemoveAll(m => portModels.Contains(m.Name));
        msb.Models.Collisions.RemoveAll(m => portModels.Contains(m.Name));
        msb.Models.Assets.RemoveAll(m => portModels.Contains(m.Name));
        if (earlier > 0) Log.Line($"Removed {earlier} parts of an earlier run");

        var clearedParts = new HashSet<string>(StringComparer.Ordinal);
        if (Request.ClearTarget)
        {
            var vanillaNames = vanilla.Parts.GetEntries().Select(p => p.Name).ToHashSet(StringComparer.Ordinal);
            var cleared = RemoveParts(msb, p => p is not MSBE.Part.Player && vanillaNames.Contains(p.Name), clearedParts);
            removed.UnionWith(clearedParts);
            Log.Line($"Cleared {cleared} vanilla parts (map pieces, collisions, connect collisions, assets, enemies, dummies); player starts kept");
        }
        else
        {
            var restored = RestoreCleared(msb, vanilla, target, out var restoredEvents, out var restoredReferences);
            if (restored + restoredEvents > 0)
                Log.Line($"Restored what an earlier Clear Target removed: {restored} vanilla parts, {restoredEvents} events, {restoredReferences} references");
        }

        var droppedEvents = new List<string>();
        var (events, references) = DropReferences(msb, removed, droppedEvents);
        if (removed.Count > 0) Log.Line($"Removed {events} events that placed a removed part; cleared {references} references to removed parts");
        if (Request.ClearTarget)
            RecordCleared(target, clearedParts, droppedEvents.Where(n => vanilla.Events.GetEntries().Any(e => e.Name == n)));

        var names = msb.Parts.GetEntries().Select(p => p.Name).ToHashSet(StringComparer.OrdinalIgnoreCase);
        string PartName(string model)
        {
            var k = 0;
            while (names.Contains($"{model}_{k:0000}")) k++;
            names.Add($"{model}_{k:0000}");
            return $"{model}_{k:0000}";
        }

        // The template parts' references to the target's own parts mean nothing on a ported part
        var otherNames = vanilla.Parts.GetEntries().Concat(msb.Parts.GetEntries()).Select(p => p.Name).Where(n => n != null).ToHashSet(StringComparer.OrdinalIgnoreCase);

        // Map pieces
        int pieces = 0;
        foreach (var number in pieceNumbers.Values.Distinct())
        {
            var m = (MSBE.Model.MapPiece)pieceModelTemplate.DeepCopy();
            m.Name = $"m{number}";
            m.SibPath = Regex.Replace(pieceModelTemplate.SibPath ?? "", @"m\d{6}", m.Name);
            msb.Models.MapPieces.Add(m);
        }
        foreach (var nr in nrMsb.MapPieces)
        {
            if (!pieceNumbers.TryGetValue(nr.ModelName, out var number)) continue;
            var part = (MSBE.Part.MapPiece)pieceTemplate.DeepCopy();
            Place(part, $"m{number}", PartName($"m{number}"), nr.Position, nr.Rotation, nr.Scale, pieceTemplate.SibPath, otherNames);
            msb.Parts.MapPieces.Add(part);
            pieces++;
        }

        // Collisions
        int collisions = 0;
        if (colTemplate != null && collisionNumbers.Count > 0)
        {
            foreach (var number in collisionNumbers.Values.Distinct())
            {
                var m = (MSBE.Model.Collision)colModelTemplate.DeepCopy();
                m.Name = $"h{number}";
                m.SibPath = Regex.Replace(colModelTemplate.SibPath ?? "", @"h\d{6}", m.Name);
                msb.Models.Collisions.Add(m);
            }
            var hitFilters = new PortHitFilter();
            foreach (var nr in nrMsb.Collisions)
            {
                if (!collisionNumbers.TryGetValue(nr.ModelName, out var number)) continue;
                var part = (MSBE.Part.Collision)colTemplate.DeepCopy();
                Place(part, $"h{number}", PartName($"h{number}"), nr.Position, nr.Rotation, nr.Scale, colTemplate.SibPath, otherNames);
                part.HitFilterID = hitFilters.ToEr(nr.HitFilter);
                msb.Parts.Collisions.Add(part);
                collisions++;
            }
            Log.Line($"Collision parts: {hitFilters.Summary()}");
        }
        else if (Request.Collision && collisionNumbers.Count > 0)
            Log.Warn($"No ER map has a collision part to copy; no collision parts added");

        // Assets: one per source asset part of a ported model
        int assetParts = 0;
        if (assets.Count > 0 && assetTemplate == null)
            Log.Warn($"No ER map has an asset part to copy; no asset parts added");
        else if (assets.Count > 0)
        {
            foreach (var asset in assets.Values.Distinct())
            {
                var m = (MSBE.Model.Asset)assetModelTemplate.DeepCopy();
                m.Name = asset;
                m.SibPath = Regex.Replace(assetModelTemplate.SibPath ?? "", @"AEG\d{3}_\d{3}", asset, RegexOptions.IgnoreCase)
                    .Replace($@"\{assetTemplate.ModelName[..6]}\", $@"\{asset[..6]}\", StringComparison.OrdinalIgnoreCase);
                msb.Models.Assets.Add(m);
            }
            foreach (var nr in nrMsb.Assets)
            {
                if (!assets.TryGetValue(nr.ModelName, out var asset)) continue;
                var part = (MSBE.Part.Asset)assetTemplate.DeepCopy();
                Place(part, asset, PartName(asset), nr.Position, nr.Rotation, nr.Scale, null, otherNames);
                part.SibPath = Regex.Replace(assetTemplate.SibPath ?? "", @"AEG\d{3}_\d{3}", asset, RegexOptions.IgnoreCase);
                msb.Parts.Assets.Add(part);
                assetParts++;
            }
        }

        // GI: one EnvMap box around the collision (else the map pieces), as the other ports add
        var fromCollision = collisionBoxes.Count > 0;
        var placed = fromCollision
            ? nrMsb.Collisions.Where(p => collisionNumbers.ContainsKey(p.ModelName) && collisionBoxes.ContainsKey(p.ModelName))
                .Select(p => (p.Position + Request.Offset, p.Rotation, p.Scale, collisionBoxes[p.ModelName].Min, collisionBoxes[p.ModelName].Max)).ToList()
            : nrMsb.MapPieces.Where(p => pieceNumbers.ContainsKey(p.ModelName) && pieceBoxes.ContainsKey(p.ModelName))
                .Select(p => (p.Position + Request.Offset, p.Rotation, p.Scale, pieceBoxes[p.ModelName].Min, pieceBoxes[p.ModelName].Max)).ToList();
        if (placed.Count > 0)
        {
            var (min, max) = ErNrMapPort.Bounds(placed, 30, 2000);
            Log.Line($"EnvMap bounds from the {(fromCollision ? "collision" : "map piece")} parts ({placed.Count})");
            AddEnvMapBox(msb, vanilla, target, min, max);
        }

        var path = $"/map/mapstudio/{target}.msb.dcx";
        Output.Write(path, msb.Write());
        Log.Line($"MSB: {pieces} map piece parts, {collisions} collision parts, {assetParts} asset parts added, at the {Src.Name} positions + {Request.Offset}");

        // Read back
        var back = MSBE.Read(Output.Read(path));
        Log.Check(back.Parts.MapPieces.Count(p => ourModels.Contains(p.ModelName)) == pieces, "MSB: every ported map piece part");
        Log.Check(back.Parts.Collisions.Count(p => ourModels.Contains(p.ModelName)) == collisions, "MSB: every ported collision part");
        Log.Check(back.Parts.Assets.Count(p => ourModels.Contains(p.ModelName)) == assetParts, "MSB: every ported asset part");
        Log.Check(back.Models.Assets.Count(m => ourModels.Contains(m.Name)) == assets.Values.Distinct().Count(), "MSB: every ported asset model");
        Log.Check(back.Parts.GetEntries().Select(p => p.Name).Distinct().Count() == back.Parts.GetEntries().Count(), "MSB: part names unique");
        Log.Check(back.Parts.Players.Count == vanilla.Parts.Players.Count || !Request.ClearTarget, "MSB: player starts kept");
        var ours = back.Parts.GetEntries().Where(p => ourModels.Contains(p.ModelName ?? "")).ToList();
        Log.Check(ours.All(p => p.EntityID == 0 && (p.EntityGroupIDs == null || p.EntityGroupIDs.All(g => g == 0))), "MSB: ported parts have no entity ID or entity groups");
        Log.Check(ours.All(p => p.GetType().GetProperties().Select(x => x.GetValue(p)).OfType<MSBE.Part.DisplayDataStruct>()
            .All(d => d.UseAltGroups == 0 && d.DisplayGroups.All(g => g == 0) && d.DrawGroups.All(g => g == 0) && d.AltDisplayGroups.All(g => g == 0) && d.AltDrawGroups.All(g => g == 0))),
            "MSB: ported parts have no groups");
        Log.Check(ours.All(p => p.Name.EndsWith($"_{p.InstanceID:0000}")) && ours.GroupBy(p => (p.ModelName, p.InstanceID)).All(g => g.Count() == 1),
            "MSB: ported parts' instance IDs match their names and are unique per model");
    }

    /// <summary>
    /// A part to copy, and its model: the target's vanilla MSB first (a plain part if it has one), else the first other
    /// ER map's vanilla MSB that has a part of the kind. (null, null) if no ER map has one.
    /// </summary>
    private (TPart Part, TModel Model) Template<TPart, TModel>(MSBE vanilla, string target, string kind,
        Func<MSBE, List<TPart>> parts, Func<MSBE, List<TModel>> models, Func<TPart, bool> plain)
        where TPart : MSBE.Part where TModel : MSBE.Model
    {
        (TPart, TModel) From(MSBE m)
        {
            var part = parts(m).FirstOrDefault(plain) ?? parts(m).FirstOrDefault();
            var model = part == null ? null : models(m).FirstOrDefault(x => x.Name == part.ModelName);
            return part != null && model != null ? (part, model) : (null, null);
        }

        var own = From(vanilla);
        if (own.Item1 != null) return own;
        foreach (var map in Output.Maps().Where(m => m != target))
        {
            var bytes = Output.ReadVanilla($"/map/mapstudio/{map}.msb.dcx");
            if (bytes == null) continue;
            var other = From(MSBE.Read(bytes));
            if (other.Item1 == null) continue;
            Log.Line($"{target} places no {kind} part: the template part is {other.Item1.Name} of {map}");
            return other;
        }
        return (null, null);
    }

    /// <summary>
    /// A ported part: model, name and the instance it gives, the NR transform plus the offset, no entity ID or entity
    /// groups, no draw, display or alternate groups (ER draws a part with no draw groups everywhere; Game Port.md
    /// §2.2), and no references to the target's own parts that the template part carried.
    /// </summary>
    private void Place(MSBE.Part part, string model, string name, Vector3 position, Vector3 rotation, Vector3 scale, string sibTemplate, HashSet<string> otherNames)
    {
        part.Name = name;
        part.ModelName = model;
        if (InstanceFromName(name) is { } instance) part.InstanceID = instance;
        part.SibPath = Regex.Replace(sibTemplate ?? "", @"[mh]\d{6}", model);
        part.Position = position + Request.Offset;
        part.Rotation = rotation;
        part.Scale = scale;
        part.EntityID = 0;
        if (part.EntityGroupIDs != null) Array.Clear(part.EntityGroupIDs);
        foreach (var prop in part.GetType().GetProperties())
        {
            if (prop.GetValue(part) is MSBE.Part.DisplayDataStruct display)
            {
                foreach (var groups in new[] { display.DisplayGroups, display.AltDisplayGroups, display.AltDisplayGroupsMask,
                             display.DrawGroups, display.AltDrawGroups, display.AltDrawGroupsMask })
                    if (groups != null) Array.Clear(groups);
                display.UseAltGroups = 0;
                display.NoAltGroupMerge = 0;
            }
            else if (prop.GetValue(part) is MSBE.Part.DisplayGroupStruct displayGroup)
            {
                displayGroup.Condition = -1; // none: 0 would be group 0
                if (displayGroup.DispGroups != null) Array.Clear(displayGroup.DispGroups);
            }
        }
        ErNrMapPort.ClearReferences(part, otherNames, 0);
    }

    /// <summary>
    /// An EnvironmentMapEffectBox around the whole ported map, so ER's GI applies to it: a copy of the target's largest
    /// vanilla box with its volume ID, under a free 10-character Env_BoxNNN name (as the DS3 port adds one).
    /// </summary>
    private void AddEnvMapBox(MSBE msb, MSBE vanilla, string target, Vector3 min, Vector3 max)
    {
        var key = $"{target}|envbox".ToLowerInvariant();
        if (Manifest.Models.TryGetValue(key, out var earlierName))
            msb.Regions.EnvironmentMapEffectBoxes.RemoveAll(r => r.Name == earlierName);

        var template = vanilla.Regions.EnvironmentMapEffectBoxes
            .Where(r => r.Shape is MSB.Shape.Box && r.Name?.Length == 10)
            .OrderByDescending(r => r.Shape is MSB.Shape.Box b ? (double)b.Width * b.Depth * b.Height : 0)
            .FirstOrDefault();
        if (template == null) { Log.Warn($"{target} has no vanilla EnvMapEffectBox to copy; the ported map gets no GI"); return; }
        var templateId = template.EnvMapNumber >= 0 ? template.EnvMapNumber : short.Parse(template.Name[7..]);

        var names = msb.Regions.GetEntries().Select(r => r.Name).ToHashSet(StringComparer.Ordinal);
        var name = earlierName != null && !names.Contains(earlierName) ? earlierName : null;
        for (int n = 999; name == null && n >= 0; n--)
            if (!names.Contains($"Env_Box{n:000}")) name = $"Env_Box{n:000}";
        if (name == null) { Log.Warn($"{target}: no free Env_BoxNNN name; the ported map gets no GI"); return; }

        var box = (MSBE.Region.EnvironmentMapEffectBox)template.DeepCopy();
        box.Name = name;
        box.EnvMapNumber = (short)templateId;
        var size = max - min;
        box.Shape = new MSB.Shape.Box(size.X, size.Z, size.Y);
        box.Position = new Vector3((min.X + max.X) / 2, min.Y, (min.Z + max.Z) / 2);
        box.Rotation = Vector3.Zero;
        msb.Regions.EnvironmentMapEffectBoxes.Add(box);
        Manifest.Models[key] = name;
        Log.Line($"EnvMap box {name}: GI volume {templateId} of {template.Name}, over {size.X:0} x {size.Y:0} x {size.Z:0} m at {box.Position}");
    }

    private static int RemoveParts(MSBE msb, Func<MSBE.Part, bool> match, HashSet<string> removed)
    {
        int Remove<T>(List<T> list) where T : MSBE.Part
        {
            foreach (var p in list.Where(p => match(p))) removed.Add(p.Name);
            return list.RemoveAll(p => match(p));
        }
        return Remove(msb.Parts.MapPieces) + Remove(msb.Parts.Collisions) + Remove(msb.Parts.ConnectCollisions) + Remove(msb.Parts.Assets)
            + Remove(msb.Parts.Enemies) + Remove(msb.Parts.DummyAssets) + Remove(msb.Parts.DummyEnemies);
    }

    /// <summary>
    /// The MSB writer resolves every part name and throws on a missing one: events whose own part is gone are removed,
    /// and every other string property (or string array entry) on parts, regions and events that names a removed part
    /// is cleared.
    /// </summary>
    private static (int Events, int References) DropReferences(MSBE msb, HashSet<string> removed, List<string> droppedEvents)
    {
        if (removed.Count == 0) return (0, 0);
        int events = 0;
        foreach (var list in msb.Events.GetType().GetProperties().Where(p => typeof(IList).IsAssignableFrom(p.PropertyType)).Select(p => (IList)p.GetValue(msb.Events)).Where(l => l != null))
            foreach (var e in list.Cast<MSBE.Event>().Where(e => e.PartName != null && removed.Contains(e.PartName)).ToList())
            {
                list.Remove(e);
                droppedEvents.Add(e.Name);
                events++;
            }

        int references = 0;
        foreach (var entry in msb.Parts.GetEntries().Cast<object>().Concat(msb.Regions.GetEntries()).Concat(msb.Events.GetEntries()))
            references += ErNrMapPort.ClearReferences(entry, removed, 0);
        return (events, references);
    }
}
