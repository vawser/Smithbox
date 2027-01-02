#nullable enable
using StudioCore.Editors.GparamEditor;
using StudioCore.Editors.MapEditor;
using StudioCore.Editors.ParamEditor;
using StudioCore.Editors.TimeActEditor;
using StudioCore.Interface;
using System;
using System.Collections.Generic;
using System.Linq;

namespace StudioCore.Editors.Common;

/// <summary>
/// Entry-level merges used by the localized loaders: layers are applied from lowest to highest priority so a
/// translated project file can override only the entries it defines while the rest keep falling back to the base
/// language pack and then the bundled English file.
/// </summary>
public static class LocalizedDataMerge
{
    #region Language nodes

    public static void MergeTextNodes(List<ParamCategoryTextEntry>? target, IEnumerable<ParamCategoryTextEntry>? higher)
    {
        if (target == null || higher == null)
            return;

        foreach (var node in higher)
        {
            if (node == null || string.IsNullOrEmpty(node.Language) || string.IsNullOrEmpty(node.Text))
                continue;

            var existing = target.FirstOrDefault(e => string.Equals(e.Language, node.Language, StringComparison.OrdinalIgnoreCase));
            if (existing != null)
                existing.Text = node.Text;
            else
                target.Add(new ParamCategoryTextEntry(node.Language, node.Text));
        }
    }

    public static void MergeTextNodes(List<GparamCategoryTextEntry>? target, IEnumerable<GparamCategoryTextEntry>? higher)
    {
        if (target == null || higher == null)
            return;

        foreach (var node in higher)
        {
            if (node == null || string.IsNullOrEmpty(node.Language) || string.IsNullOrEmpty(node.Text))
                continue;

            var existing = target.FirstOrDefault(e => string.Equals(e.Language, node.Language, StringComparison.OrdinalIgnoreCase));
            if (existing != null)
                existing.Text = node.Text;
            else
                target.Add(new GparamCategoryTextEntry(node.Language, node.Text));
        }
    }

    /// <summary>Finds a text node in the current language, else English, else empty.</summary>
    public static string GetLocalizedText(IEnumerable<ParamCategoryTextEntry>? nodes, string language)
    {
        if (nodes == null)
            return "";

        var list = nodes as IList<ParamCategoryTextEntry> ?? nodes.ToList();
        return list.FirstOrDefault(e => e != null && string.Equals(e.Language, language, StringComparison.OrdinalIgnoreCase))?.Text
            ?? list.FirstOrDefault(e => e != null && string.Equals(e.Language, LocalizedAssetResolver.EnglishFolder, StringComparison.OrdinalIgnoreCase))?.Text
            ?? "";
    }

    public static string GetLocalizedText(IEnumerable<GparamCategoryTextEntry>? nodes, string language)
    {
        if (nodes == null)
            return "";

        var list = nodes as IList<GparamCategoryTextEntry> ?? nodes.ToList();
        return list.FirstOrDefault(e => e != null && string.Equals(e.Language, language, StringComparison.OrdinalIgnoreCase))?.Text
            ?? list.FirstOrDefault(e => e != null && string.Equals(e.Language, LocalizedAssetResolver.EnglishFolder, StringComparison.OrdinalIgnoreCase))?.Text
            ?? "";
    }

    #endregion

    #region Parameter annotations

    public static void MergeParamAnnotationEntries(List<ParamAnnotationEntry> target, IEnumerable<ParamAnnotationEntry>? higher)
    {
        if (higher == null)
            return;

        foreach (var entry in higher)
        {
            if (entry == null || string.IsNullOrEmpty(entry.Param))
                continue;

            entry.Fields ??= new();
            var existing = target.FirstOrDefault(e => string.Equals(e.Param, entry.Param, StringComparison.OrdinalIgnoreCase));
            if (existing == null)
            {
                target.Add(entry);
                continue;
            }

            if (!string.IsNullOrEmpty(entry.Name))
                existing.Name = entry.Name;
            if (!string.IsNullOrEmpty(entry.Description))
                existing.Description = entry.Description;
            if (!string.IsNullOrEmpty(entry.Type))
                existing.Type = entry.Type;

            MergeParamAnnotationFields(existing, entry.Fields);
        }
    }

    private static void MergeParamAnnotationFields(ParamAnnotationEntry existing, IEnumerable<ParamAnnotationFieldEntry>? fields)
    {
        if (fields == null)
            return;

        existing.Fields ??= new();
        foreach (var field in fields)
        {
            if (field == null || string.IsNullOrEmpty(field.Field))
                continue;

            var current = existing.Fields.FirstOrDefault(e => string.Equals(e.Field, field.Field, StringComparison.OrdinalIgnoreCase));
            if (current == null)
            {
                existing.Fields.Add(field);
                continue;
            }

            if (!string.IsNullOrEmpty(field.Name))
                current.Name = field.Name;
            if (!string.IsNullOrEmpty(field.Description))
                current.Description = field.Description;
        }
    }

    #endregion

    #region Row names

    public static void MergeRowNameParams(List<RowNameParam> target, IEnumerable<RowNameParam>? higher)
    {
        if (higher == null)
            return;

        foreach (var param in higher)
        {
            if (param == null || string.IsNullOrEmpty(param.Name))
                continue;

            param.Entries ??= new();
            var existing = target.FirstOrDefault(e => string.Equals(e.Name, param.Name, StringComparison.OrdinalIgnoreCase));
            if (existing == null)
            {
                target.Add(param);
                continue;
            }

            existing.Entries ??= new();
            foreach (var row in param.Entries)
            {
                if (row == null)
                    continue;

                var currentRow = existing.Entries.FirstOrDefault(e => e.ID == row.ID);
                if (currentRow == null)
                {
                    existing.Entries.Add(row);
                    continue;
                }

                if (row.Entries != null)
                    currentRow.Entries = row.Entries;
            }
        }
    }

    #endregion

    #region Enums

    public static void MergeParamEnumEntries(List<ParamEnumEntry> target, IEnumerable<ParamEnumEntry>? higher)
    {
        if (higher == null)
            return;

        foreach (var entry in higher)
        {
            if (entry == null || string.IsNullOrEmpty(entry.Key))
                continue;

            entry.Names ??= new();
            entry.Options ??= new();

            var existing = target.FirstOrDefault(e => string.Equals(e.Key, entry.Key, StringComparison.OrdinalIgnoreCase));
            if (existing == null)
            {
                target.Add(entry);
                continue;
            }

            MergeParamEnumEntry(existing, entry);
        }
    }

    public static void MergeParamEnumEntry(ParamEnumEntry target, ParamEnumEntry higher)
    {
        target.Names ??= new();
        MergeTextNodes(target.Names, higher.Names);

        target.Options ??= new();
        foreach (var option in higher.Options ?? new())
        {
            if (option == null || string.IsNullOrEmpty(option.Key))
                continue;

            option.Names ??= new();
            option.Descriptions ??= new();

            var existing = target.Options.FirstOrDefault(e => string.Equals(e.Key, option.Key, StringComparison.OrdinalIgnoreCase));
            if (existing == null)
            {
                target.Options.Add(option);
                continue;
            }

            existing.Names ??= new();
            existing.Descriptions ??= new();
            MergeTextNodes(existing.Names, option.Names);
            MergeTextNodes(existing.Descriptions, option.Descriptions);
        }
    }

    public static void MergeGparamEnumEntries(List<GparamEnumEntry> target, IEnumerable<GparamEnumEntry>? higher)
    {
        if (higher == null)
            return;

        foreach (var entry in higher)
        {
            if (entry == null || string.IsNullOrEmpty(entry.Key))
                continue;

            entry.Names ??= new();
            entry.Options ??= new();

            var existing = target.FirstOrDefault(e => string.Equals(e.Key, entry.Key, StringComparison.OrdinalIgnoreCase));
            if (existing == null)
            {
                target.Add(entry);
                continue;
            }

            existing.Names ??= new();
            MergeTextNodes(existing.Names, entry.Names);
            existing.Options ??= new();

            foreach (var option in entry.Options)
            {
                if (option == null || string.IsNullOrEmpty(option.Key))
                    continue;

                option.Names ??= new();
                var currentOption = existing.Options.FirstOrDefault(e => string.Equals(e.Key, option.Key, StringComparison.OrdinalIgnoreCase));
                if (currentOption == null)
                {
                    existing.Options.Add(option);
                    continue;
                }

                currentOption.Names ??= new();
                MergeTextNodes(currentOption.Names, option.Names);
            }
        }
    }

    #endregion

    #region Categories

    public static void MergeParamCategoryEntries(List<ParamCategoryEntry> target, IEnumerable<ParamCategoryEntry>? higher)
    {
        if (higher == null)
            return;

        foreach (var entry in higher)
        {
            if (entry == null || string.IsNullOrEmpty(entry.Key))
                continue;

            entry.DisplayNames ??= new();
            var existing = target.FirstOrDefault(e => string.Equals(e.Key, entry.Key, StringComparison.OrdinalIgnoreCase));
            if (existing == null)
            {
                target.Add(entry);
                continue;
            }

            existing.DisplayNames ??= new();
            foreach (var name in entry.DisplayNames)
            {
                if (name == null || string.IsNullOrEmpty(name.Language) || string.IsNullOrEmpty(name.Name))
                    continue;

                var current = existing.DisplayNames.FirstOrDefault(e =>
                    string.Equals(e.Language, name.Language, StringComparison.OrdinalIgnoreCase));
                if (current != null)
                    current.Name = name.Name;
                else
                    existing.DisplayNames.Add(name);
            }

            if (entry.Params != null && entry.Params.Count > 0)
                existing.Params = entry.Params;
            existing.ForceBottom |= entry.ForceBottom;
            existing.ForceTop |= entry.ForceTop;
        }
    }

    #endregion

    #region Gparam annotations

    public static void MergeGparamAnnotationEntries(List<GparamAnnotationEntry> target, IEnumerable<GparamAnnotationEntry>? higher)
    {
        if (higher == null)
            return;

        foreach (var entry in higher)
        {
            if (entry == null || string.IsNullOrEmpty(entry.ID))
                continue;

            entry.Fields ??= new();
            var existing = target.FirstOrDefault(e => string.Equals(e.ID, entry.ID, StringComparison.OrdinalIgnoreCase));
            if (existing == null)
            {
                target.Add(entry);
                continue;
            }

            if (!string.IsNullOrEmpty(entry.Name))
                existing.Name = entry.Name;
            if (!string.IsNullOrEmpty(entry.Description))
                existing.Description = entry.Description;
            existing.IsObsolete |= entry.IsObsolete;

            existing.Fields ??= new();
            foreach (var field in entry.Fields)
            {
                if (field == null || string.IsNullOrEmpty(field.ID))
                    continue;

                var current = existing.Fields.FirstOrDefault(e => string.Equals(e.ID, field.ID, StringComparison.OrdinalIgnoreCase));
                if (current == null)
                {
                    existing.Fields.Add(field);
                    continue;
                }

                if (!string.IsNullOrEmpty(field.Name))
                    current.Name = field.Name;
                if (!string.IsNullOrEmpty(field.Description))
                    current.Description = field.Description;
                if (!string.IsNullOrEmpty(field.Type))
                    current.Type = field.Type;
                if (!string.IsNullOrEmpty(field.Enum))
                    current.Enum = field.Enum;
                current.IsBoolean |= field.IsBoolean;
            }
        }
    }

    #endregion

    #region Graph / Row FMG annotations

    public static void MergeGraphAnnotations(GraphAnnotations target, GraphAnnotations? higher)
    {
        if (higher?.Groups == null)
            return;

        target.Groups ??= new();
        foreach (var entry in higher.Groups)
        {
            if (entry == null)
                continue;

            var existing = target.Groups.FirstOrDefault(e =>
                string.Equals(e.Param, entry.Param, StringComparison.OrdinalIgnoreCase) &&
                string.Equals(e.RowID, entry.RowID, StringComparison.OrdinalIgnoreCase));
            if (existing == null)
            {
                target.Groups.Add(entry);
                continue;
            }

            if (!string.IsNullOrEmpty(entry.X))
                existing.X = entry.X;
            if (!string.IsNullOrEmpty(entry.Y))
                existing.Y = entry.Y;
        }
    }

    public static void MergeRowFmgAnnotations(RowFmgAnnotations target, RowFmgAnnotations? higher)
    {
        if (higher?.Entries == null)
            return;

        target.Entries ??= new();
        foreach (var entry in higher.Entries)
        {
            if (entry == null || string.IsNullOrEmpty(entry.Param))
                continue;

            var existing = target.Entries.FirstOrDefault(e =>
                string.Equals(e.Param, entry.Param, StringComparison.OrdinalIgnoreCase));
            if (existing == null)
            {
                target.Entries.Add(entry);
                continue;
            }

            if (!string.IsNullOrEmpty(entry.FmgName_Base))
                existing.FmgName_Base = entry.FmgName_Base;
            if (!string.IsNullOrEmpty(entry.FmgName_DLC1))
                existing.FmgName_DLC1 = entry.FmgName_DLC1;
            if (!string.IsNullOrEmpty(entry.FmgName_DLC2))
                existing.FmgName_DLC2 = entry.FmgName_DLC2;
        }
    }

    #endregion

    #region TAE annotations

    public static void MergeTimeActAnnotations(TimeActAnnotations target, TimeActAnnotations? higher)
    {
        if (higher?.Events == null)
            return;

        target.Events ??= new();
        foreach (var ev in higher.Events)
        {
            if (ev == null)
                continue;

            ev.Fields ??= new();
            var existing = target.Events.FirstOrDefault(e => e.ID == ev.ID);
            if (existing == null)
            {
                target.Events.Add(ev);
                continue;
            }

            existing.Fields ??= new();
            foreach (var field in ev.Fields)
            {
                if (field == null || string.IsNullOrEmpty(field.Field))
                    continue;

                var current = existing.Fields.FirstOrDefault(e =>
                    string.Equals(e.Field, field.Field, StringComparison.OrdinalIgnoreCase));
                if (current == null)
                {
                    existing.Fields.Add(field);
                    continue;
                }

                if (!string.IsNullOrEmpty(field.Name))
                    current.Name = field.Name;
                if (!string.IsNullOrEmpty(field.Description))
                    current.Description = field.Description;
            }
        }
    }

    #endregion

    #region Asset Masks

    public static void MergeAssetMaskEntries(List<AssetMaskEntry> target, AssetMaskEntry? higher)
    {
        if (higher == null || string.IsNullOrEmpty(higher.model))
            return;

        var existing = target.FirstOrDefault(e => e != null && string.Equals(e.model, higher.model, StringComparison.OrdinalIgnoreCase));
        if (existing == null)
        {
            target.Add(higher);
            return;
        }

        existing.section_one = MergeAssetMaskSection(existing.section_one, higher.section_one);
        existing.section_two = MergeAssetMaskSection(existing.section_two, higher.section_two);
        existing.section_three = MergeAssetMaskSection(existing.section_three, higher.section_three);
    }

    private static List<AssetMaskSection>? MergeAssetMaskSection(List<AssetMaskSection>? target, List<AssetMaskSection>? higher)
    {
        if (higher == null)
            return target;

        target ??= new List<AssetMaskSection>();
        foreach (var section in higher)
        {
            if (section == null || string.IsNullOrEmpty(section.mask))
                continue;

            var existing = target.FirstOrDefault(e => e != null && string.Equals(e.mask, section.mask, StringComparison.OrdinalIgnoreCase));
            if (existing == null)
            {
                target.Add(section);
                continue;
            }

            if (!string.IsNullOrEmpty(section.name))
                existing.name = section.name;
        }

        return target;
    }

    #endregion

    #region Map Object Names

    public static void MergeMapObjectNames(Dictionary<string, MapObjectNameMapEntry> target, MapObjectNameMapEntry? higher)
    {
        if (higher == null || string.IsNullOrEmpty(higher.Name))
            return;

        higher.Entries ??= new();
        if (!target.TryGetValue(higher.Name, out var existing) || existing == null)
        {
            target[higher.Name] = higher;
            return;
        }

        existing.Entries ??= new();
        foreach (var entry in higher.Entries)
        {
            if (entry == null || string.IsNullOrEmpty(entry.ID))
                continue;

            var current = existing.Entries.FirstOrDefault(e =>
                string.Equals(e.ID, entry.ID, StringComparison.OrdinalIgnoreCase));
            if (current == null)
                existing.Entries.Add(entry);
            else if (!string.IsNullOrEmpty(entry.Name))
                current.Name = entry.Name;
        }
    }

    #endregion
}
