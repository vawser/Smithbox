#nullable enable
using StudioCore.Editors.MapEditor;
using StudioCore.Interface;
using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;
using System.Threading.Tasks;

namespace StudioCore.Editors.Common;

/// <summary>
/// Loads MSB Map Object Names across the localization layers, per map file/entry:
/// <list type="number">
/// <item><c>.smithbox/Project/Map Object Names/&lt;Lang&gt;/&lt;map&gt;.json</c></item>
/// <item><c>Assets/MSB/&lt;Game&gt;/Map Object Names/&lt;Lang&gt;/&lt;map&gt;.json</c></item>
/// <item><c>.smithbox/Project/Map Object Names/&lt;map&gt;.json</c> (legacy flat project file)</item>
/// <item><c>Assets/MSB/&lt;Game&gt;/Map Object Names/&lt;map&gt;.json</c> (bundled English)</item>
/// </list>
/// Maps and entries missing from a higher layer keep falling back to the next layer.
/// </summary>
public static class LocalizedMapObjectNames
{
    public static async Task<Dictionary<string, MapObjectNameMapEntry>> LoadAsync(LocalizedAssetResolver resolver,
        string game, Action<string, Exception>? onError = null)
    {
        await Task.Yield();

        var layers = new List<LocalizedAssetCandidate>();

        var projectCurrent = resolver.ResolveProjectRootPath($".smithbox/Project/Map Object Names/{resolver.LanguageFolder}");
        if (projectCurrent != null)
            layers.Add(new LocalizedAssetCandidate(projectCurrent, LocalizedAssetLayer.ProjectCurrentLanguage));

        layers.Add(new LocalizedAssetCandidate(
            resolver.ResolveBasePath($"MSB/{game}/Map Object Names/{resolver.LanguageFolder}"),
            LocalizedAssetLayer.BaseCurrentLanguage));

        var projectDefault = resolver.ResolveProjectRootPath(".smithbox/Project/Map Object Names");
        if (projectDefault != null)
            layers.Add(new LocalizedAssetCandidate(projectDefault, LocalizedAssetLayer.ProjectDefault));

        layers.Add(new LocalizedAssetCandidate(
            resolver.ResolveBasePath($"MSB/{game}/Map Object Names"),
            LocalizedAssetLayer.BaseDefault));

        var merged = new Dictionary<string, MapObjectNameMapEntry>();

        // Low priority first, so a project file only overrides the maps/entries it defines
        foreach (var layer in LocalizedAssetResolver.MergeOrder(LocalizedAssetResolver.NormalizeCandidates(layers)))
        {
            if (!Directory.Exists(layer.Path))
                continue;

            foreach (var file in Directory.EnumerateFiles(layer.Path, "*.json"))
            {
                try
                {
                    var filestring = await File.ReadAllTextAsync(file);
                    var item = JsonSerializer.Deserialize(filestring,
                        MapEditorJsonSerializerContext.Default.MapObjectNameMapEntry);

                    LocalizedDataMerge.MergeMapObjectNames(merged, item);
                }
                catch (Exception e)
                {
                    onError?.Invoke(file, e);
                }
            }
        }

        return merged;
    }
}
