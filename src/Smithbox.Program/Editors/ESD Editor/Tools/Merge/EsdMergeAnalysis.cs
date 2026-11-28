using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;

namespace StudioCore.Editors.EsdEditor;

/// <summary>
/// One of this project's containers as the analysis takes it. Built on the UI thread; the readers run on the worker
/// (an open container's ESDs are copies taken on the UI thread, so the worker never reads a live object).
/// </summary>
public class EsdMergeTarget
{
    /// <summary><see cref="EsdMergeSource.KeyOf"/> of the container's path</summary>
    public string Key { get; init; }

    public string Name { get; init; }

    public string Path { get; init; }

    public bool IsBinder { get; init; }

    /// <summary>The editor's container (an EsdContainer)</summary>
    public object Tag { get; init; }

    public Func<List<EsdMergeEsd>> ReadMine { get; init; }

    /// <summary>The game's copy, or null when the game has none</summary>
    public Func<List<EsdMergeEsd>> ReadVanilla { get; init; }
}

/// <summary>The plans for one container: one per ESD with something to do</summary>
public class EsdMergeContainerPlan
{
    public string Name { get; init; }

    /// <summary>Mine; null for a container only they have (see <see cref="EsdMergeAnalysisResult.Unmatched"/>)</summary>
    public EsdMergeTarget Target { get; init; }

    public EsdMergeSourceContainer Source { get; init; }

    public List<EsdMergePlan> Plans { get; } = new();

    public List<EsdMergeProblem> Problems { get; } = new();

    public IEnumerable<EsdMergeItem> Items => Plans.SelectMany(p => p.Items);

    public bool HasUnresolved => Plans.Any(p => p.HasUnresolved);
}

/// <summary>The analysis of one source against this project's containers</summary>
public class EsdMergeAnalysisResult
{
    /// <summary>Containers with something to do (items or problems), in the source's order</summary>
    public List<EsdMergeContainerPlan> Containers { get; } = new();

    /// <summary>Containers only they have (Add Files)</summary>
    public List<EsdMergeSourceContainer> Unmatched { get; } = new();

    public List<EsdMergeProblem> Problems { get; } = new();

    /// <summary>Their containers with nothing to merge (every ESD identical to mine or the game's)</summary>
    public int Identical;

    public IEnumerable<EsdMergeItem> Items => Containers.SelectMany(c => c.Items);

    public bool HasUnresolved => Containers.Any(c => c.HasUnresolved);
}

/// <summary>
/// Runs the merge over every container of a source (Claude/Documentation/ESD Merge Plan.md §7): containers by path,
/// ESDs by name inside them. An ESD only they have is an Esd Added item; a vanilla ESD of a binder they hold whole but
/// lack, which I still have, is an Esd Removed-by-Them item (unticked by default). No editor dependencies.
/// </summary>
public static class EsdMergeAnalysis
{
    /// <param name="catalogFor">The catalogue for a container path (its script kind), for the guard and warnings; may be null</param>
    public static EsdMergeAnalysisResult Run(IReadOnlyList<EsdMergeTarget> targets, EsdMergeSource source,
        EsdMergeOptions options, Func<string, EsdKindCatalog> catalogFor = null, CancellationToken token = default)
    {
        var result = new EsdMergeAnalysisResult();

        if (!source.IsValid)
        {
            result.Problems.Add(source.Error);
            return result;
        }

        result.Problems.AddRange(source.Problems);

        var byKey = targets.GroupBy(t => t.Key).ToDictionary(g => g.Key, g => g.First());

        // A single file has no folder to match by: it pairs with this project's container of the same name
        var byName = targets.GroupBy(t => t.Name, StringComparer.OrdinalIgnoreCase)
            .ToDictionary(g => g.Key, g => g.First(), StringComparer.OrdinalIgnoreCase);

        foreach (var container in source.Containers)
        {
            token.ThrowIfCancellationRequested();

            if (!byKey.TryGetValue(container.Key, out var target) &&
                !(source.Type == EsdMergeSourceType.File && byName.TryGetValue(container.Name, out target)))
            {
                result.Unmatched.Add(container);
                continue;
            }

            var theirs = container.Read();
            if (theirs == null)
            {
                result.Problems.Add(new EsdMergeProblem("Read_Failed", container.Path));
                continue;
            }

            var plan = PlanContainer(target, container, theirs, options with
            {
                SourceIsWhole = options.SourceIsWhole && container.Whole,
                Catalog = catalogFor?.Invoke(target.Path) ?? options.Catalog
            });

            if (plan.Plans.Count == 0 && plan.Problems.Count == 0)
                result.Identical++;
            else
                result.Containers.Add(plan);
        }

        return result;
    }

    /// <summary>One container: their ESDs against mine and the game's, by name (a loose file's one ESD always pairs)</summary>
    public static EsdMergeContainerPlan PlanContainer(EsdMergeTarget target, EsdMergeSourceContainer container,
        List<EsdMergeEsd> theirs, EsdMergeOptions options)
    {
        var plan = new EsdMergeContainerPlan { Name = target.Name, Target = target, Source = container };

        List<EsdMergeEsd> mine;
        List<EsdMergeEsd> vanilla;
        try
        {
            mine = target.ReadMine() ?? new List<EsdMergeEsd>();
            vanilla = target.ReadVanilla?.Invoke();
        }
        catch (Exception e)
        {
            plan.Problems.Add(new EsdMergeProblem("Read_Failed", target.Path, e.Message));
            return plan;
        }

        if (!target.IsBinder)
        {
            // A loose file is one ESD, whatever it is called inside
            var o = theirs.FirstOrDefault();
            var m = mine.FirstOrDefault();
            if (o != null && m != null)
                AddPlan(plan, EsdMerge.Plan(target.Name, vanilla?.FirstOrDefault(), m, o, options));
            return plan;
        }

        var mineByKey = Index(mine);
        var vanillaByKey = vanilla == null ? new Dictionary<string, EsdMergeEsd>() : Index(vanilla);
        var theirKeys = new HashSet<string>();

        foreach (var o in theirs)
        {
            var key = EsdMergeSource.EsdKeyOf(o.Name);
            if (!theirKeys.Add(key))
                continue;

            mineByKey.TryGetValue(key, out var m);
            vanillaByKey.TryGetValue(key, out var v);
            AddPlan(plan, EsdMerge.Plan(m?.Name ?? o.Name, v, m, o, options));
        }

        // A vanilla ESD they dropped from a binder they hold whole
        if (options.SourceIsWhole && vanilla != null)
        {
            foreach (var (key, v) in vanillaByKey)
            {
                if (theirKeys.Contains(key) || !mineByKey.TryGetValue(key, out var m))
                    continue;

                var mineChanged = !m.SameBytes(v) && (m.Esd == null || v.Esd == null || !EsdCompare.SameEsd(m.Esd, v.Esd));
                var removal = new EsdMergePlan { EsdName = m.Name, Vanilla = v, Mine = m };
                removal.Items.Add(new EsdMergeItem
                {
                    Level = EsdMergeLevel.Esd, Kind = EsdMergeKind.RemovedByThem, EsdName = m.Name,
                    Vanilla = v.Esd, Mine = m.Esd, MineChanged = mineChanged,
                    Included = options.IncludeRemovals && !mineChanged
                });
                plan.Plans.Add(removal);
            }
        }

        return plan;
    }

    private static void AddPlan(EsdMergeContainerPlan container, EsdMergePlan plan)
    {
        if (plan.Items.Count > 0 || plan.Problems.Count > 0)
            container.Plans.Add(plan);
    }

    private static Dictionary<string, EsdMergeEsd> Index(List<EsdMergeEsd> list)
    {
        var d = new Dictionary<string, EsdMergeEsd>();
        foreach (var e in list)
            d.TryAdd(EsdMergeSource.EsdKeyOf(e.Name), e);
        return d;
    }
}
