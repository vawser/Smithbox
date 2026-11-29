using SoulsFormats;
using System.Numerics;
using System.Text.Json;

namespace StudioCore.Port;

/// <summary>
/// A whole Sekiro map into an existing ER map (SDT to ER Map Port Plan.md, P1): every map piece the MSBS places, with
/// its materials (<see cref="PortPiecesSdt"/>, rules in Assets/Game Port/SDT_ER/Materials.json) and textures (copied
/// into AET containers by <see cref="PortTextures"/>), the h and l collision (rebuilt from Sekiro's hk2016 meshes by
/// <see cref="ErNrCollision"/>, surfaces remapped by SDT_ER/HitMaterials.json), and the MSB map piece and collision
/// parts at their Sekiro transforms plus the offset, with an EnvMap box (the NR -> ER port's MSB stage). Each map
/// piece binder's shadow model (_S.flver: ER casts shadows from the model itself) and its own physics (.hkx) are left
/// out. Objects, enemies, regions, events, WALL marks and navmeshes are not ported. Reads the input project, writes
/// the output project's folder only. Runs on a background thread.
/// </summary>
public sealed class SdtErMapPort : NrErMapPort
{
    protected override ErNrGame Src => ErNrGame.SDT;

    protected override SourceMap ReadSource(string source)
    {
        var msb = MSBS.Read(Input.Read($"/map/mapstudio/{source}.msb.dcx") ?? throw new InvalidOperationException($"{source}.msb.dcx not found in the SDT project"));
        static SourcePart P(MSBS.Part p) => new(p.Name, p.ModelName, p.Position, p.Rotation, p.Scale);
        var map = new SourceMap
        {
            MapPieces = msb.Parts.MapPieces.Select(P).ToList(),
            Collisions = msb.Parts.Collisions.Select(c => P(c) with { HitFilter = c.HitFilterID }).ToList()
        };
        if (msb.Parts.Objects.Count > 0)
            Log.Line($"{msb.Parts.Objects.Count} objects of {msb.Parts.Objects.Select(o => o.ModelName).Distinct().Count()} models not ported (objects come in a later version of the SDT port)");
        return map;
    }

    protected override void Execute(CancellationToken cancel)
    {
        var source = Request.SourceMap;
        var target = Request.TargetMap;

        Step("Opening projects", 0);
        var assetFolder = Request.Pair.AssetFolder;
        var config = JsonSerializer.Deserialize(File.ReadAllText(Path.Combine(assetFolder, "Materials.json")), PortJsonContext.Default.PortConfig);
        var hit = JsonSerializer.Deserialize(File.ReadAllText(Path.Combine(assetFolder, "HitMaterials.json")), PortJsonContext.Default.HitMaterialConfig);
        OpenProjects();
        Log.Line($"Input  {Request.Input.ProjectName}: {Request.Input.ProjectPath} over {Request.Input.DataPath}");
        Log.Line($"Output {Request.Output.ProjectName}: {Request.Output.ProjectPath} over {Request.Output.DataPath}");
        Log.Line($"{source} -> {target}, offset {Request.Offset}, clear {Request.ClearTarget}, collision {Request.Collision}");
        Log.Line($"Materials.json: {config.Generated}; {config.Rules.Count} rules, {config.Shaders.Count} shaders");

        var sdtMsb = ReadSource(source);
        var targetMsbPath = $"/map/mapstudio/{target}.msb.dcx";
        var vanilla = MSBE.Read(Output.ReadVanilla(targetMsbPath) ?? Output.Read(targetMsbPath));
        var msb = MSBE.Read(Output.Read(targetMsbPath));
        Log.Line($"SDT MSB: {sdtMsb.MapPieces.Count} map pieces of {sdtMsb.MapPieces.Select(p => p.ModelName).Distinct().Count()} models, {sdtMsb.Collisions.Count} collisions");

        // Map pieces
        Step("Map pieces", 0.02f);
        var shared = new PortPieces(config, Input, Output, Manifest, Log, source, target);
        var pieces = new PortPiecesSdt(config, shared, Manifest, Log, target);
        var pieceNumbers = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
        var pieceBoxes = new Dictionary<string, (Vector3 Min, Vector3 Max)>(StringComparer.OrdinalIgnoreCase);
        PortMapPieces(sdtMsb, source, target, pieces, pieceNumbers, pieceBoxes, cancel);
        Log.Line("Rules used (materials):");
        foreach (var (rule, count) in pieces.RuleCounts.OrderByDescending(r => r.Value))
            Log.Line($"  {count,5}  {rule}");
        LogNotes("Material notes", pieces.Notes);

        // MATBINs into allmaterial
        Step("Materials", 0.5f);
        WriteMatbins(shared.Matbins.Values.ToList());

        // Textures: the map's area binders, then the other areas' for what they don't have
        Step("Textures", 0.55f);
        var missing = shared.Jobs.Values.Select(j => j.Source).Where(n => n != null && !shared.Textures.ContainsKey(n)).Distinct().ToList();
        if (missing.Count > 0)
        {
            Stage = "Textures (searching the other SDT areas)";
            var found = shared.FindTextures(missing, source);
            Log.Line($"{missing.Count} textures not in {source[..3]}'s binders: {found} found in other areas");

            // Textures every map shares (m99_Water_n, m99_Wood_00_a...) are in one TPF of their own
            var still = missing.Where(n => !shared.Textures.ContainsKey(n)).ToList();
            if (still.Count > 0 && Input.Read("/other/maptex.tpf.dcx") is { } maptex)
            {
                shared.AddTextures(TPF.Read(maptex));
                Log.Line($"{still.Count} still missing: {still.Count(n => shared.Textures.ContainsKey(n))} found in /other/maptex.tpf.dcx");
            }
        }
        PortTextures.Run(config, Output, shared.Textures, shared.Jobs.Values, Log, p => { Progress = 0.55f + 0.25f * p; Stage = $"Textures ({p:P0})"; }, cancel);

        // Collision: SDT surfaces remapped (the no-fall-damage ones to the closest ER row until the port writes rows)
        var remap = new Dictionary<int, int>(hit.Remap);
        foreach (var (surface, row) in hit.NeedsNewRow) remap[surface] = row;
        var collision = new ErNrCollision(Src, ErNrGame.ER, remap);
        var collisionNumbers = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
        if (Request.Collision)
        {
            Step("Collision", 0.8f);
            PortCollision(sdtMsb, source, target, collision, collisionNumbers, cancel);
            if (hit.NeedsNewRow.Count > 0)
                Log.Warn($"Sekiro surfaces without fall damage, mapped to ER rows that do have it (no vanilla ER row lacks it): {string.Join(", ", hit.NeedsNewRow.Select(n => $"{n.Key} -> {n.Value}"))}");
        }

        // MSB
        Step("MSB", 0.92f);
        WriteMsb(sdtMsb, vanilla, msb, target, pieceNumbers, collisionNumbers, pieceBoxes, collision.Boxes, new Dictionary<string, string>());
    }

    /// <summary>
    /// Each SDT map piece model: its FLVER converted, in a copy of a vanilla map piece binder of the target (so the
    /// binder's entry name, ID, flags and compression are ER's).
    /// </summary>
    private void PortMapPieces(SourceMap sdtMsb, string source, string target, PortPiecesSdt pieces,
        Dictionary<string, string> numbers, Dictionary<string, (Vector3 Min, Vector3 Max)> boxes, CancellationToken cancel)
    {
        var models = sdtMsb.MapPieces.Select(p => p.ModelName).Distinct(StringComparer.OrdinalIgnoreCase).OrderBy(m => m).ToList();
        var templatePath = Output.MapPieces(target).FirstOrDefault(p => Output.ReadVanilla(p) != null)
            ?? throw new InvalidOperationException($"{target} has no vanilla map piece to take the binder layout from");
        var templateBnd = BND4.Read(Output.Read(templatePath));
        var templateFile = templateBnd.Files.First(f => f.Name.EndsWith(".flver", StringComparison.OrdinalIgnoreCase));
        var templateStem = Path.GetFileNameWithoutExtension(templateFile.Name);

        int done = 0, ported = 0, shadowModels = 0, physics = 0;
        foreach (var model in models)
        {
            cancel.ThrowIfCancellationRequested();
            Progress = 0.02f + 0.48f * done++ / Math.Max(1, models.Count);
            Stage = $"Map pieces ({done}/{models.Count})";

            var sourceStem = $"{source}_{model[1..]}";
            var path = $"{Input.MapFolder(source)}{sourceStem}.mapbnd.dcx";
            var bytes = Input.Read(path);
            if (bytes == null) { Log.Warn($"{model}: {path} not found"); continue; }

            var bnd = BND4.Read(bytes);
            var file = bnd.Files.FirstOrDefault(f => f.Name.EndsWith(".flver", StringComparison.OrdinalIgnoreCase) && !f.Name.EndsWith("_S.flver", StringComparison.OrdinalIgnoreCase));
            if (file == null) { Log.Warn($"{model}: no FLVER in {path}"); continue; }
            if (bnd.Files.Any(f => f.Name.EndsWith("_S.flver", StringComparison.OrdinalIgnoreCase))) shadowModels++;
            if (bnd.Files.Any(f => f.Name.Contains(".hkx", StringComparison.OrdinalIgnoreCase))) physics++;

            var number = ModelNumber(target, model, n => Output.Exists($"{Output.MapFolder(target)}{target}_{n}.mapbnd.dcx"), numbers.Values);
            numbers[model] = number;
            var newStem = $"{target}_{number}";

            var flver = FLVER2.Read(file.Bytes);
            var original = FLVER2.Read(file.Bytes);
            boxes[model] = (flver.Header.BoundingBoxMin, flver.Header.BoundingBoxMax);
            var materials = pieces.Convert(flver, Path.GetFileNameWithoutExtension(file.Name), newStem);
            PortFlverEr.Normalize(flver);

            var outBnd = BND4.Read(Output.Read(templatePath));
            outBnd.Files = [new BinderFile(templateFile.Flags, templateFile.ID, templateFile.Name.Replace(templateStem, newStem), flver.Write())];
            var outPath = $"{Output.MapFolder(target)}{newStem}.mapbnd.dcx";
            Output.Write(outPath, outBnd.Write());

            // Read back
            var back = BND4.Read(Output.Read(outPath));
            pieces.CheckPiece(newStem, original, FLVER2.Read(back.Files[0].Bytes), materials);
            ported++;
        }
        Log.Line($"Ported {ported} of {models.Count} map piece models");
        if (shadowModels > 0) Log.Line($"{shadowModels} shadow models (_S.flver) left out: ER casts a map piece's shadow from its own model");
        if (physics > 0) Log.Line($"{physics} map piece physics files (.hkx in the binder) left out");
    }

    /// <summary>
    /// The project's allmaterial (else the game's) with the ported MATBINs added; a MATBIN of the same name (an earlier
    /// run) is replaced. As the DS3 port writes them.
    /// </summary>
    private void WriteMatbins(List<PortPieces.PortedMatbin> matbins)
    {
        const string path = "/material/allmaterial.matbinbnd.dcx";
        var bnd = BND4.Read(Output.ReadProjectOnly(path) ?? Output.Read(path));
        var before = bnd.Files.Count;
        var names = matbins.Select(m => m.BinderName).ToHashSet(StringComparer.OrdinalIgnoreCase);
        var replaced = bnd.Files.RemoveAll(f => names.Contains(f.Name));
        var flags = bnd.Files[0].Flags;
        var nextId = bnd.Files.Max(f => f.ID) + 1;
        foreach (var m in matbins.OrderBy(m => m.Name))
            bnd.Files.Add(new BinderFile(flags, nextId++, m.BinderName, m.Matbin.Write()));
        Output.Write(path, bnd.Write());
        Log.Line($"allmaterial: {before - replaced} kept + {matbins.Count} ported ({replaced} replaced from an earlier run)");

        var back = BND4.Read(Output.Read(path));
        Log.Check(back.Files.Select(f => f.ID).Distinct().Count() == back.Files.Count, "allmaterial: binder ids unique");
        Log.Check(back.Files.Select(f => f.Name).Distinct(StringComparer.OrdinalIgnoreCase).Count() == back.Files.Count, "allmaterial: names unique");
        Log.Check(back.Files.Count(f => names.Contains(f.Name)) == matbins.Count, "allmaterial: every ported MATBIN present");
    }
}
