using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;

namespace StudioCore.Editors.EmevdEditor;

/// <summary>
/// One of this project's files as the analysis takes it. Built on the UI thread; the readers run on the worker (an
/// open file's mine is a copy taken on the UI thread, so the worker never reads a live object).
/// </summary>
public class EmevdMergeTarget
{
    /// <summary><see cref="EmevdMergeSource.KeyOf"/> of the file's name</summary>
    public string Key { get; init; }

    public string Name { get; init; }

    /// <summary>The editor's file (an EmevdFileWrapper)</summary>
    public object Tag { get; init; }

    public Func<EmevdMergeFile> ReadMine { get; init; }

    /// <summary>The game's copy, or null when the game has none</summary>
    public Func<EmevdMergeFile> ReadVanilla { get; init; }
}

/// <summary>The analysis of one source against this project's files</summary>
public class EmevdMergeAnalysisResult
{
    /// <summary>Plans with something to do (items or problems), in file order</summary>
    public List<EmevdMergeFilePlan> Plans { get; } = new();

    /// <summary>The target each plan is for, by plan; null for an unmatched file</summary>
    public Dictionary<EmevdMergeFilePlan, EmevdMergeTarget> TargetOf { get; } = new();

    /// <summary>Files only they have (each also has a plan with one File item)</summary>
    public List<EmevdMergeSourceFile> Unmatched { get; } = new();

    public List<EmevdMergeProblem> Problems { get; } = new();

    /// <summary>Their files identical to mine or the game's</summary>
    public int Identical;

    public IEnumerable<EmevdMergeItem> Items => Plans.SelectMany(p => p.Items);

    public bool HasUnresolved => Plans.Any(p => p.HasUnresolved);

    /// <summary>What new IDs must avoid (set by <see cref="EmevdMergeLinks.SuggestNewIds"/>)</summary>
    public EmevdMergeLinks.IdContext IdContext;
}

/// <summary>Runs the merge over every file of a source (Claude/Documentation/EMEVD Merge Plan.md §7). No editor dependencies.</summary>
public static class EmevdMergeAnalysis
{
    public static EmevdMergeAnalysisResult Run(IReadOnlyList<EmevdMergeTarget> targets, EmevdMergeSource source,
        EmevdMergeOptions options, CancellationToken token = default)
    {
        var result = new EmevdMergeAnalysisResult();

        if (!source.IsValid)
        {
            result.Problems.Add(source.Error);
            return result;
        }

        result.Problems.AddRange(source.Problems);

        var byKey = targets.GroupBy(t => t.Key).ToDictionary(g => g.Key, g => g.First());

        foreach (var file in source.Files)
        {
            token.ThrowIfCancellationRequested();

            var theirs = file.Read();
            if (theirs == null)
            {
                result.Problems.Add(new EmevdMergeProblem("Read_Failed", file.Path));
                continue;
            }

            var fileOptions = options with { SourceIsWhole = options.SourceIsWhole && file.Whole };

            if (!byKey.TryGetValue(file.Key, out var target))
            {
                var added = EmevdMerge.Plan(file.Name, null, null, theirs, fileOptions);
                result.Unmatched.Add(file);
                result.Plans.Add(added);
                result.TargetOf[added] = null;
                continue;
            }

            var mine = target.ReadMine();
            var vanilla = target.ReadVanilla?.Invoke();

            var plan = EmevdMerge.Plan(target.Name, vanilla, mine, theirs, fileOptions);

            if (plan.Items.Count == 0 && plan.Problems.Count == 0)
            {
                result.Identical++;
                continue;
            }

            result.Plans.Add(plan);
            result.TargetOf[plan] = target;
        }

        // Dependencies (§4) and new IDs (§5). Mine's IDs of a file without a plan are read only if a new ID needs them
        // (a shared file's new ID checks every file)
        EmevdMergeLinks.Link(result, options.Catalog, options.SharedFiles);

        var mineIds = new Dictionary<string, IReadOnlyCollection<long>>();
        EmevdMergeLinks.SuggestNewIds(result, new EmevdMergeLinks.IdContext
        {
            AllFiles = byKey.Keys.ToList(),
            SharedFiles = options.SharedFiles,
            MineIds = key =>
            {
                if (mineIds.TryGetValue(key, out var ids))
                    return ids;

                var plan = result.Plans.FirstOrDefault(p => EmevdMergeSource.KeyOf(p.FileName) == key && result.TargetOf[p] != null);
                var file = plan?.Mine ?? (byKey.TryGetValue(key, out var t) ? t.ReadMine() : null);
                ids = file?.Emevd?.Events.Select(e => e.ID).ToHashSet() ?? new HashSet<long>();
                mineIds[key] = ids;
                return ids;
            }
        });

        return result;
    }
}
