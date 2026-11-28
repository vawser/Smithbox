using SoulsFormats;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text.RegularExpressions;

namespace StudioCore.Editors.EsdEditor;

/// <summary>A conflict the Full Mod merge has to resolve (one per conflicting merge item)</summary>
public sealed class EsdFullModConflict
{
    /// <summary>"t100000 -> 1 -> 12 -> (conditions, hunk 2)"</summary>
    public string InternalPath { get; init; }

    public string ExistingValue { get; init; }
    public string IncomingValue { get; init; }

    /// <summary>Both_Changed, Both_Added, Deleted_Changed or Adds_Problem</summary>
    public string Reason { get; init; }
}

/// <summary>
/// ESD Merge for the Param Editor's Full Mod merge (Claude/Documentation/ESD Merge Plan.md §9, P6, D6): merges a later
/// mod's ESD (a talk / chr / menu binder entry, or a loose .esd) into the earlier result, three-way against the game's
/// copy (two-way when there is none), states merged list by list and both-added states renumbered. Their changes and
/// additions are taken, each conflict is decided by the caller (strategy or saved resolution: true takes theirs), and
/// what they removed is never removed: a later mod leaving a state out isn't asking for it to go. Take as new ID and
/// the talk-list slot fix aren't applied here (a both-added entry machine is a conflict; a shared slot is a warning).
/// No editor dependencies.
/// </summary>
public static class EsdFullModMerge
{
    private static readonly Regex LooseEsd = new(@"\.esd(\.dcx)?$", RegexOptions.IgnoreCase);
    private static readonly Regex EsdBinder = new(@"\.(talkesdbnd|chresdbnd|menuesdbnd)(\.dcx)?$", RegexOptions.IgnoreCase);

    /// <summary>A binder entry that is an ESD (name ends .esd)</summary>
    public static bool IsEsdEntry(string name) => !string.IsNullOrEmpty(name) && name.EndsWith(".esd", StringComparison.OrdinalIgnoreCase);

    /// <summary>A talk / chr / menu ESD binder</summary>
    public static bool IsEsdBinder(string relativePath) => EsdBinder.IsMatch(relativePath ?? "");

    /// <summary>A loose ESD file (DS2's ezstate, DES's loose talk and menu files, chr/c0000.esd)</summary>
    public static bool IsLooseEsdFile(string relativePath) => LooseEsd.IsMatch(relativePath ?? "");

    /// <summary>
    /// Merge <paramref name="theirsBytes"/> into <paramref name="mineBytes"/> (both as stored: a binder entry's bytes,
    /// or a loose file's, DCX or not). <paramref name="merged"/> is written in mine's format and compression (DES:
    /// DLSE, through the converter with mine's source), or is mine's bytes when nothing was taken.
    /// <paramref name="warnings"/> lists problems and the merge's warnings (a shared talk-list slot …). False (with
    /// <paramref name="error"/>) when a side doesn't read as an ESD, the formats differ, or a DES result breaks DES's
    /// limits, so the caller falls back to a whole-entry conflict.
    /// </summary>
    public static bool TryMerge(byte[] mineBytes, byte[] theirsBytes, byte[] vanillaBytes, string name, EsdKindCatalog catalog,
        Func<EsdFullModConflict, bool> takeTheirs, out byte[] merged, out int applied, out List<string> warnings, out string error)
    {
        merged = null;
        applied = 0;
        warnings = new List<string>();
        error = null;

        try
        {
            // Mine is read here (not through EsdMergeEsd) to keep what writing it back needs
            ESD target;
            EsdDlseSource source = null;
            DCX.Type compression;
            var dlse = IsDlse(mineBytes);

            if (dlse)
            {
                var d = ESDDLSE.Read(mineBytes);
                compression = d.Compression;
                target = EsdDlseConvert.ToEsd(d, out source);
            }
            else
            {
                target = ESD.Read(mineBytes);
                compression = target.Compression;
            }

            var mine = new EsdMergeEsd(target) { Name = name, Bytes = mineBytes };
            var theirs = new EsdMergeEsd { Name = name, Bytes = theirsBytes };
            var vanilla = vanillaBytes is { Length: > 0 } ? new EsdMergeEsd { Name = name, Bytes = vanillaBytes } : null;

            if (theirs.ReadFailed)
            {
                error = $"{name}: not an ESD";
                return false;
            }

            var plan = EsdMerge.Plan(name, vanilla, mine, theirs, new EsdMergeOptions
            {
                SourceIsWhole = true,
                ConflictMode = EsdMergeConflictMode.KeepMine,
                MergeLists = true,
                Catalog = catalog
            });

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
                    case EsdMergeKind.Added:
                    case EsdMergeKind.Changed:
                    case EsdMergeKind.Merged:
                        item.Included = true;
                        any = true;
                        break;

                    case EsdMergeKind.Conflict:
                        var conflict = new EsdFullModConflict
                        {
                            InternalPath = item.Path,
                            ExistingValue = DescribeSide(item, item.Mine),
                            IncomingValue = DescribeSide(item, item.Theirs),
                            Reason = item.Reason
                        };

                        item.Included = true;
                        item.Choice = takeTheirs(conflict) ? EsdMergeChoice.Theirs : EsdMergeChoice.Mine;
                        any |= item.Choice == EsdMergeChoice.Theirs;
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

            var before = dlse ? EsdDlseConvert.Problems(target).Count : 0;
            var result = EsdMerge.Apply(target, plan.Items);
            applied = result.Applied;

            if (dlse && EsdDlseConvert.Problems(target).Count > before)
            {
                result.Change?.Undo();
                error = $"{name}: Des_Limit";
                return false;
            }

            warnings.AddRange(result.FailedItems.Select(f => $"kept the earlier one: {f}"));
            warnings.AddRange(plan.Items.Where(i => i.Included).SelectMany(i => i.Warnings.Select(w => $"{i.Path}: {w}")));
            warnings.AddRange(plan.Items.Where(i => i.TakesTheirs && i.Renumbered).Select(i => $"renumbered: {i.Path}"));

            if (applied == 0)
                merged = mineBytes;
            else
                merged = dlse ? EsdDlseConvert.FromEsd(target, source).Write(compression) : target.Write(compression);
            return true;
        }
        catch (Exception e)
        {
            error = e.Message;
            return false;
        }
    }

    private static bool IsDlse(byte[] data)
    {
        Memory<byte> raw = DCX.Is(data) ? DCX.Decompress(data) : data;
        return raw.Length >= 4 && raw.Span[..4].SequenceEqual("DLSE"u8);
    }

    /// <summary>One side of an item as plain text for a conflict table: "-" when absent</summary>
    public static string DescribeSide(EsdMergeItem item, object side)
    {
        switch (side)
        {
            case null:
                return "-";

            case ESD esd:
                return string.Format(CultureInfo.InvariantCulture, "{0} (count {1})", esd.Name ?? "", esd.DarkSoulsCount);

            case Dictionary<long, ESD.State> machine:
                return string.Format(CultureInfo.InvariantCulture, "{0} states", machine.Count);

            case ESD.State when item.Level == EsdMergeLevel.Lists && item.Parent?.Lists is { } lists:
            {
                var hunk = lists.Hunks[item.HunkIndex];
                var items = side == item.Mine ? hunk.Mine : hunk.Theirs;
                return string.Format(CultureInfo.InvariantCulture, "{0}: {1} items", hunk.Where, items.Count);
            }

            case ESD.State s:
                return string.Format(CultureInfo.InvariantCulture, "{0} commands, {1} conditions",
                    s.EntryCommands.Count + s.WhileCommands.Count + s.ExitCommands.Count, s.Conditions.Count);
        }

        return side.ToString();
    }
}
