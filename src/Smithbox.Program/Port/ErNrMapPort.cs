using Andre.Formats;
using SoulsFormats;
using System.Collections;
using System.Numerics;
using System.Reflection;
using System.Text.Json;
using System.Text.RegularExpressions;

namespace StudioCore.Port;

/// <summary>
/// A whole ER map into an existing NR map (ER to NR Map Port Plan.md P7): every map piece, collision and asset the ER
/// MSB places, with materials, textures and asset params, at their ER transforms plus the offset. The stages are the
/// ER/NR porters run ER -> NR: <see cref="ErNrFlver"/> (P2), <see cref="ErNrMaterials"/> (P3/P4),
/// <see cref="ErNrCollision"/> (P5), <see cref="ErNrAssets"/> (P6); this class reads and writes the files and
/// builds the MSB_NR parts. Enemies, regions and events are not ported. Reads the input project, writes the output
/// project's folder only. Runs on a background thread.
/// </summary>
public sealed class ErNrMapPort : MapPort
{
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
        Log.Line($"Layouts.json: {layouts.Generated}; {layouts.Shaders.Count} NR shaders");

        var erMsb = MSBE.Read(Input.Read($"/map/mapstudio/{source}.msb.dcx") ?? throw new InvalidOperationException($"{source}.msb.dcx not found in the ER project"));
        var targetMsbPath = $"/map/mapstudio/{target}.msb.dcx";
        var vanilla = MSB_NR.Read(Output.ReadVanilla(targetMsbPath) ?? Output.Read(targetMsbPath));
        var msb = MSB_NR.Read(Output.Read(targetMsbPath));
        Log.Line($"ER MSB: {erMsb.Parts.MapPieces.Count} map pieces, {erMsb.Parts.Collisions.Count} collisions, {erMsb.Parts.Assets.Count} assets");

        Flvers = new ErNrFlver(layouts, ErNrGame.NR);
        var folders = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
        Materials = new ErNrMaterials(ErNrGame.ER, ErNrGame.NR, ErNrMaterials.ReadAll(Input.Read, folders), ErNrMaterials.ReadAll(Output.Read), folders, Output.Paths, Manifest.AetIds, Manifest.AetGroup);
        Manifest.AetGroup = Materials.AetGroup;

        // Map pieces
        Step("Map pieces", 0.02f);
        var pieceNumbers = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
        var pieceBoxes = new Dictionary<string, (Vector3 Min, Vector3 Max)>(StringComparer.OrdinalIgnoreCase);
        PortPieces(erMsb, source, target, pieceNumbers, pieceBoxes, cancel);

        // Assets
        var assets = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
        if (Request.Objects)
        {
            Step("Assets", 0.35f);
            assets = PortAssets(erMsb, cancel);
        }

        // MATBINs into allmaterial, then the AET containers they name
        Step("Materials", 0.55f);
        WriteMatbins();
        Step("Textures", 0.6f);
        var written = Materials.WriteTextures(Input.Read, Output.Write, cancel);
        Manifest.AetGroup = Materials.AetGroup;
        Log.Line($"AET: {Materials.Containers.Count} ER containers copied as {written} files (with their _l twins), group {Materials.AetGroup:000}");
        LogNotes("Material and texture notes", Materials.Notes);
        LogNotes("Model notes", Flvers.Notes);

        // Collision
        var collisionNumbers = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
        var collision = new ErNrCollision(ErNrGame.ER, ErNrGame.NR, hit.Remap);
        if (Request.Collision)
        {
            Step("Collision", 0.8f);
            PortCollision(erMsb, source, target, collision, collisionNumbers, cancel);
        }

        // MSB
        Step("MSB", 0.92f);
        WriteMsb(erMsb, vanilla, msb, target, pieceNumbers, collisionNumbers, pieceBoxes, collision.Boxes, assets);
    }

    private void LogNotes(string title, Dictionary<string, int> notes)
    {
        if (notes.Count == 0) return;
        Log.Line($"{title}:");
        foreach (var (text, count) in notes.OrderByDescending(n => n.Value))
            Log.Line($"  {count,5}  {text}");
    }

    // ---- map pieces ---------------------------------------------------------------------------------------------

    /// <summary>
    /// Each ER map piece model: its binder (FLVER, and grass if it has one) with the entries renamed for the target
    /// (model number, map folder, NR's root), the FLVER converted, in the layout of the target's own binders.
    /// </summary>
    private void PortPieces(MSBE erMsb, string source, string target, Dictionary<string, string> numbers,
        Dictionary<string, (Vector3 Min, Vector3 Max)> boxes, CancellationToken cancel)
    {
        var models = erMsb.Parts.MapPieces.Select(p => p.ModelName).Distinct(StringComparer.OrdinalIgnoreCase).OrderBy(m => m).ToList();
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

            var erBnd = BND4.Read(bytes);
            var outBnd = BND4.Read(Output.Read(templatePath));
            outBnd.Files = new List<BinderFile>();
            FLVER2 original = null;
            foreach (var f in erBnd.Files)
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
                        if (mtd != null) m.MTD = mtd;
                        foreach (var t in m.Textures.Where(t => !string.IsNullOrEmpty(t.Path))) t.Path = Materials.TexturePath(t.Path);
                    }
                    foreach (var n in flver.Nodes) n.Name = n.Name?.Replace(sourceStem, newStem, StringComparison.OrdinalIgnoreCase);
                    Flvers.Convert(flver, Materials.ShaderOf, asset: false);
                    data = flver.Write();
                }
                outBnd.Files.Add(new BinderFile(f.Flags, f.ID, RenameEntry(f.Name, sourceStem, newStem, source, target), data) { CompressionType = f.CompressionType });
            }
            var outPath = $"{Output.MapFolder(target)}{newStem}.mapbnd.dcx";
            Output.Write(outPath, outBnd.Write());

            // Read back: the FLVER is NR's version, every mesh keeps its vertices
            var back = BND4.Read(Output.Read(outPath));
            var backFlver = back.Files.Where(f => f.Name.EndsWith(".flver", StringComparison.OrdinalIgnoreCase)).Select(f => FLVER2.Read(f.Bytes)).FirstOrDefault();
            if (original != null)
                Log.Check(backFlver != null && backFlver.Header.Version == 0x20021 && backFlver.Meshes.Count == original.Meshes.Count
                    && backFlver.Meshes.Zip(original.Meshes).All(z => z.First.Vertices.Count == z.Second.Vertices.Count), $"{model} ({newStem}): read back as NR's FLVER with every vertex");
            ported++;
        }
        Log.Line($"Ported {ported} of {models.Count} map piece models");
    }

    /// <summary>An ER map piece binder entry for the target: model stem, map folder and root.</summary>
    private static string RenameEntry(string name, string sourceStem, string newStem, string source, string target)
    {
        var s = Regex.Replace(name ?? "", Regex.Escape(sourceStem), newStem, RegexOptions.IgnoreCase);
        s = Regex.Replace(s, $@"\\{Regex.Escape(source)}\\", $@"\{target}\", RegexOptions.IgnoreCase);
        return ErNrAssets.ChangeRoot(s, ErNrGame.ER, ErNrGame.NR);
    }

    // ---- assets -------------------------------------------------------------------------------------------------

    private Dictionary<string, string> PortAssets(MSBE erMsb, CancellationToken cancel)
    {
        var models = erMsb.Parts.Assets.Select(p => p.ModelName).Distinct(StringComparer.OrdinalIgnoreCase).ToList();
        Log.Line($"ER MSB: {erMsb.Parts.Assets.Count} assets of {models.Count} models");
        var porter = new ErNrAssets(ErNrGame.ER, ErNrGame.NR, Input.Read, Materials, Flvers, Output.Paths, Request.AssetParamGroups, Manifest.Models, Manifest.AegGroup);
        porter.Port(models, Output.Write, cancel, p => { Progress = 0.35f + 0.2f * p; Stage = $"Assets ({p:P0})"; });
        Manifest.AegGroup = porter.AegGroup;
        Log.Line($"Ported {porter.Assets.Count} of {models.Count} asset models into AEG group {porter.AegGroup:000}");
        LogNotes("Asset notes", porter.Notes);

        // Each written geombnd reads back with its FLVERs in NR's version
        foreach (var asset in porter.Assets.Values)
        {
            var path = $"/asset/aeg/{asset[..6].ToLowerInvariant()}/{asset.ToLowerInvariant()}.geombnd.dcx";
            var bnd = BND4.Read(Output.Read(path));
            Log.Check(bnd.Files.Where(f => f.Name.EndsWith(".flver", StringComparison.OrdinalIgnoreCase)).All(f => FLVER2.Read(f.Bytes).Header.Version == 0x20021), $"{asset}: FLVERs read back as NR's");
        }

        // The param rows, from ER's regulation onto NR's rows; applied through the Param Editor afterwards
        if (porter.Assets.Count > 0)
        {
            var erReg = Input.Read("/regulation.bin") ?? throw new InvalidOperationException("ER regulation.bin not found");
            var nrReg = SFUtil.DecryptNightreignRegulation(Output.Read("/regulation.bin") ?? throw new InvalidOperationException("NR regulation.bin not found"));
            var nrParam = Param.Read(nrReg.Files.First(f => Path.GetFileNameWithoutExtension(f.Name).Equals(ErNrAssets.AssetParam, StringComparison.OrdinalIgnoreCase)).Bytes);
            var erDef = PARAMDEF.XmlDeserialize(Path.Combine(AppContext.BaseDirectory, "Assets", "PARAM", "ER", "Defs", "AssetGeometryParam.xml"));
            ParamPlan = porter.BuildParamPlan(erReg, erDef, nrParam.Rows.Select(r => r.ID).ToList(), out var summary);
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

    private void PortCollision(MSBE erMsb, string source, string target, ErNrCollision collision, Dictionary<string, string> numbers, CancellationToken cancel)
    {
        var models = erMsb.Parts.Collisions.Select(p => p.ModelName).Distinct(StringComparer.OrdinalIgnoreCase).OrderBy(m => m).ToList();
        var naming = Editors.MapEditor.CollisionEditorNaming.For("ER");
        var builtH = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        foreach (var type in new[] { "h", "l" })
        {
            cancel.ThrowIfCancellationRequested();
            var erBhd = $"{Input.MapFolder(source)}{type}{source[1..]}.hkxbhd";
            var nrBhd = $"{Output.MapFolder(target)}{type}{target[1..]}.hkxbhd";
            if (!Input.Exists(erBhd)) { Log.Warn($"{type}: ER {erBhd} not found"); continue; }
            if (!Output.Exists(nrBhd)) { Log.Warn($"{type}: NR {nrBhd} not found; {target} gets no {type} collision"); continue; }

            var erBinder = BXF4.Read(Input.Read(erBhd), Input.Read(Path.ChangeExtension(erBhd, ".hkxbdt")));
            var nrBinder = BXF4.Read(Output.Read(nrBhd), Output.Read(Path.ChangeExtension(nrBhd, ".hkxbdt")));
            var existing = nrBinder.Files.Select(f => Path.GetFileName(f.Name.Replace('\\', '/'))).ToHashSet(StringComparer.OrdinalIgnoreCase);
            string NumberOf(string model)
            {
                if (numbers.TryGetValue(model, out var known)) return known;
                return numbers[model] = ModelNumber(target, model, n => existing.Contains(naming.FileName("h", target, n)), numbers.Values);
            }

            var r = collision.PortLayer(type, erBinder, source, nrBinder, target, models, NumberOf, cancel);
            nrBinder.Write(out byte[] bhd, out byte[] bdt);
            Output.Write(nrBhd, bhd);
            Output.Write(Path.ChangeExtension(nrBhd, ".hkxbdt"), bdt);
            foreach (var p in r.Problems) Log.Warn(p);
            Log.Line($"{type}: {r.Copied} with ER's shape, {r.Rebuilt} rebuilt from triangles, {r.Failed} failed, into {nrBhd}");
            if (type == "h") builtH.UnionWith(r.Built);
        }

        // A collision part needs its h file: models whose h file wasn't built get no part
        foreach (var model in numbers.Keys.Where(m => !builtH.Contains(m)).ToList())
        {
            numbers.Remove(model);
            Log.Warn($"{model}: no h collision built, so it gets no collision part");
        }
        LogNotes("Collision notes", collision.Notes);
    }

    // ---- MSB ----------------------------------------------------------------------------------------------------

    private void WriteMsb(MSBE erMsb, MSB_NR vanilla, MSB_NR msb, string target, Dictionary<string, string> pieceNumbers,
        Dictionary<string, string> collisionNumbers, Dictionary<string, (Vector3 Min, Vector3 Max)> pieceBoxes,
        Dictionary<string, (Vector3 Min, Vector3 Max)> collisionBoxes, Dictionary<string, string> assets)
    {
        // Templates from the vanilla map (before any clear): parts always placed (no variation, no random appearance).
        // A map without a part of a kind (NR's small bases place no map piece) takes it from another NR map
        static bool Plain(MSB_NR.Part.EntityStruct e) => e == null || (e.Variation == -1 && e.RandomAppearParamID == 0);
        var (pieceTemplate, pieceModelTemplate) = Template(vanilla, target, "map piece", m => m.Parts.MapPieces, m => m.Models.MapPieces, p => Plain(p.EntityData));
        if (pieceTemplate == null) throw new InvalidOperationException("No NR map has a map piece part to copy");
        var (colTemplate, colModelTemplate) = Template(vanilla, target, "collision", m => m.Parts.Collisions, m => m.Models.Collisions, p => Plain(p.EntityData));
        var (assetTemplate, assetModelFromTemplate) = Template(vanilla, target, "asset", m => m.Parts.Assets, m => m.Models.Assets, a => Plain(a.EntityData) && a.EntityData?.EntityID == 0);

        // An earlier run's parts and models go first, so a re-run replaces them
        var ourModels = pieceNumbers.Values.Select(n => $"m{n}").Concat(collisionNumbers.Values.Select(n => $"h{n}")).Concat(assets.Values).ToHashSet(StringComparer.OrdinalIgnoreCase);
        var portModels = Manifest.Models.Where(m => m.Key.StartsWith(target + "|", StringComparison.OrdinalIgnoreCase))
            .Select(m => $"{m.Key.Split('|')[^1][0]}{m.Value}")
            .Concat(Manifest.Models.Where(m => m.Key.StartsWith(ErNrAssets.AssetKeyPrefix(ErNrGame.ER, ErNrGame.NR), StringComparison.OrdinalIgnoreCase)).Select(m => m.Value))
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
            var cleared = RemoveParts(msb, p => p is not MSB_NR.Part.Player && vanillaNames.Contains(p.Name), clearedParts);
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

        // Map pieces
        int pieces = 0;
        foreach (var number in pieceNumbers.Values.Distinct())
        {
            var m = (MSB_NR.Model.MapPiece)pieceModelTemplate.DeepCopy();
            m.Name = $"m{number}";
            m.SibPath = Regex.Replace(pieceModelTemplate.SibPath ?? "", @"m\d{6}", m.Name);
            msb.Models.MapPieces.Add(m);
        }
        foreach (var er in erMsb.Parts.MapPieces)
        {
            if (!pieceNumbers.TryGetValue(er.ModelName, out var number)) continue;
            var part = (MSB_NR.Part.MapPiece)pieceTemplate.DeepCopy();
            Place(part, $"m{number}", PartName($"m{number}"), er.Position, er.Rotation, er.Scale, pieceTemplate.SibPath);
            msb.Parts.MapPieces.Add(part);
            pieces++;
        }

        // Collisions
        int collisions = 0;
        if (colTemplate != null && collisionNumbers.Count > 0)
        {
            foreach (var number in collisionNumbers.Values.Distinct())
            {
                var m = (MSB_NR.Model.Collision)colModelTemplate.DeepCopy();
                m.Name = $"h{number}";
                m.SibPath = Regex.Replace(colModelTemplate.SibPath ?? "", @"h\d{6}", m.Name);
                msb.Models.Collisions.Add(m);
            }
            foreach (var er in erMsb.Parts.Collisions)
            {
                if (!collisionNumbers.TryGetValue(er.ModelName, out var number)) continue;
                var part = (MSB_NR.Part.Collision)colTemplate.DeepCopy();
                Place(part, $"h{number}", PartName($"h{number}"), er.Position, er.Rotation, er.Scale, colTemplate.SibPath);
                msb.Parts.Collisions.Add(part);
                collisions++;
            }
        }
        else if (Request.Collision && collisionNumbers.Count > 0)
            Log.Warn($"{target} has no vanilla collision part to copy; no collision parts added");

        // Assets: one per ER asset part of a ported model
        int assetParts = 0;
        if (assets.Count > 0 && assetTemplate == null)
            Log.Warn($"{target} has no vanilla asset part to copy; no asset parts added");
        else if (assets.Count > 0)
        {
            var assetModelTemplate = assetModelFromTemplate;
            var allNames = vanilla.Parts.GetEntries().Concat(msb.Parts.GetEntries()).Select(p => p.Name).Where(n => n != null).ToHashSet(StringComparer.OrdinalIgnoreCase);
            foreach (var asset in assets.Values.Distinct())
            {
                var m = (MSB_NR.Model.Asset)assetModelTemplate.DeepCopy();
                m.Name = asset;
                m.SibPath = Regex.Replace(assetModelTemplate.SibPath ?? "", @"AEG\d{3}_\d{3}", asset, RegexOptions.IgnoreCase)
                    .Replace($@"\{assetTemplate.ModelName[..6]}\", $@"\{asset[..6]}\", StringComparison.OrdinalIgnoreCase);
                msb.Models.Assets.Add(m);
            }
            foreach (var er in erMsb.Parts.Assets)
            {
                if (!assets.TryGetValue(er.ModelName, out var asset)) continue;
                var part = (MSB_NR.Part.Asset)assetTemplate.DeepCopy();
                Place(part, asset, PartName(asset), er.Position, er.Rotation, er.Scale, null);
                part.SibPath = Regex.Replace(assetTemplate.SibPath ?? "", @"AEG\d{3}_\d{3}", asset, RegexOptions.IgnoreCase);
                ClearReferences(part, allNames, 0);
                msb.Parts.Assets.Add(part);
                assetParts++;
            }
        }

        // GI: one EnvMap box around the collision (else the map pieces), as the DS3 port adds
        var fromCollision = collisionBoxes.Count > 0;
        var placed = fromCollision
            ? erMsb.Parts.Collisions.Where(p => collisionNumbers.ContainsKey(p.ModelName) && collisionBoxes.ContainsKey(p.ModelName))
                .Select(p => (p.Position + Request.Offset, p.Rotation, p.Scale, collisionBoxes[p.ModelName].Min, collisionBoxes[p.ModelName].Max)).ToList()
            : erMsb.Parts.MapPieces.Where(p => pieceNumbers.ContainsKey(p.ModelName) && pieceBoxes.ContainsKey(p.ModelName))
                .Select(p => (p.Position + Request.Offset, p.Rotation, p.Scale, pieceBoxes[p.ModelName].Min, pieceBoxes[p.ModelName].Max)).ToList();
        if (placed.Count > 0)
        {
            var (min, max) = Bounds(placed, 30, 2000);
            Log.Line($"EnvMap bounds from the {(fromCollision ? "collision" : "map piece")} parts ({placed.Count})");
            AddEnvMapBox(msb, vanilla, target, min, max);
        }

        var path = $"/map/mapstudio/{target}.msb.dcx";
        Output.Write(path, msb.Write());
        Log.Line($"MSB: {pieces} map piece parts, {collisions} collision parts, {assetParts} asset parts added, at the ER positions + {Request.Offset}");

        // Read back
        var back = MSB_NR.Read(Output.Read(path));
        Log.Check(back.Parts.MapPieces.Count(p => ourModels.Contains(p.ModelName)) == pieces, "MSB: every ported map piece part");
        Log.Check(back.Parts.Collisions.Count(p => ourModels.Contains(p.ModelName)) == collisions, "MSB: every ported collision part");
        Log.Check(back.Parts.Assets.Count(p => ourModels.Contains(p.ModelName)) == assetParts, "MSB: every ported asset part");
        Log.Check(back.Models.Assets.Count(m => ourModels.Contains(m.Name)) == assets.Values.Distinct().Count(), "MSB: every ported asset model");
        Log.Check(back.Parts.GetEntries().Select(p => p.Name).Distinct().Count() == back.Parts.GetEntries().Count(), "MSB: part names unique");
        Log.Check(back.Parts.Players.Count == vanilla.Parts.Players.Count || !Request.ClearTarget, "MSB: player starts kept");
        var ours = back.Parts.GetEntries().Where(p => ourModels.Contains(p.ModelName ?? "")).ToList();
        Log.Check(ours.All(p => EntityOf(p) is not { } e || (e.Variation == -1 && e.RandomAppearParamID == 0 && e.EntityID == 0)), "MSB: ported parts always placed (Variation -1, no RandomAppear, no entity ID)");
        Log.Check(ours.All(p => p.Name.EndsWith($"_{p.InstanceID:0000}")) && ours.GroupBy(p => (p.ModelName, p.InstanceID)).All(g => g.Count() == 1),
            "MSB: ported parts' instance IDs match their names and are unique per model");
    }

    /// <summary>
    /// A part to copy, and its model: the target's vanilla MSB first (a plain part if it has one), else the first other
    /// NR map's vanilla MSB that has a part of the kind. (null, null) if no NR map has one.
    /// </summary>
    private (TPart Part, TModel Model) Template<TPart, TModel>(MSB_NR vanilla, string target, string kind,
        Func<MSB_NR, List<TPart>> parts, Func<MSB_NR, List<TModel>> models, Func<TPart, bool> plain)
        where TPart : MSB_NR.Part where TModel : MSB_NR.Model
    {
        (TPart, TModel) From(MSB_NR m)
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
            var other = From(MSB_NR.Read(bytes));
            if (other.Item1 == null) continue;
            Log.Line($"{target} places no {kind} part: the template part is {other.Item1.Name} of {map}");
            return other;
        }
        return (null, null);
    }

    private static MSB_NR.Part.EntityStruct EntityOf(MSB_NR.Part p) => p.GetType().GetProperty("EntityData")?.GetValue(p) as MSB_NR.Part.EntityStruct;

    /// <summary>
    /// A ported part: model, name, the ER transform plus the offset, no entity ID, always placed (Variation -1, no
    /// RandomAppear, no scenario key), and no groups. NR draws a part with no draw groups everywhere, as ER does.
    /// </summary>
    private void Place(MSB_NR.Part part, string model, string name, Vector3 position, Vector3 rotation, Vector3 scale, string sibTemplate)
    {
        part.Name = name;
        part.ModelName = model;
        if (InstanceFromName(name) is { } instance) part.InstanceID = instance;
        part.SibPath = Regex.Replace(sibTemplate ?? "", @"[mh]\d{6}", model);
        part.Position = position + Request.Offset;
        part.Rotation = rotation;
        part.Scale = scale;
        if (EntityOf(part) is { } e)
        {
            e.EntityID = 0;
            e.Variation = -1;
            e.RandomAppearParamID = 0;
        }
        if (part.GetType().GetProperty("UnkA8Data")?.GetValue(part) is MSB_NR.Part.UnkA8Struct a8)
        {
            a8.ScenarioPlacementKey0 = -1;
            a8.ScenarioPlacementKey1 = -1;
            a8.ScenarioPlacementStep = -1;
        }
        foreach (var prop in part.GetType().GetProperties())
        {
            if (prop.GetValue(part) is MSB_NR.Part.DisplayStruct display)
            {
                foreach (var groups in new[] { display.DisplayGroups, display.AltDisplayGroups, display.AltDisplayGroupsMask,
                             display.DrawGroups, display.AltDrawGroups, display.AltDrawGroupsMask })
                    if (groups != null) Array.Clear(groups);
                display.UseAltGroups = 0;
                display.NoAltGroupMerge = 0;
            }
            else if (prop.GetValue(part) is MSB_NR.Part.DisplayGroupStruct displayGroup && displayGroup.DispGroups != null)
                Array.Clear(displayGroup.DispGroups);
        }
    }

    /// <summary>
    /// An EnvMapEffectBox around the whole ported map, so NR's GI applies to it: a copy of the target's largest vanilla
    /// box with its volume ID, under a free 10-character Env_BoxNNN name (as the DS3 port adds one for ER).
    /// </summary>
    private void AddEnvMapBox(MSB_NR msb, MSB_NR vanilla, string target, Vector3 min, Vector3 max)
    {
        var key = $"{target}|envbox".ToLowerInvariant();
        if (Manifest.Models.TryGetValue(key, out var earlierName))
            msb.Regions.EnvMapEffectBoxs.RemoveAll(r => r.Name == earlierName);

        var template = vanilla.Regions.EnvMapEffectBoxs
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

        var box = (MSB_NR.Region.EnvMapEffectBox)template.DeepCopy();
        box.Name = name;
        box.EnvMapNumber = templateId;
        var size = max - min;
        box.Shape = new MSB.Shape.Box(size.X, size.Z, size.Y);
        box.Position = new Vector3((min.X + max.X) / 2, min.Y, (min.Z + max.Z) / 2);
        box.Rotation = Vector3.Zero;
        msb.Regions.EnvMapEffectBoxs.Add(box);
        Manifest.Models[key] = name;
        Log.Line($"EnvMap box {name}: GI volume {templateId} of {template.Name}, over {size.X:0} x {size.Y:0} x {size.Z:0} m at {box.Position}");
    }

    /// <summary>The world box of the placed models (corners through scale, rotation, position) plus a margin; models wider than maxSize left out.</summary>
    internal static (Vector3 Min, Vector3 Max) Bounds(IEnumerable<(Vector3 Position, Vector3 Rotation, Vector3 Scale, Vector3 BoxMin, Vector3 BoxMax)> parts, float margin, float maxSize)
    {
        var min = new Vector3(float.MaxValue);
        var max = new Vector3(float.MinValue);
        foreach (var (position, rotation, scale, boxMin, boxMax) in parts)
        {
            var size = (boxMax - boxMin) * Vector3.Abs(scale);
            if (MathF.Max(size.X, MathF.Max(size.Y, size.Z)) > maxSize) continue;
            var world = new Renderer.Transform(position, rotation * (MathF.PI / 180), scale).WorldMatrix;
            for (int c = 0; c < 8; c++)
            {
                var corner = new Vector3((c & 1) == 0 ? boxMin.X : boxMax.X, (c & 2) == 0 ? boxMin.Y : boxMax.Y, (c & 4) == 0 ? boxMin.Z : boxMax.Z);
                var p = Vector3.Transform(corner, world);
                min = Vector3.Min(min, p);
                max = Vector3.Max(max, p);
            }
        }
        return (min - new Vector3(margin), max + new Vector3(margin));
    }

    private static int RemoveParts(MSB_NR msb, Func<MSB_NR.Part, bool> match, HashSet<string> removed)
    {
        int Remove<T>(List<T> list) where T : MSB_NR.Part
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
    /// is cleared (NR names them PartName, PartName1..6, HitPartName, ...Names).
    /// </summary>
    private static (int Events, int References) DropReferences(MSB_NR msb, HashSet<string> removed, List<string> droppedEvents)
    {
        if (removed.Count == 0) return (0, 0);
        int events = 0;
        foreach (var list in msb.Events.GetType().GetProperties().Where(p => typeof(IList).IsAssignableFrom(p.PropertyType)).Select(p => (IList)p.GetValue(msb.Events)).Where(l => l != null))
            foreach (var e in list.Cast<MSB_NR.Event>().Where(e => e.PartName != null && removed.Contains(e.PartName)).ToList())
            {
                list.Remove(e);
                droppedEvents.Add(e.Name);
                events++;
            }

        int references = 0;
        foreach (var entry in msb.Parts.GetEntries().Cast<object>().Concat(msb.Regions.GetEntries()).Concat(msb.Events.GetEntries()))
            references += ClearReferences(entry, removed, 0);
        return (events, references);
    }

    internal static int ClearReferences(object obj, HashSet<string> removed, int depth)
    {
        if (obj == null || depth > 3) return 0;
        int count = 0;
        foreach (var prop in obj.GetType().GetProperties(BindingFlags.Public | BindingFlags.Instance))
        {
            if (prop.GetIndexParameters().Length > 0) continue;
            if (prop.PropertyType == typeof(string) && prop.CanWrite && prop.Name != "Name" && prop.Name != "ModelName" && prop.Name != "SibPath")
            {
                if (prop.GetValue(obj) is string s && removed.Contains(s)) { prop.SetValue(obj, null); count++; }
            }
            else if (prop.PropertyType == typeof(string[]))
            {
                if (prop.GetValue(obj) is string[] a)
                    for (int i = 0; i < a.Length; i++)
                        if (a[i] != null && removed.Contains(a[i])) { a[i] = null; count++; }
            }
            else if (prop.PropertyType.IsClass && prop.PropertyType != typeof(string) && !typeof(IEnumerable).IsAssignableFrom(prop.PropertyType)
                     && prop.PropertyType.Namespace == "SoulsFormats")
                count += ClearReferences(prop.GetValue(obj), removed, depth + 1);
        }
        return count;
    }
}
