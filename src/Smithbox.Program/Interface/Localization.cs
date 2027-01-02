using Microsoft.Extensions.Logging;
using StudioCore.Application;
using StudioCore.Editors.MapEditor;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace StudioCore.Interface;

// Short name for readability in usage
public static class LOC
{
    private static LocalizationLanguages Languages = new();

    // Matches the English entry of Languages.json, for when that file can't be read
    private static readonly LocalizationLanguageEntry FallbackLanguage = new()
    {
        Key = "SYS_Language_English",
        Name = "English",
        Folder = "English",
        UICulture = "en"
    };

    private static Dictionary<string, string> Localization = new();
    private static Dictionary<string, string> FallbackLocalization = new();

    /// <summary>
    /// Folder name of the active language (Languages.json Folder, e.g. "Chinese"). Newly supported localized
    /// resources resolve their language folder from this.
    /// </summary>
    public static string CurrentLanguageFolder { get; private set; } = FallbackLanguage.Folder;

    public static void Setup()
    {
        var languageDir = Path.Combine(LocalizedAssets.BaseAssetsRoot, "Localization");
        var file = Path.Combine(languageDir, "Languages.json");

        if (!File.Exists(file))
        {
            Languages = new LocalizationLanguages();
        }
        else
        {
            try
            {
                var filestring = File.ReadAllText(file);
                Languages = JsonSerializer.Deserialize(filestring, LOCSerializerContext.Default.LocalizationLanguages);
            }
            catch (Exception)
            {
                //Smithbox.LogError(typeof(LOC), "Failed to load localization languages.", e);
            }
        }

        // A missing, unreadable or empty Languages.json must still leave English to fall back to
        Languages ??= new LocalizationLanguages();
        Languages.Languages ??= new();
        Languages.Languages.RemoveAll(e => e == null);

        if (!Languages.Languages.Any(e => e.Name == FallbackLanguage.Name))
        {
            Languages.Languages.Insert(0, FallbackLanguage);
        }

        if(!Startup.Current.SetProgramLanguage)
        {
            CultureInfo currentUICulture = CultureInfo.CurrentUICulture;

            // Match only the first two letters, as we don't care about the minor variants
            var userLanguage = Languages.Languages.FirstOrDefault(e => e.UICulture == currentUICulture.Parent.Name);
            if(userLanguage != null)
            {
                Startup.Current.Program_Language = userLanguage.Name;
            }

            Startup.Current.SetProgramLanguage = true;
        }

    }

    // We do it like this for ease of reading the json, then we place the key and text in a dictionary for speed
    public static void Load()
    {
        Localization.Clear();
        FallbackLocalization.Clear();

        // Selected Language
        var curLang = Languages.Languages.FirstOrDefault(e => e.Name == Startup.Current.Program_Language);

        if (curLang == null || string.IsNullOrEmpty(curLang.Folder))
        {
            // Default to English if the selected language is not found
            curLang = LanguageList.FirstOrDefault(e => e.Name == FallbackLanguage.Name && !string.IsNullOrEmpty(e.Folder))
                ?? FallbackLanguage;
            Startup.Current.Program_Language = curLang.Name;
        }

        CurrentLanguageFolder = string.IsNullOrEmpty(curLang.Folder) ? FallbackLanguage.Folder : curLang.Folder;

        var baseLocalizationDir = Path.Combine(LocalizedAssets.BaseAssetsRoot, "Localization");

        // Lowest layer: bundled English
        var fallbackLanguageDir = Path.Combine(baseLocalizationDir, FallbackLanguage.Folder);
        ReadEntries(fallbackLanguageDir, FallbackLocalization, overwrite: true);

        // The lookup table starts from English so Get never has to walk layers; keys missing from
        // the current language keep their English text. UI localization is base-pack only by design.
        foreach (var entry in FallbackLocalization)
            Localization[entry.Key] = entry.Value;

        if (!string.Equals(CurrentLanguageFolder, FallbackLanguage.Folder, StringComparison.OrdinalIgnoreCase))
            ReadEntries(Path.Combine(baseLocalizationDir, CurrentLanguageFolder), Localization, overwrite: true);
    }

    /// <summary>
    /// Adds the entries of every localization file in a language folder. A missing folder is skipped rather than
    /// created, as the install folder may not be writable. Entries within one folder keep the first value; when
    /// <paramref name="overwrite"/> is set the folder overrides what earlier layers already loaded.
    /// </summary>
    private static void ReadEntries(string languageDir, Dictionary<string, string> target, bool overwrite = false)
    {
        if (!Directory.Exists(languageDir))
            return;

        var layer = new Dictionary<string, string>();

        foreach (var file in Directory.EnumerateFiles(languageDir))
        {
            try
            {
                var filestring = File.ReadAllText(file);
                var locEntry = JsonSerializer.Deserialize(filestring, LOCSerializerContext.Default.LocalizationEntry);

                if (locEntry?.Entries == null)
                    continue;

                foreach (var entry in locEntry.Entries)
                {
                    if (entry?.Key == null)
                        continue;

                    layer.TryAdd(entry.Key, entry.Text);
                }
            }
            catch (Exception)
            {
                //Smithbox.LogError(typeof(LOC), "Failed to read localization file..", e);
            }
        }

        foreach (var entry in layer)
        {
            if (overwrite)
                target[entry.Key] = entry.Value;
            else
                target.TryAdd(entry.Key, entry.Value);
        }
    }

    /// <summary>
    /// Whether the key has a text in the current language or the English fallback. For keys built
    /// from data (e.g. text entry group slot meanings), where a missing key is expected and Get
    /// would log it as an error.
    /// </summary>
    public static bool Has(string locKey)
    {
        return Localization.ContainsKey(locKey) || FallbackLocalization.ContainsKey(locKey);
    }

    public static string Get(string locKey, params object[] parameters)
    {
        if (Startup.Current.Program_Language == "Test Language")
            return locKey;

        if (!Localization.TryGetValue(locKey, out var template))
        {
            // If non-English fails, try fallback English localization
            if (!FallbackLocalization.TryGetValue(locKey, out var fallbackTemplate))
            {
                #if DEBUG
                Smithbox.LogError<Smithbox>($"Missing Localization: {locKey}");
                #endif
                return locKey;
            }
            else
            {
                return parameters.Length == 0
                    ? fallbackTemplate
                    : string.Format(fallbackTemplate, parameters);
            }
        }
        else
        {
            return parameters.Length == 0
                ? template
                : string.Format(template, parameters);
        }
    }

    public static LocalizationLanguageEntry CurrentLanguage() => Languages.Languages.FirstOrDefault(e => e.Name == Startup.Current.Program_Language);

    public static List<LocalizationLanguageEntry> LanguageList => Languages.Languages;
}

#region JSON
[JsonSourceGenerationOptions(
    WriteIndented = true,
    GenerationMode = JsonSourceGenerationMode.Metadata,
    IncludeFields = true)]

[JsonSerializable(typeof(LocalizationLanguages))]
[JsonSerializable(typeof(LocalizationLanguageEntry))]

[JsonSerializable(typeof(LocalizationEntry))]

internal partial class LOCSerializerContext : JsonSerializerContext
{
}

public class LocalizationLanguages
{
    public List<LocalizationLanguageEntry> Languages { get; set; } = new();
}

public class LocalizationLanguageEntry
{
    public string Key { get; set; }
    public string Name { get; set; }
    public string Folder { get; set; }
    public string UICulture { get; set; }
}

public class LocalizationEntry
{
    public List<LocalizationTextEntry> Entries { get; set; }
}
public class LocalizationTextEntry
{
    public string Key { get; set; }
    public string Text { get; set; }
}

#endregion

