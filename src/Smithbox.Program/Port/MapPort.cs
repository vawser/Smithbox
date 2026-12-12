using StudioCore.Application;
using System.Numerics;
using System.Text.Json;

namespace StudioCore.Port;

/// <summary>What a map port is asked to do (Game Port.md §1 Smithbox.Port §2).</summary>
public sealed class PortRequest
{
    /// <summary>The source and target games; picks the port (<see cref="MapPort.Create"/>).</summary>
    public PortPair Pair;
    public ProjectDescriptor Input;
    public ProjectDescriptor Output;
    /// <summary>The source project's map that is ported.</summary>
    public string SourceMap;
    public string TargetMap;
    /// <summary>Added to every ported part's source position.</summary>
    public Vector3 Offset;
    /// <summary>Remove the target map's vanilla map pieces, collisions, assets and enemies first (§4.1).</summary>
    public bool ClearTarget;
    public bool Collision = true;
    /// <summary>Static and breakable objects as assets (§4.6).</summary>
    public bool Objects = true;
    /// <summary>Breakable objects keep their broken state and break; off, they come over as static objects.</summary>
    public bool Breakables = true;
    /// <summary>Enclose the ported map in a shadow-only box that keeps the sun out, as ER's catacombs do (§4.9).</summary>
    public bool LightShell;
    /// <summary>
    /// The AEG groups (row ID / 1000) the Param Editor's asset param has rows in, read on the main thread before the
    /// port starts, so new assets take a group no row uses (rows not saved yet included).
    /// </summary>
    public IReadOnlySet<int> AssetParamGroups;
}

/// <summary>
/// A whole map of one game into an existing map of another (Game Port.md; ER to NR Map Port Plan.md P1). This base
/// holds what every pair shares: the run with its log, stage and progress, the manifest that keeps model numbers
/// across runs, and the report. Each <see cref="PortPair"/> has its own subclass for the work itself. Reads the input
/// project, writes the output project's folder only. Runs on a background thread.
/// </summary>
public abstract class MapPort
{
    public PortLog Log { get; } = new();
    public string Stage { get; protected set; } = "";
    public float Progress { get; protected set; }
    public bool Succeeded { get; private set; }
    public string ReportPath { get; private set; }

    /// <summary>
    /// The param rows the port needs (null when it ported no objects). The port doesn't write params itself: the
    /// caller applies this through the Param Editor on the main thread once <see cref="Run"/> has returned.
    /// </summary>
    public PortParamPlan ParamPlan { get; protected set; }

    protected PortRequest Request;
    protected PortGame Input;
    protected PortGame Output;
    protected PortManifest Manifest;
    private string ManifestPath;

    /// <summary>The port of a pair.</summary>
    public static MapPort Create(PortPair pair) => pair.Id switch
    {
        "DS3_ER" => new Ds3ErMapPort(),
        "ER_NR" => new ErNrMapPort(),
        "NR_ER" => new NrErMapPort(),
        "DB_NT_ER" => new DbntErMapPort(),
        "SDT_ER" => new SdtErMapPort(),
        "BB_ER" => new Ds3ErMapPort(),
        "DS1R_ER" => new Ds3ErMapPort(),
        _ => throw new NotSupportedException($"No map port for {pair.Id}")
    };

    public void Run(PortRequest request, CancellationToken cancel)
    {
        Request = request;
        try
        {
            Execute(cancel);
            Succeeded = Log.Failures == 0;
        }
        catch (OperationCanceledException)
        {
            Log.Line();
            Log.Warn("Cancelled. Files written before the cancel stay in the output project.");
        }
        catch (Exception e)
        {
            Log.Fail($"{e.GetType().Name}: {e.Message}");
            Log.Line(e.StackTrace ?? "");
            Log.Warn($"The port stopped at '{Stage}'. Files written before it (map pieces, collision, assets) are in the output project, " +
                "but the later stages (materials, textures, MSB, params) were not: the target map may place models that don't match. " +
                "Fix the cause and port again before loading the map in game.");
        }
        finally
        {
            SaveManifestAndReport();
            Input?.Dispose();
            Output?.Dispose();
            Stage = Succeeded ? "Done" : "Finished with failures";
            Progress = 1;
        }
    }

    /// <summary>The port's stages, on the background thread. Exceptions end the run with a failure.</summary>
    protected abstract void Execute(CancellationToken cancel);

    protected void Step(string stage, float progress)
    {
        Stage = stage;
        Progress = progress;
        Log.Line();
        Log.Line($"== {stage}");
    }

    /// <summary>Opens both projects and reads the pair's manifest from the output project (empty on a first run).</summary>
    protected void OpenProjects()
    {
        Input = PortGame.Open(Request.Input);
        Output = PortGame.Open(Request.Output);
        ManifestPath = Path.Combine(Request.Output.ProjectPath, ".smithbox", "port", $"{Request.Pair.Id}.json");
        Manifest = File.Exists(ManifestPath)
            ? JsonSerializer.Deserialize(File.ReadAllText(ManifestPath), PortJsonContext.Default.PortManifest) ?? new()
            : new();
    }

    /// <summary>
    /// The target model number of a source model in the target map: the manifest's, else the source number when the
    /// target has no such file, else the next free one from 900000. Keyed by target, source map and model: two source
    /// maps share model names (DS3 m001500 in m30 and in m38), and keys without the source map gave a second map's port
    /// the first one's numbers, so its models were written over the first's files (2026-11-21, m38 then m30 into m10_01).
    /// </summary>
    protected string ModelNumber(string target, string sourceModel, Func<string, bool> exists, IEnumerable<string> takenThisRun)
    {
        var key = $"{target}|{Request.SourceMap}|{sourceModel}".ToLowerInvariant();
        if (Manifest.Models.TryGetValue(key, out var known)) return known;

        // Every number the manifest gave this target's models of the same kind (m or h), from any source map
        var taken = takenThisRun.Concat(Manifest.Models.Where(m => m.Key.StartsWith(target + "|", StringComparison.OrdinalIgnoreCase)
                && char.ToLowerInvariant(m.Key.Split('|')[^1][0]) == char.ToLowerInvariant(sourceModel[0])).Select(m => m.Value))
            .ToHashSet(StringComparer.OrdinalIgnoreCase);
        // A source number that isn't six digits (DS1R's m2000B1, h1000B1) can't name an ER model: it takes a free one
        var number = sourceModel[1..];
        if (!System.Text.RegularExpressions.Regex.IsMatch(number, @"^\d{6}$") || exists(number) || taken.Contains(number))
        {
            var n = 900000;
            while (exists($"{n:000000}") || taken.Contains($"{n:000000}")) n++;
            number = $"{n:000000}";
        }
        Manifest.Models[key] = number;
        return number;
    }

    /// <summary>
    /// The instance number a part's name gives (AEG003_063_2044 is instance 2044 of AEG003_063), or null. A ported
    /// part takes it: copying a template part kept the template's, so every ported part of a model claimed one instance
    /// (all 1,198 of ER m30_00's assets ported into NR m34_00 were 2044; 2026-11-29).
    /// </summary>
    protected static int? InstanceFromName(string name) =>
        name != null && name.LastIndexOf('_') is var i and >= 0 && int.TryParse(name[(i + 1)..], out var n) ? n : null;

    // ---- Clear Target -------------------------------------------------------------------------------------------

    /// <summary>Notes the vanilla parts and events a Clear Target run removed from the target, for a later restore.</summary>
    protected void RecordCleared(string target, IEnumerable<string> parts, IEnumerable<string> events)
    {
        void Add(string key, IEnumerable<string> names)
        {
            if (!Manifest.Cleared.TryGetValue(key, out var list)) Manifest.Cleared[key] = list = new();
            foreach (var n in names.Where(n => !string.IsNullOrEmpty(n) && !list.Contains(n))) list.Add(n);
        }
        Add($"{target}|parts", parts);
        Add($"{target}|events", events);
    }

    /// <summary>
    /// Undoes earlier Clear Target runs on this target (a port with Clear Target off): every vanilla part and event
    /// they removed goes back, copied from the vanilla MSB, with the models the parts need; and each reference on the
    /// map's remaining parts, regions and events that the clear emptied takes its vanilla value again where that names a
    /// restored part. Parts the user removed themselves aren't touched (only the manifest's are). Works through
    /// reflection on the MSB's lists, so it serves MSBE and MSB_NR. Returns the parts restored.
    /// </summary>
    protected int RestoreCleared(object msb, object vanilla, string target, out int events, out int references)
    {
        events = 0;
        references = 0;
        var partNames = Manifest.Cleared.TryGetValue($"{target}|parts", out var p) ? p.ToHashSet(StringComparer.Ordinal) : new HashSet<string>();
        var eventNames = Manifest.Cleared.TryGetValue($"{target}|events", out var e) ? e.ToHashSet(StringComparer.Ordinal) : new HashSet<string>();
        if (partNames.Count == 0 && eventNames.Count == 0) return 0;

        object Param(object m, string name) => m.GetType().GetProperty(name)?.GetValue(m);
        var restoredParts = new HashSet<string>(StringComparer.Ordinal);
        var neededModels = new HashSet<string>(StringComparer.Ordinal);

        int Restore(string paramName, HashSet<string> names, Action<object> added)
        {
            int count = 0;
            foreach (var (current, original) in Lists(Param(msb, paramName), Param(vanilla, paramName)))
            {
                var have = current.Cast<object>().Select(NameOf).ToHashSet(StringComparer.Ordinal);
                foreach (var item in original.Cast<object>().Where(x => names.Contains(NameOf(x)) && !have.Contains(NameOf(x))).ToList())
                {
                    try
                    {
                        current.Add(item.GetType().GetMethod("DeepCopy", Type.EmptyTypes)!.Invoke(item, null));
                        added(item);
                        count++;
                    }
                    catch (System.Reflection.TargetInvocationException e)
                    {
                        Log.Warn($"{NameOf(item)}: couldn't be restored ({e.InnerException?.GetType().Name}: {e.InnerException?.Message})");
                    }
                }
            }
            return count;
        }

        var parts = Restore("Parts", partNames, x =>
        {
            restoredParts.Add(NameOf(x));
            if (x.GetType().GetProperty("ModelName")?.GetValue(x) is string model) neededModels.Add(model);
        });
        events = Restore("Events", eventNames, _ => { });

        // The models the restored parts place, if a later run removed them
        foreach (var (current, original) in Lists(Param(msb, "Models"), Param(vanilla, "Models")))
        {
            var have = current.Cast<object>().Select(NameOf).ToHashSet(StringComparer.Ordinal);
            foreach (var m in original.Cast<object>().Where(x => neededModels.Contains(NameOf(x)) && !have.Contains(NameOf(x))).ToList())
                current.Add(m.GetType().GetMethod("DeepCopy", Type.EmptyTypes)!.Invoke(m, null));
        }

        // References the clear emptied: an entry's vanilla value back where it names a restored part
        foreach (var paramName in new[] { "Parts", "Regions", "Events" })
            foreach (var (current, original) in Lists(Param(msb, paramName), Param(vanilla, paramName)))
            {
                var byName = original.Cast<object>().GroupBy(NameOf).ToDictionary(g => g.Key ?? "", g => g.First(), StringComparer.Ordinal);
                foreach (var item in current.Cast<object>())
                    if (byName.TryGetValue(NameOf(item) ?? "", out var source))
                        references += RestoreReferences(item, source, restoredParts, 0);
            }

        Manifest.Cleared.Remove($"{target}|parts");
        Manifest.Cleared.Remove($"{target}|events");
        return parts;
    }

    private static string NameOf(object entry) => entry?.GetType().GetProperty("Name")?.GetValue(entry) as string;

    /// <summary>The typed entry lists of an MSB param, paired with the vanilla MSB's list of the same property.</summary>
    private static IEnumerable<(System.Collections.IList Current, System.Collections.IList Original)> Lists(object current, object original)
    {
        if (current == null || original == null) yield break;
        foreach (var prop in current.GetType().GetProperties().Where(p => p.PropertyType.IsGenericType && typeof(System.Collections.IList).IsAssignableFrom(p.PropertyType)))
            if (prop.GetValue(current) is System.Collections.IList a && original.GetType().GetProperty(prop.Name)?.GetValue(original) is System.Collections.IList b)
                yield return (a, b);
    }

    /// <summary>String (and string array) properties, also of nested SoulsFormats structs, that are empty here and name a restored part in the vanilla entry.</summary>
    private static int RestoreReferences(object current, object original, HashSet<string> restored, int depth)
    {
        if (current == null || original == null || depth > 3 || current.GetType() != original.GetType()) return 0;
        int count = 0;
        foreach (var prop in current.GetType().GetProperties(System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.Instance))
        {
            if (prop.GetIndexParameters().Length > 0 || prop.Name is "Name" or "ModelName" or "SibPath") continue;
            if (prop.PropertyType == typeof(string) && prop.CanWrite)
            {
                if (string.IsNullOrEmpty(prop.GetValue(current) as string) && prop.GetValue(original) is string v && restored.Contains(v)) { prop.SetValue(current, v); count++; }
            }
            else if (prop.PropertyType == typeof(string[]))
            {
                if (prop.GetValue(current) is string[] a && prop.GetValue(original) is string[] b)
                    for (int i = 0; i < Math.Min(a.Length, b.Length); i++)
                        if (string.IsNullOrEmpty(a[i]) && b[i] != null && restored.Contains(b[i])) { a[i] = b[i]; count++; }
            }
            else if (prop.PropertyType.IsClass && prop.PropertyType != typeof(string) && !typeof(System.Collections.IEnumerable).IsAssignableFrom(prop.PropertyType)
                     && prop.PropertyType.Namespace == "SoulsFormats")
                count += RestoreReferences(prop.GetValue(current), prop.GetValue(original), restored, depth + 1);
        }
        return count;
    }

    // ---- manifest and report ------------------------------------------------------------------------------------

    /// <summary>
    /// After the caller has added to the log (the param rows applied through the Param Editor): the totals again, the
    /// report rewritten with them, and <see cref="Succeeded"/> brought up to date.
    /// </summary>
    public void UpdateReport()
    {
        Succeeded = Succeeded && Log.Failures == 0;
        Stage = Succeeded ? "Done" : "Finished with failures";

        if (ReportPath == null)
            return;

        try
        {
            Log.Line();
            Log.Line($"{Log.Failures} failed checks, {Log.Warnings} warnings");
            StudioCore.Application.ConfigFiles.WriteLines(ReportPath, Log.Snapshot());
        }
        catch (Exception e)
        {
            Log.Warn($"Could not save the report: {e.Message}");
        }
    }

    private void SaveManifestAndReport()
    {
        try
        {
            if (Manifest != null && ManifestPath != null)
            {
                Directory.CreateDirectory(Path.GetDirectoryName(ManifestPath));
                StudioCore.Application.ConfigFiles.Write(ManifestPath, JsonSerializer.Serialize(Manifest, PortJsonContext.Default.PortManifest));
            }

            if (Request?.Output != null && Directory.Exists(Request.Output.ProjectPath))
            {
                var folder = Path.Combine(Request.Output.ProjectPath, ".smithbox", "port");
                Directory.CreateDirectory(folder);
                ReportPath = Path.Combine(folder, $"{Request.Pair.Id} {Request.SourceMap} to {Request.TargetMap} {DateTime.Now:yyyy-MM-dd HH-mm}.txt");
                Log.Line();
                Log.Line($"{Log.Failures} failed checks, {Log.Warnings} warnings");
                StudioCore.Application.ConfigFiles.WriteLines(ReportPath, Log.Snapshot());
            }
        }
        catch (Exception e)
        {
            Log.Warn($"Could not save the manifest or report: {e.Message}");
        }
    }
}
