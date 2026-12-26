using Microsoft.Extensions.Logging;
using StudioCore.Application;
using StudioCore.Utilities;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace StudioCore.Editors.TextEditor;

public static class TextUtils
{
    public static string GetPrimaryLanguage()
    {
        var curProject = Smithbox.Orchestrator.SelectedProject;

        switch(curProject.Descriptor.ProjectType)
        {
            case ProjectType.DES:  return CFG.Current.TextEditor.TextEditor_Primary_Language_DES;
            case ProjectType.DS1:  return CFG.Current.TextEditor.TextEditor_Primary_Language_DS1;
            case ProjectType.DS1R: return CFG.Current.TextEditor.TextEditor_Primary_Language_DS1R;
            case ProjectType.DS2:  return CFG.Current.TextEditor.TextEditor_Primary_Language_DS2;
            case ProjectType.DS2S: return CFG.Current.TextEditor.TextEditor_Primary_Language_DS2S;
            case ProjectType.BB:   return CFG.Current.TextEditor.TextEditor_Primary_Language_BB;
            case ProjectType.DS3:  return CFG.Current.TextEditor.TextEditor_Primary_Language_DS3;
            case ProjectType.SDT:  return CFG.Current.TextEditor.TextEditor_Primary_Language_SDT;
            case ProjectType.ER:   return CFG.Current.TextEditor.TextEditor_Primary_Language_ER;
            case ProjectType.AC6:  return CFG.Current.TextEditor.TextEditor_Primary_Language_AC6;
            case ProjectType.NR:   return CFG.Current.TextEditor.TextEditor_Primary_Language_NR;
            case ProjectType.DB_NT: return CFG.Current.TextEditor.TextEditor_Primary_Language_DB_NT;
            case ProjectType.DB: return CFG.Current.TextEditor.TextEditor_Primary_Language_DB;
        }

        return "English";
    }

    public static LanguageDescriptor GetPrimaryLanguageDescriptor()
    {
        var curProject = Smithbox.Orchestrator.SelectedProject;

        if (curProject.Handler.TextData != null)
        {
            var primaryLang = curProject.Handler.TextData.FmgDescriptors.Languages.FirstOrDefault(e => e.Language == GetPrimaryLanguage());

            return primaryLang;
        }

        return null;
    }

    public static LanguageDescriptor GetContainerLanguageDescriptor(string path)
    {
        var curProject = Smithbox.Orchestrator.SelectedProject;

        if (curProject.Handler.TextData != null)
        {
            var containerLang = curProject.Handler.TextData.FmgDescriptors.Languages.FirstOrDefault(e => path.Contains(e.Abbreviation));

            return containerLang;
        }

        return null;
    }
    public static FmgContainerDescriptor GetContainerDescriptor(FileDictionaryEntry entry)
    {
        var curProject = Smithbox.Orchestrator.SelectedProject;

        if (curProject.Handler.TextData != null)
        {
            var desc = curProject.Handler.TextData.FmgDescriptors.Containers.FirstOrDefault(e => e.SimpleName == entry.Filename);

            return desc;
        }

        return null;
    }


    public static void ValidateLanguage()
    {
        var curProject = Smithbox.Orchestrator.SelectedProject;

        // Validate that the current CFG language exists, other reset to English
        if (curProject.Handler.TextData != null)
        {
            var languages = curProject.Handler.TextData.FmgDescriptors.Languages;

            switch (curProject.Descriptor.ProjectType)
            {
                case ProjectType.DES:
                    if (languages.Any(e => e.Language != CFG.Current.TextEditor.TextEditor_Primary_Language_DES))
                    {
                        CFG.Current.TextEditor.TextEditor_Primary_Language_DES = "English";
                    }
                    break;
                case ProjectType.DS1:
                    if (languages.Any(e => e.Language != CFG.Current.TextEditor.TextEditor_Primary_Language_DS1))
                    {
                        CFG.Current.TextEditor.TextEditor_Primary_Language_DS1 = "English";
                    }
                    break;
                case ProjectType.DS1R:
                    if (languages.Any(e => e.Language != CFG.Current.TextEditor.TextEditor_Primary_Language_DS1R))
                    {
                        CFG.Current.TextEditor.TextEditor_Primary_Language_DS1R = "English";
                    }
                    break;
                case ProjectType.DS2:
                    if (languages.Any(e => e.Language != CFG.Current.TextEditor.TextEditor_Primary_Language_DS2))
                    {
                        CFG.Current.TextEditor.TextEditor_Primary_Language_DS2 = "English";
                    }
                    break;
                case ProjectType.DS2S:
                    if (languages.Any(e => e.Language != CFG.Current.TextEditor.TextEditor_Primary_Language_DS2S))
                    {
                        CFG.Current.TextEditor.TextEditor_Primary_Language_DS2S = "English";
                    }
                    break;
                case ProjectType.DS3:
                    if (languages.Any(e => e.Language != CFG.Current.TextEditor.TextEditor_Primary_Language_DS3))
                    {
                        CFG.Current.TextEditor.TextEditor_Primary_Language_DS3 = "English";
                    }
                    break;
                case ProjectType.BB:
                    if (languages.Any(e => e.Language != CFG.Current.TextEditor.TextEditor_Primary_Language_BB))
                    {
                        CFG.Current.TextEditor.TextEditor_Primary_Language_BB = "English";
                    }
                    break;
                case ProjectType.SDT:
                    if (languages.Any(e => e.Language != CFG.Current.TextEditor.TextEditor_Primary_Language_SDT))
                    {
                        CFG.Current.TextEditor.TextEditor_Primary_Language_SDT = "English";
                    }
                    break;
                case ProjectType.ER:
                    if (languages.Any(e => e.Language != CFG.Current.TextEditor.TextEditor_Primary_Language_ER))
                    {
                        CFG.Current.TextEditor.TextEditor_Primary_Language_ER = "English";
                    }
                    break;
                case ProjectType.AC6:
                    if (languages.Any(e => e.Language != CFG.Current.TextEditor.TextEditor_Primary_Language_AC6))
                    {
                        CFG.Current.TextEditor.TextEditor_Primary_Language_AC6 = "English";
                    }
                    break;
                case ProjectType.NR:
                    if (languages.Any(e => e.Language != CFG.Current.TextEditor.TextEditor_Primary_Language_NR))
                    {
                        CFG.Current.TextEditor.TextEditor_Primary_Language_NR = "English";
                    }
                    break;
                case ProjectType.DB_NT:
                    if (languages.Any(e => e.Language != CFG.Current.TextEditor.TextEditor_Primary_Language_DB_NT))
                    {
                        CFG.Current.TextEditor.TextEditor_Primary_Language_DB_NT = "English";
                    }
                    break;
                case ProjectType.DB:
                    if (languages.Any(e => e.Language != CFG.Current.TextEditor.TextEditor_Primary_Language_DB))
                    {
                        CFG.Current.TextEditor.TextEditor_Primary_Language_DB = "English";
                    }
                    break;
            }

        }
    }



    // TODO: remove the defunct stuff below once FMG descriptor change is done

    /// <summary>
    /// Whether the current project supports the passed category
    /// </summary>
    public static bool IsSupportedLanguage(ProjectEntry project, TextContainerCategory category)
    {
        switch (project.Descriptor.ProjectType)
        {
            case ProjectType.DES:
                return CategoryGroupings.DES_Languages.Contains(category);
            case ProjectType.DS1:
                return CategoryGroupings.DS1_Languages.Contains(category);
            case ProjectType.DS1R:
                return CategoryGroupings.DS1R_Languages.Contains(category);
            case ProjectType.DS2:
            case ProjectType.DS2S:
                return CategoryGroupings.DS2_Languages.Contains(category);
            case ProjectType.BB:
                return CategoryGroupings.BB_Languages.Contains(category);
            case ProjectType.DS3:
                return CategoryGroupings.DS3_Languages.Contains(category);
            case ProjectType.SDT:
                return CategoryGroupings.SDT_Languages.Contains(category);
            case ProjectType.ER:
                return CategoryGroupings.ER_Languages.Contains(category);
            case ProjectType.NR:
                return CategoryGroupings.NR_Languages.Contains(category);
            case ProjectType.AC6:
                return CategoryGroupings.AC6_Languages.Contains(category);
            case ProjectType.DB_NT:
                return CategoryGroupings.DB_NT_Languages.Contains(category);
            case ProjectType.DB:
                return CategoryGroupings.DB_Languages.Contains(category);
            default: break;
        }

        return false;
    }

    public static List<TextContainerCategory> GetSupportedLanguages(ProjectEntry project)
    {
        switch (project.Descriptor.ProjectType)
        {
            case ProjectType.DES:
                return CategoryGroupings.DES_Languages;
            case ProjectType.DS1:
                return CategoryGroupings.DS1_Languages;
            case ProjectType.DS1R:
                return CategoryGroupings.DS1R_Languages;
            case ProjectType.DS2:
            case ProjectType.DS2S:
                return CategoryGroupings.DS2_Languages;
            case ProjectType.BB:
                return CategoryGroupings.BB_Languages;
            case ProjectType.DS3:
                return CategoryGroupings.DS3_Languages;
            case ProjectType.SDT:
                return CategoryGroupings.SDT_Languages;
            case ProjectType.ER:
                return CategoryGroupings.ER_Languages;
            case ProjectType.NR:
                return CategoryGroupings.NR_Languages;
            case ProjectType.AC6:
                return CategoryGroupings.AC6_Languages;
            case ProjectType.DB_NT:
                return CategoryGroupings.DB_NT_Languages;
            case ProjectType.DB:
                return CategoryGroupings.DB_Languages;
            default: break;
        }

        return new List<TextContainerCategory>();
    }

    /// <summary>
    /// Get the display name for a FMG based on the BND ID
    /// </summary>
    public static string GetFmgDisplayName(ProjectEntry project, TextContainerWrapper info, int id, string fmgName)
    {
        if (project.Profile.Ds2Layout)
            return FmgIdTables.FindLooseFmgName(info, fmgName).DisplayName;

        return LookUpFmgName(project, info, id, fmgName, "Unknown", "TEXT_Util_Log_Missing_Enum_DisplayName",
            e => e.GetDisplayName());
    }

    /// <summary>
    /// Get the internal name for a FMG based on the BND ID
    /// </summary>
    public static string GetFmgInternalName(ProjectEntry project, TextContainerWrapper info, int id, string fmgName)
    {
        // DS2's FMGs have no BND IDs: they are named by their file
        if (project.Profile.Ds2Layout)
            return fmgName;

        // The sample FMGs (DES) have never had internal names
        return LookUpFmgName(project, info, id, fmgName, "", "TEXT_Util_Log_Missing_Enum_InternalName",
            e => e.ToString(), withSample: false);
    }

    /// <summary>
    /// Get the grouping string for a FMG based on the BND ID
    /// </summary>
    public static string GetFmgGrouping(ProjectEntry project, TextContainerWrapper info, int id, string fmgName)
    {
        if (project.Profile.Ds2Layout)
            return FmgIdTables.FindLooseFmgName(info, fmgName).Grouping;

        return LookUpFmgName(project, info, id, fmgName, "Unknown", "TEXT_Util_Log_Missing_Enum_FmgGrouping",
            e => e.GetShortName());
    }

    /// <summary>
    /// Get the DLC grouping string for a FMG based on the BND ID
    /// </summary>
    public static string GetFmgDlcGrouping(ProjectEntry project, TextContainerWrapper info, int id, string fmgName)
    {
        // DS2 has no DLC versions of its FMGs
        if (project.Profile.Ds2Layout)
            return "";

        return LookUpFmgName(project, info, id, fmgName, "Unknown", "TEXT_Util_Log_Missing_Enum_DlcGrouping",
            e => e.GetDescription(), dlcLog: true);
    }

    /// <summary>
    /// Reads a name for a FMG from the enum the game names its container's FMGs with (<see cref="FmgIdTables"/>)
    /// </summary>
    /// <param name="unknown">What is returned when the game has no table for the container, or the ID isn't in it</param>
    /// <param name="missingKey">The message logged when the ID isn't in the table</param>
    /// <param name="read">Reads the name from the ID's enum member</param>
    /// <param name="dlcLog">A missing ID is logged as information with the enum and ID only, as the DLC grouping
    /// always was, instead of as an error with where it was found</param>
    /// <param name="withSample">Whether the sample containers' table is used</param>
    private static string LookUpFmgName(ProjectEntry project, TextContainerWrapper info, int id, string fmgName,
        string unknown, string missingKey, Func<Enum, string> read, bool dlcLog = false, bool withSample = true)
    {
        if (!FmgIdTables.TryFind(project.Descriptor.ProjectType, info, out var kind, out var enumType, out var logName))
            return unknown;

        if (!withSample && kind is FmgContainerKind.Sample)
            return unknown;

        if (Enum.IsDefined(enumType, id))
            return read((Enum)Enum.ToObject(enumType, id));

        if (dlcLog)
        {
            Smithbox.Log(typeof(TextUtils), LOC.Get(missingKey, enumType.Name, id));
        }
        else
        {
            Smithbox.LogError(typeof(TextUtils),
                LOC.Get(missingKey, logName, id, kind.ToString(), enumType.Name, fmgName, info.FileEntry.Path));
        }

        return unknown;
    }

    /// <summary>
    /// Returns true if there are any FMG entries for the target group string
    /// </summary>
    public static bool HasGroupEntries(ProjectEntry project, TextContainerWrapper info, string target)
    {
        foreach (var fmgInfo in info.FmgWrappers)
        {
            var id = fmgInfo.ID;
            var fmgName = fmgInfo.Name;
            var displayGroup = TextUtils.GetFmgGrouping(project, info, id, fmgName);

            if (displayGroup == target)
            {
                return true;
            }
        }

        return false;
    }

    /// Returns true if there are any DLC FMG entries for the target DLC string
    /// </summary>
    public static bool HasDLCEntries(ProjectEntry project, TextContainerWrapper info, string target)
    {
        foreach (var fmgInfo in info.FmgWrappers)
        {
            var id = fmgInfo.ID;
            var fmgName = fmgInfo.Name;
            var dlcGroup = TextUtils.GetFmgDlcGrouping(project, info, id, fmgName);

            if (dlcGroup == target)
            {
                return true;
            }
        }

        return false;
    }

    /// <summary>
    /// The FMGs to display for Simple View
    /// </summary>
    public static bool IsSimpleFmg(string displayGroup)
    {
        if (displayGroup == "Common" ||
            displayGroup == "Title" ||
            displayGroup == "Menu" ||
            displayGroup == "Unknown")
        {
            return true;
        }

        return false;
    }

    /// <summary>
    /// Check if FMG container is an item FMG container
    /// </summary>
    public static bool IsItemContainer(TextContainerWrapper info)
    {
        if (info.FileEntry.Path.Contains("item"))
        {
            return true;
        }

        return false;
    }

    /// <summary>
    /// Check if FMG container is an menu FMG container
    /// </summary>
    public static bool IsMenuContainer(TextContainerWrapper info)
    {
        if (info.FileEntry.Path.Contains("menu"))
        {
            return true;
        }

        return false;
    }

    /// <summary>
    /// Check if FMG container is an menu FMG container
    /// </summary>
    public static bool IsSampleContainer(TextContainerWrapper info)
    {
        if (info.FileEntry.Path.Contains("sample"))
        {
            return true;
        }

        return false;
    }

    /// <summary>
    /// Check if FMG container is an ngword FMG container
    /// </summary>
    public static bool IsNgWordContainer(TextContainerWrapper info)
    {
        if (info.FileEntry.Path.Contains("ngword"))
        {
            return true;
        }

        return false;
    }

    /// <summary>
    /// BB onwards: check if FMG container is a sellregion 
    /// </summary>
    public static bool IsSellRegionContainer(TextContainerWrapper info)
    {
        if (info.FileEntry.Path.Contains("sellregion"))
        {
            return true;
        }

        return false;
    }

    /// <summary>
    /// DS2 only: check if FMG is part of the bloodmes folder
    /// </summary>
    public static bool IsBloodMessageFolderFmg(TextContainerWrapper info)
    {
        // Second part is so we ignore the bloodmessage fmgs
        if (info.FileEntry.Path.Contains("bloodmes") && !info.FileEntry.Path.Contains("bloodmessage"))
        {
            return true;
        }

        return false;
    }

    /// <summary>
    /// DS2 only: check if FMG is part of the talk folder
    /// </summary>
    public static bool IsTalkFolderFmg(TextContainerWrapper info)
    {
        if (info.FileEntry.Path.Contains("talk"))
        {
            return true;
        }

        return false;
    }

    /// <summary>
    /// Determine the container category based on the container filepath.
    /// Used to determine the 'language' grouping each container belongs to.
    /// </summary>
    public static TextContainerCategory GetLanguageCategory(ProjectEntry project, string path)
    {
        var group = TextContainerCategory.None;

        // Normalize the directory separators for folder checking
        path = path.Replace('\\', '/').Replace(Path.DirectorySeparatorChar, '/').Replace(Path.AltDirectorySeparatorChar, '/');

        // Get a lowercase version for easier checking in some games
        string pathLower = path.ToLowerInvariant();

        // Special-case: DES the msg folder has Japanese, so default to Japanese.
        if(project.Descriptor.ProjectType is ProjectType.DES)
        {
            group = TextContainerCategory.Japanese;
        }

        // Common
        if (path.Contains("common"))
        {
            group = TextContainerCategory.Common;
        }

        // English (US)
        if (path.Contains("ENGLISH") ||
            path.Contains("english") ||
            path.Contains("engus") ||
            pathLower.Contains("lang/en") ||
            pathLower.Contains("lang/us"))
        {
            group = TextContainerCategory.English;
        }

        // English (UK)
        if (path.Contains("enggb") ||
            pathLower.Contains("lang/uk"))
        {
            group = TextContainerCategory.EnglishUK;
        }

        // French
        if (path.Contains("FRENCH") ||
            path.Contains("french") ||
            path.Contains("frafr") ||
            pathLower.Contains("lang/fr"))
        {
            group = TextContainerCategory.French;
        }

        // French (Canadian)
        if (path.Contains("fraus"))
        {
            group = TextContainerCategory.FrenchCanadian;
        }

        // German
        if (path.Contains("GERMAN") ||
            path.Contains("germany") ||
            path.Contains("deude") ||
            pathLower.Contains("lang/ge"))
        {
            group = TextContainerCategory.German;
        }

        // Italian
        if (path.Contains("ITALIAN") ||
            path.Contains("italian") ||
            path.Contains("itait") ||
            pathLower.Contains("lang/it"))
        {
            group = TextContainerCategory.Italian;
        }

        // Japanese
        if (path.Contains("JAPANESE") ||
            path.Contains("japanese") ||
            path.Contains("jpnjp") ||
            pathLower.Contains("lang/jp"))
        {
            group = TextContainerCategory.Japanese;
        }

        // Korean
        if (path.Contains("KOREAN") ||
            path.Contains("korean") ||
            path.Contains("korkr") ||
            pathLower.Contains("lang/kr"))
        {
            group = TextContainerCategory.Korean;
        }

        // Polish
        if (path.Contains("POLISH") ||
            path.Contains("polish") ||
            path.Contains("polpl"))
        {
            group = TextContainerCategory.Polish;
        }

        // Russian
        if (path.Contains("RUSSIAN") ||
            path.Contains("russian") ||
            path.Contains("rusru"))
        {
            group = TextContainerCategory.Russian;
        }

        // Spanish
        if (path.Contains("SPANISH") ||
            path.Contains("spanish") ||
            path.Contains("spaes") ||
            pathLower.Contains("lang/es") ||
            pathLower.Contains("lang/sp"))
        {
            group = TextContainerCategory.Spanish;
        }

        // Spanish (Neutral)
        if (path.Contains("neutralspanish"))
        {
            group = TextContainerCategory.SpanishNeutral;
        }

        // Spanish (Latin)
        if (path.Contains("NSPANISH") ||
            path.Contains("spaar"))
        {
            group = TextContainerCategory.SpanishLatin;
        }

        // Traditional Chinese
        if (path.Contains("TCHINESE") ||
            path.Contains("chinese") ||
            path.Contains("zhotw") ||
            pathLower.Contains("lang/cn"))
        {
            group = TextContainerCategory.TraditionalChinese;
        }

        // Simplified Chinese
        if (path.Contains("SCHINESE") || 
            path.Contains("zhocn"))
        {
            group = TextContainerCategory.SimplifiedChinese;
        }

        // Danish
        if (path.Contains("dandk"))
        {
            group = TextContainerCategory.Danish;
        }

        // Finnish
        if (path.Contains("finfi"))
        {
            group = TextContainerCategory.Finnish;
        }

        // Dutch
        if (path.Contains("nldnl"))
        {
            group = TextContainerCategory.Dutch;
        }

        // Norwegian
        if (path.Contains("norno"))
        {
            group = TextContainerCategory.Norwegian;
        }

        // Swedish
        if (path.Contains("swese"))
        {
            group = TextContainerCategory.Swedish;
        }

        // Turkish
        if (path.Contains("turtr"))
        {
            group = TextContainerCategory.Turkish;
        }

        // Portuguese (Latin)
        if (path.Contains("PORTUGUESE") || 
            path.Contains("portuguese") ||
            path.Contains("porbr"))
        {
            group = TextContainerCategory.PortugueseLatin;
        }

        // Portuguese 
        if (path.Contains("porpt"))
        {
            group = TextContainerCategory.Portuguese;
        }

        // Arabic 
        if (path.Contains("araae"))
        {
            group = TextContainerCategory.Arabic;
        }

        // Thai 
        if (path.Contains("thath"))
        {
            group = TextContainerCategory.Thai;
        }

        // Sell Region
        if (path.Contains("sellregion"))
        {
            group = TextContainerCategory.SellRegion;
        }

        return group;
    }

    /// <summary>
    /// Get the sub category for DS2 fgms
    /// </summary>
    public static ContainerSubCategory GetSubCategory(string path)
    {
        if(path.Contains("bloodmes"))
        {
            return ContainerSubCategory.bloodmes;
        }

        if (path.Contains("talk"))
        {
            return ContainerSubCategory.talk;
        }

        return ContainerSubCategory.common;
    }

    public static bool IsObsoleteContainer(ProjectEntry project, FileDictionaryEntry entry)
    {
        if (!CFG.Current.TextEditor.TextEditor_Container_List_Display_Obsolete_Containers)
        {
            switch (project.Descriptor.ProjectType)
            {
                // NR DLC update means these containers are no longer present
                case ProjectType.NR:
                    if (entry.Filename == "item" || entry.Filename == "menu")
                        return true;
                break;
            }
        }

        return false;
    }

    public static string GetStoredTextDirectory(ProjectEntry project)
    {
        return Path.Join(project.Descriptor.ProjectPath, ".smithbox", "Workflow", "Exported Text");
    }

    /// <summary>
    /// Make a name usable as an export filename: characters Windows refuses become '_', trailing dots and
    /// spaces go (Windows drops them), and a typed ".json" goes (it is added on write). "" if nothing is left.
    /// </summary>
    public static string SanitizeFileName(string name)
    {
        if (string.IsNullOrWhiteSpace(name))
            return "";

        var invalid = Path.GetInvalidFileNameChars();
        var result = new string(name.Trim().Select(c => invalid.Contains(c) ? '_' : c).ToArray());

        if (result.EndsWith(".json", StringComparison.OrdinalIgnoreCase))
            result = result[..^".json".Length];

        return result.TrimEnd('.', ' ');
    }

    /// <summary>The Data Transfer export folder set in the panel, or "" when none is set.</summary>
    public static string GetCustomExportDirectory()
    {
        return CFG.Current.TextEditor.TextEditor_DataTransfer_Export_Directory?.Trim() ?? "";
    }

    /// <summary>
    /// Where text exports are written: the custom export folder when one is set,
    /// otherwise the project's Exported Text folder. Every export path goes through this.
    /// </summary>
    public static string GetExportDirectory(ProjectEntry project)
    {
        var custom = GetCustomExportDirectory();
        return custom != "" ? custom : GetStoredTextDirectory(project);
    }

    /// <summary>
    /// The JSON files listed for import: the project's Exported Text folder, plus the custom
    /// export folder when one is set, so exports written there can be imported from the lists too.
    /// </summary>
    public static List<string> GetStoredContainerWrappers(ProjectEntry project)
    {
        List<string> results = new();

        var dirs = new List<string> { GetStoredTextDirectory(project) };

        var custom = GetCustomExportDirectory();
        if (custom != "")
            dirs.Add(custom);

        var seenDirs = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

        foreach (var dir in dirs)
        {
            string fullDir;
            try
            {
                fullDir = Path.GetFullPath(dir);
            }
            catch (Exception)
            {
                continue; // Not a valid path (e.g. a half-typed folder)
            }

            // The custom folder may be the Exported Text folder itself
            if (!seenDirs.Add(fullDir) || !Directory.Exists(fullDir))
                continue;

            // Only JSON: a custom folder can hold anything
            results.AddRange(Directory.GetFiles(fullDir, "*.json"));
        }

        return results;
    }
}
