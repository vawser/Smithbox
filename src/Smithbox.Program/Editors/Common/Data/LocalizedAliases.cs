#nullable enable
using StudioCore.Application;
using StudioCore.Editors.MetadataEditor;
using StudioCore.Interface;
using StudioCore.Logger;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;
using System.Threading.Tasks;

namespace StudioCore.Editors.Common;

/// <summary>
/// Loads the project alias store with language support. Priority for each alias type:
/// <list type="number">
/// <item><c>.smithbox/Assets/Aliases/&lt;Game&gt;/&lt;Lang&gt;/&lt;Type&gt;.json</c> (project-level localization)</item>
/// <item><c>Assets/Aliases/&lt;Game&gt;/&lt;Lang&gt;/&lt;Type&gt;.json</c> (base language pack)</item>
/// <item><c>.smithbox/Assets/Aliases/&lt;Type&gt;.json</c> (legacy flat project file)</item>
/// <item><c>Assets/Aliases/&lt;Game&gt;/&lt;Type&gt;.json</c> (bundled English)</item>
/// </list>
/// Entries of the same type are merged by <see cref="AliasEntry.ID"/>: a higher layer replaces the same ID and
/// keeps entries it does not define from the lower layers.
/// </summary>
public static class LocalizedAliases
{
    public static List<LocalizedAssetCandidate> GetCandidates(LocalizedAssetResolver resolver, ProjectType gameType,
        ProjectAliasType type)
    {
        var game = ProjectUtils.GetGameDirectory(gameType);
        var file = $"{type}.json";
        var baseLayout = $"Aliases/{game}/{file}";

        return resolver.GetCandidates(
            LocalizedAssetResolver.InsertLanguageFolder(baseLayout, resolver.LanguageFolder),
            LocalizedAssetResolver.InsertLanguageFolder(baseLayout, resolver.LanguageFolder),
            $"Aliases/{file}",
            baseLayout);
    }

    /// <summary>
    /// Loads the merged alias store. <paramref name="useBase"/> gates the base layers (bundled language pack and
    /// English) and <paramref name="useProject"/> the project layers (localized and legacy flat).
    /// </summary>
    public static AliasStore Load(LocalizedAssetResolver resolver, ProjectType gameType, bool useBase, bool useProject,
        Action<string, Exception>? onDeserializeError = null, Action<string>? onUnreadableProjectFile = null)
    {
        var store = new AliasStore();

        foreach (var type in Enum.GetValues<ProjectAliasType>())
        {
            var candidates = GetCandidates(resolver, gameType, type)
                .Where(c => c.IsProject ? useProject : useBase)
                .ToList();

            if (candidates.Count == 0)
                continue;

            var entries = LoadType(resolver, type, candidates, onDeserializeError, onUnreadableProjectFile);

            if (entries.Count > 0 || candidates.Any(c => File.Exists(c.Path)))
                store[type] = entries;
        }

        return store;
    }

    public static async Task<AliasStore> LoadAsync(LocalizedAssetResolver resolver, ProjectType gameType,
        bool useBase, bool useProject, Action<string, Exception>? onDeserializeError = null,
        Action<string>? onUnreadableProjectFile = null)
    {
        await Task.Yield();
        return Load(resolver, gameType, useBase, useProject, onDeserializeError, onUnreadableProjectFile);
    }

    /// <summary>Loads one alias type as an ID → Name map (used by the animation retarget source).</summary>
    public static Dictionary<string, string> LoadNames(LocalizedAssetResolver resolver, ProjectType gameType,
        ProjectAliasType type, bool useBase, bool useProject, Action<string, Exception>? onDeserializeError = null)
    {
        var result = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
        var candidates = GetCandidates(resolver, gameType, type)
            .Where(c => c.IsProject ? useProject : useBase)
            .ToList();

        foreach (var entry in LoadType(resolver, type, candidates, onDeserializeError, null))
        {
            if (!string.IsNullOrEmpty(entry.ID) && !string.IsNullOrEmpty(entry.Name))
                result[entry.ID] = entry.Name;
        }

        return result;
    }

    private static List<AliasEntry> LoadType(LocalizedAssetResolver resolver, ProjectAliasType type,
        List<LocalizedAssetCandidate> candidates, Action<string, Exception>? onDeserializeError,
        Action<string>? onUnreadableProjectFile)
    {
        var merged = new Dictionary<string, AliasEntry>(StringComparer.Ordinal);

        // Low priority first, so higher layers overwrite the same ID
        foreach (var candidate in LocalizedAssetResolver.MergeOrder(candidates))
        {
            if (!File.Exists(candidate.Path))
                continue;

            try
            {
                var text = File.ReadAllText(candidate.Path);

                // A file holding "null" deserializes to a null list rather than throwing
                var entries = JsonSerializer.Deserialize(text, ProjectJsonSerializerContext.Default.ListAliasEntry)
                    ?? new List<AliasEntry>();

                foreach (var entry in entries)
                {
                    if (entry == null)
                        continue;

                    merged[entry.ID ?? ""] = entry;
                }
            }
            catch (Exception e)
            {
                onDeserializeError?.Invoke(candidate.Path, e);

                // The next alias save would write the aliases that did load over this file, losing the user's
                // own: a copy is kept as .bak (or, if that fails, the file isn't saved over this session)
                if (candidate.IsProject)
                    onUnreadableProjectFile?.Invoke(candidate.Path);
            }
        }

        return merged.Values.OrderBy(e => e.ID).ToList();
    }

    /// <summary>Alias types whose candidate files exist, for diagnostics and tests.</summary>
    public static List<ProjectAliasType> ExistingTypes(LocalizedAssetResolver resolver, ProjectType gameType,
        bool useBase, bool useProject)
    {
        var result = new List<ProjectAliasType>();

        foreach (var type in Enum.GetValues<ProjectAliasType>())
        {
            if (GetCandidates(resolver, gameType, type)
                .Where(c => c.IsProject ? useProject : useBase)
                .Any(c => File.Exists(c.Path)))
                result.Add(type);
        }

        return result;
    }
}
