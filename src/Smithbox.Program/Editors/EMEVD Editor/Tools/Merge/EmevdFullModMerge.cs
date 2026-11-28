using SoulsFormats;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text.RegularExpressions;

namespace StudioCore.Editors.EmevdEditor;

/// <summary>A conflict the Full Mod merge has to resolve (one per conflicting merge item)</summary>
public sealed class EmevdFullModConflict
{
    /// <summary>"m10_00_00_00 -> 12345 -> (lines, hunk 2)"</summary>
    public string InternalPath { get; init; }

    public string ExistingValue { get; init; }
    public string IncomingValue { get; init; }

    /// <summary>Both_Changed, Both_Added, Deleted_Changed, or why the lines couldn't be merged (Skip_Target …)</summary>
    public string Reason { get; init; }
}

/// <summary>
/// EMEVD Merge for the Param Editor's Full Mod merge (Claude/Documentation/EMEVD Merge Plan.md §9, P6, D6): merges a
/// later mod's loose event file into the earlier result, three-way against the game's copy (two-way when there is
/// none), events merged line by line. Their changes and additions are taken, each conflict is decided by the caller
/// (strategy or saved resolution: true takes theirs), and what they removed is never removed: a later mod leaving an
/// event out isn't asking for it to go. Take as new ID isn't offered here (a both-added ID is a conflict), and calls
/// across files aren't followed (each file is merged on its own). No editor dependencies.
/// </summary>
public static class EmevdFullModMerge
{
    private static readonly Regex EmevdName = new(@"\.emevd(\.dcx)?$", RegexOptions.IgnoreCase);

    /// <summary>A loose event file: event/….emevd(.dcx)</summary>
    public static bool IsEmevdFile(string relativePath)
    {
        if (string.IsNullOrWhiteSpace(relativePath))
            return false;

        var path = relativePath.Replace('\\', '/').TrimStart('/');
        return EmevdName.IsMatch(path) && path.StartsWith("event/", StringComparison.OrdinalIgnoreCase);
    }

    /// <summary>
    /// Merge <paramref name="theirsBytes"/> into <paramref name="mineBytes"/> (both as stored, DCX or not).
    /// <paramref name="merged"/> is written with mine's compression, or is mine's bytes when nothing was taken.
    /// <paramref name="warnings"/> lists merged events whose chosen lines couldn't be fitted (mine kept) and events
    /// left out. False (with <paramref name="error"/>) when a side doesn't read as an EMEVD or the formats differ, so
    /// the caller falls back to a whole-file conflict.
    /// </summary>
    public static bool TryMerge(byte[] mineBytes, byte[] theirsBytes, byte[] vanillaBytes, string name, EmevdCatalog catalog,
        Func<EmevdFullModConflict, bool> takeTheirs, out byte[] merged, out int applied, out List<string> warnings, out string error)
    {
        merged = null;
        applied = 0;
        warnings = new List<string>();
        error = null;

        try
        {
            var mine = new EmevdMergeFile { Name = name, Bytes = mineBytes };
            var theirs = new EmevdMergeFile { Name = name, Bytes = theirsBytes };
            var vanilla = vanillaBytes is { Length: > 0 } ? new EmevdMergeFile { Name = name, Bytes = vanillaBytes } : null;

            if (mine.ReadFailed || theirs.ReadFailed)
            {
                error = $"{name}: not an EMEVD";
                return false;
            }

            var plan = EmevdMerge.Plan(name, vanilla, mine, theirs, new EmevdMergeOptions
            {
                SourceIsWhole = true,
                ConflictMode = EmevdMergeConflictMode.KeepMine,
                MergeLines = true,
                Catalog = catalog
            });

            // Left out but not fatal: the rest of the file still merges
            foreach (var problem in plan.Problems)
            {
                if (problem.Code is "Read_Failed" or "Format_Mismatch" or "Mine_Missing")
                {
                    error = $"{problem.Code} {problem.Subject} {problem.Detail}".Trim();
                    return false;
                }

                warnings.Add($"{problem.Code} {problem.Subject} {problem.Detail}".Trim());
            }

            var any = false;

            foreach (var item in plan.Items)
            {
                switch (item.Kind)
                {
                    case EmevdMergeKind.Added:
                    case EmevdMergeKind.Changed:
                    case EmevdMergeKind.Merged:
                        item.Included = true;
                        any = true;
                        break;

                    case EmevdMergeKind.Conflict:
                        var conflict = new EmevdFullModConflict
                        {
                            InternalPath = item.Path,
                            ExistingValue = DescribeSide(item, item.Mine),
                            IncomingValue = DescribeSide(item, item.Theirs),
                            Reason = item.Reason
                        };

                        item.Included = true;
                        item.Choice = takeTheirs(conflict) ? EmevdMergeChoice.Theirs : EmevdMergeChoice.Mine;
                        any |= item.Choice == EmevdMergeChoice.Theirs;
                        break;

                    // RemovedByThem: never applied
                    default:
                        item.Included = false;
                        break;
                }
            }

            if (!any)
            {
                merged = mineBytes;
                return true;
            }

            var target = mine.Emevd;
            var result = EmevdMerge.Apply(target, plan.Items);
            applied = result.Applied;
            warnings.AddRange(result.FailedItems.Select(f => $"kept the earlier lines: {f}"));
            warnings.AddRange(plan.Items.Where(i => i.Included).SelectMany(i => i.Warnings.Select(w => $"{i.Path}: {w}")));

            merged = applied == 0 ? mineBytes : target.Write();
            return true;
        }
        catch (Exception e)
        {
            error = e.Message;
            return false;
        }
    }

    /// <summary>One side of an item as plain text for a conflict table: "-" when absent</summary>
    public static string DescribeSide(EmevdMergeItem item, object side)
    {
        switch (side)
        {
            case null:
                return "-";

            case EMEVD file:
                return string.Format(CultureInfo.InvariantCulture, "{0} linked files, {1} bytes of strings", file.LinkedFileOffsets.Count, file.StringData?.Length ?? 0);

            case EMEVD.Event ev when item.Level == EmevdMergeLevel.Header:
                return ev.RestBehavior.ToString();

            case EMEVD.Event ev when item.Level == EmevdMergeLevel.Lines && item.Parent?.LineMerge is { } lines:
            {
                var hunk = lines.Hunks[item.HunkIndex];
                var mine = side == item.Mine;
                var start = mine ? hunk.MineStart : hunk.TheirsStart;
                var count = mine ? hunk.MineCount : hunk.TheirsCount;
                var shown = ev.Instructions.Skip(start).Take(Math.Min(count, 4)).Select(i => $"{i.Bank}[{i.ID:D2}]");
                return count == 0
                    ? "(no lines)"
                    : string.Format(CultureInfo.InvariantCulture, "lines {0}-{1}: {2}{3}", start, start + count - 1,
                        string.Join(" ", shown), count > 4 ? " …" : "");
            }

            case EMEVD.Event ev:
                return string.Format(CultureInfo.InvariantCulture, "{0} lines, {1} parameters, {2}", ev.Instructions.Count, ev.Parameters.Count, ev.RestBehavior);
        }

        return side.ToString();
    }
}
