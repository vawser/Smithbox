#nullable enable
using StudioCore.Application;
using StudioCore.Editors.Common;
using StudioCore.Editors.GparamEditor;
using StudioCore.Editors.MapEditor;
using StudioCore.Editors.ParamEditor;
using StudioCore.Utilities;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;

namespace StudioCore.Interface;

/// <summary>
/// Where a localized asset came from. Ordered by priority: lower enum value wins.
/// </summary>
public enum LocalizedAssetLayer
{
    /// <summary>&lt;project&gt;/.smithbox/Assets/.../&lt;Lang&gt;/... (project-level localization)</summary>
    ProjectCurrentLanguage = 0,

    /// <summary>&lt;install&gt;/Assets/.../&lt;Lang&gt;/... (base language pack)</summary>
    BaseCurrentLanguage = 1,

    /// <summary>&lt;project&gt;/.smithbox/Assets/... (project's own default/legacy files)</summary>
    ProjectDefault = 2,

    /// <summary>&lt;install&gt;/Assets/... (bundled English/default files)</summary>
    BaseDefault = 3,
}

/// <summary>
/// One candidate path for a localized asset, with the layer it belongs to.
/// </summary>
public sealed record LocalizedAssetCandidate(string Path, LocalizedAssetLayer Layer)
{
    public bool IsProject =>
        Layer is LocalizedAssetLayer.ProjectCurrentLanguage or LocalizedAssetLayer.ProjectDefault;

    public bool IsCurrentLanguage =>
        Layer is LocalizedAssetLayer.ProjectCurrentLanguage or LocalizedAssetLayer.BaseCurrentLanguage;
}

/// <summary>
/// Resolves the paths of a localized asset across the four layers, in priority order:
/// <list type="number">
/// <item>Project current language: <c>&lt;project&gt;/.smithbox/Assets/...</c> with the current language folder</item>
/// <item>Base current language: <c>&lt;install&gt;/Assets/...</c> with the current language folder</item>
/// <item>Project default/legacy: <c>&lt;project&gt;/.smithbox/Assets/...</c> without a language folder</item>
/// <item>Base default: <c>&lt;install&gt;/Assets/...</c> without a language folder (the bundled English file)</item>
/// </list>
/// Paths are pure filesystem math (no cache, no app state) so they can be unit tested against temporary folders.
/// </summary>
public sealed class LocalizedAssetResolver
{
    public const string EnglishFolder = "English";
    public const string ProjectFolderName = ".smithbox";
    public const string ProjectAssetsRelative = ".smithbox/Assets";

    /// <summary>Root that holds the bundled Assets (usually AppContext.BaseDirectory/Assets).</summary>
    public string BaseAssetsRoot { get; }

    /// <summary>Project root (the folder with project.json), or null when no project is open.</summary>
    public string? ProjectPath { get; }

    /// <summary>Language folder to resolve, such as "Chinese" or "English".</summary>
    public string LanguageFolder { get; }

    /// <summary>Folder of the default language (always "English" in Smithbox).</summary>
    public string DefaultLanguageFolder { get; }

    /// <summary>&lt;project&gt;/.smithbox/Assets, or null without a project.</summary>
    public string? ProjectAssetsRoot { get; }

    public LocalizedAssetResolver(string baseAssetsRoot, string? projectPath,
        string? languageFolder = null, string defaultLanguageFolder = EnglishFolder)
    {
        BaseAssetsRoot = Path.GetFullPath(baseAssetsRoot);
        ProjectPath = string.IsNullOrWhiteSpace(projectPath) ? null : Path.GetFullPath(projectPath);
        ProjectAssetsRoot = ProjectPath == null
            ? null
            : Path.Combine(ProjectPath, ProjectFolderName, "Assets");
        DefaultLanguageFolder = string.IsNullOrWhiteSpace(defaultLanguageFolder) ? EnglishFolder : defaultLanguageFolder;
        LanguageFolder = string.IsNullOrWhiteSpace(languageFolder) ? DefaultLanguageFolder : languageFolder;
    }

    public LocalizedAssetResolver WithLanguage(string? languageFolder)
        => new(BaseAssetsRoot, ProjectPath, languageFolder, DefaultLanguageFolder);

    public LocalizedAssetResolver WithProject(string? projectPath)
        => new(BaseAssetsRoot, projectPath, LanguageFolder, DefaultLanguageFolder);

    /// <summary>
    /// Inserts the language folder before the file name: <c>PARAM/ER/Param Annotations/X.json</c> with "Chinese"
    /// becomes <c>PARAM/ER/Param Annotations/Chinese/X.json</c>.
    /// </summary>
    public static string InsertLanguageFolder(string relativePath, string languageFolder)
    {
        var normalized = relativePath.Replace('\\', '/').TrimStart('/');
        var dir = Path.GetDirectoryName(normalized)?.Replace('\\', '/') ?? "";
        var file = Path.GetFileName(normalized);
        return string.IsNullOrEmpty(dir)
            ? Path.Combine(languageFolder, file)
            : Path.Combine(dir, languageFolder, file);
    }

    /// <summary>Full path of a file relative to the bundled Assets root.</summary>
    public string ResolveBasePath(string relativeToAssetsRoot)
        => Path.GetFullPath(Path.Combine(BaseAssetsRoot, relativeToAssetsRoot.Replace('/', Path.DirectorySeparatorChar)));

    /// <summary>Full path of a file relative to the project root, or null without a project.</summary>
    public string? ResolveProjectRootPath(string relativeToProjectRoot)
        => ProjectPath == null
            ? null
            : Path.GetFullPath(Path.Combine(ProjectPath, relativeToProjectRoot.Replace('/', Path.DirectorySeparatorChar)));

    /// <summary>
    /// Builds the prioritized candidate list from explicit relative paths. Project paths are relative to
    /// <c>&lt;project&gt;/.smithbox/Assets</c>, base paths relative to <c>Assets</c>.
    /// </summary>
    public List<LocalizedAssetCandidate> GetCandidates(string projectCurrentRelative, string baseCurrentRelative,
        string projectDefaultRelative, string baseDefaultRelative)
    {
        var result = new List<LocalizedAssetCandidate>(4);
        AddCandidate(result, ProjectAssetsRoot, projectCurrentRelative, LocalizedAssetLayer.ProjectCurrentLanguage);
        AddCandidate(result, BaseAssetsRoot, baseCurrentRelative, LocalizedAssetLayer.BaseCurrentLanguage);
        AddCandidate(result, ProjectAssetsRoot, projectDefaultRelative, LocalizedAssetLayer.ProjectDefault);
        AddCandidate(result, BaseAssetsRoot, baseDefaultRelative, LocalizedAssetLayer.BaseDefault);
        return result;
    }

    /// <summary>
    /// Layout where the bundled default is a flat file and localized copies live in a language subfolder:
    /// <c>ESD/Docs/ER.json</c> → <c>ESD/Docs/&lt;Lang&gt;/ER.json</c>. Also used for directories (and Map Object Names).
    /// </summary>
    public List<LocalizedAssetCandidate> GetSubfolderLanguageCandidates(string relativePath, string? projectRelativePath = null)
    {
        var projectRel = projectRelativePath ?? relativePath;
        return GetCandidates(
            InsertLanguageFolder(projectRel, LanguageFolder),
            InsertLanguageFolder(relativePath, LanguageFolder),
            projectRel,
            relativePath);
    }

    /// <summary>
    /// Layout where every language (English included) lives in a language subfolder:
    /// <c>PARAM/ER/Param Annotations/X.json</c> → <c>PARAM/ER/Param Annotations/&lt;Lang&gt;/X.json</c>.
    /// </summary>
    public List<LocalizedAssetCandidate> GetLanguageFolderCandidates(string relativePath, string? projectRelativePath = null)
    {
        var projectRel = projectRelativePath ?? relativePath;
        return GetCandidates(
            InsertLanguageFolder(projectRel, LanguageFolder),
            InsertLanguageFolder(relativePath, LanguageFolder),
            InsertLanguageFolder(projectRel, DefaultLanguageFolder),
            InsertLanguageFolder(relativePath, DefaultLanguageFolder));
    }

    private static void AddCandidate(List<LocalizedAssetCandidate> result, string? root, string relativePath,
        LocalizedAssetLayer layer)
    {
        if (string.IsNullOrEmpty(root) || string.IsNullOrEmpty(relativePath))
            return;

        var full = Path.GetFullPath(Path.Combine(root, relativePath.Replace('/', Path.DirectorySeparatorChar)));

        // Order matters: keep the highest priority occurrence when two layers point at the same file
        if (result.Any(e => string.Equals(e.Path, full, StringComparison.OrdinalIgnoreCase)))
            return;

        result.Add(new LocalizedAssetCandidate(full, layer));
    }

    /// <summary>Normalizes and de-duplicates a hand-built candidate list, keeping the first occurrence.</summary>
    public static List<LocalizedAssetCandidate> NormalizeCandidates(IEnumerable<LocalizedAssetCandidate> candidates)
    {
        var result = new List<LocalizedAssetCandidate>();
        foreach (var candidate in candidates)
        {
            if (candidate == null || string.IsNullOrEmpty(candidate.Path))
                continue;

            var full = Path.GetFullPath(candidate.Path);
            if (result.Any(e => string.Equals(e.Path, full, StringComparison.OrdinalIgnoreCase)))
                continue;

            result.Add(candidate with { Path = full });
        }
        return result;
    }

    /// <summary>The highest-priority candidate that exists, or null.</summary>
    public string? ResolveFirstExisting(IEnumerable<LocalizedAssetCandidate> candidates)
        => candidates.FirstOrDefault(c => File.Exists(c.Path))?.Path;

    /// <summary>Every existing candidate, highest priority first.</summary>
    public List<LocalizedAssetCandidate> ResolveExisting(IEnumerable<LocalizedAssetCandidate> candidates)
        => candidates.Where(c => File.Exists(c.Path)).ToList();

    /// <summary>Existing directories among directory candidates, highest priority first.</summary>
    public List<LocalizedAssetCandidate> ResolveExistingDirectories(IEnumerable<LocalizedAssetCandidate> candidates)
        => candidates.Where(c => Directory.Exists(c.Path)).ToList();

    /// <summary>Reverses a priority-ordered candidate list so lower layers are merged first.</summary>
    public static IEnumerable<LocalizedAssetCandidate> MergeOrder(IEnumerable<LocalizedAssetCandidate> priorityOrder)
        => priorityOrder.Reverse();
}

/// <summary>
/// Ambient helpers for the running app: resolves against the install Assets, the selected project and the current
/// language, and coordinates cache invalidation when the project or language changes.
/// </summary>
public static class LocalizedAssets
{
    /// <summary>Raised after the project or language context changed. Subscribers clear their caches.</summary>
    public static event Action? Changed;

    /// <summary>Overrides the bundled Assets root (used by tests / the smoke harness). Null in normal runs.</summary>
    public static string? BaseAssetsRootOverride { get; set; }

    /// <summary>Overrides the current project path (used by tests / the smoke harness). Null in normal runs.</summary>
    public static string? ProjectPathOverride { get; set; }

    /// <summary>The bundled Assets root. In DEBUG developer builds the source Assets folder can be used instead.</summary>
    public static string BaseAssetsRoot
    {
        get
        {
            if (!string.IsNullOrWhiteSpace(BaseAssetsRootOverride))
                return Path.GetFullPath(BaseAssetsRootOverride);

#if DEBUG
            var developer = CFG.Current?.Developer;
            if (developer != null && developer.Developer_Enable_Tools &&
                !string.IsNullOrWhiteSpace(developer.Developer_Smithbox_Build_Folder))
            {
                var source = Path.GetFullPath(Path.Combine(developer.Developer_Smithbox_Build_Folder,
                    "src", "Smithbox.Data", "Assets"));
                if (Directory.Exists(source))
                    return source;
            }
#endif
            return Path.Combine(AppContext.BaseDirectory, "Assets");
        }
    }

    /// <summary>The selected project's folder, or null when no project is open.</summary>
    public static string? CurrentProjectPath
    {
        get
        {
            if (ProjectPathOverride != null)
                return string.IsNullOrWhiteSpace(ProjectPathOverride) ? null : ProjectPathOverride;

            var path = Smithbox.Orchestrator?.SelectedProject?.Descriptor?.ProjectPath;
            return string.IsNullOrWhiteSpace(path) ? null : path;
        }
    }

    /// <summary>The folder name of the active UI language, such as "Chinese".</summary>
    public static string CurrentLanguageFolder => LOC.CurrentLanguageFolder;

    public static LocalizedAssetResolver Create(string? projectPath = null, string? languageFolder = null)
        => new(BaseAssetsRoot, projectPath ?? CurrentProjectPath, languageFolder ?? CurrentLanguageFolder);

    public static LocalizedAssetResolver CreateForProjectPath(string? projectPath, string? languageFolder = null)
        => new(BaseAssetsRoot, projectPath, languageFolder ?? CurrentLanguageFolder);

    public static LocalizedAssetResolver CreateForProject(ProjectEntry? project, string? languageFolder = null)
        => new(BaseAssetsRoot, project?.Descriptor?.ProjectPath, languageFolder ?? CurrentLanguageFolder);

    /// <summary>
    /// Maps a language display name (as stored in settings, e.g. "Chinese") to its folder in Languages.json.
    /// Unknown names are returned unchanged, as the annotation languages use their names as folders.
    /// </summary>
    public static string GetLanguageFolder(string? languageName)
    {
        if (string.IsNullOrWhiteSpace(languageName))
            return CurrentLanguageFolder;

        var list = LOC.LanguageList;
        if (list != null)
        {
            var match = list.FirstOrDefault(e => e != null &&
                (string.Equals(e.Name, languageName, StringComparison.OrdinalIgnoreCase) ||
                 string.Equals(e.Folder, languageName, StringComparison.OrdinalIgnoreCase)));
            if (match != null && !string.IsNullOrWhiteSpace(match.Folder))
                return match.Folder;
        }

        return languageName;
    }

    /// <summary>Clears every cache that depends on the project or language (ScriptDocs, Lua AI notes, alias index).</summary>
    public static void Invalidate()
    {
        Changed?.Invoke();
    }

    /// <summary>Call when the selected project is opened, switched or closed.</summary>
    public static void OnProjectChanged()
    {
        Invalidate();
    }

    /// <summary>Call when the UI language changes.</summary>
    public static void OnLanguageChanged()
    {
        LOC.Load();
        Invalidate();
        RefreshAllProjects();
    }

    /// <summary>
    /// Call when an annotation language setting (Param/TAE) changes. Most annotation data holds every language at
    /// once; the TAE annotations are loaded in the selected language, so their defs are dropped.
    /// </summary>
    public static void OnAnnotationLanguageChanged()
    {
        foreach (var project in SnapshotProjects())
            project.Handler?.TimeActData?.ReloadLocalization();
    }

    private static List<ProjectEntry> SnapshotProjects()
    {
        var result = new List<ProjectEntry>();
        var orchestrator = Smithbox.Orchestrator;
        if (orchestrator?.Projects == null)
            return result;

        try
        {
            foreach (var project in orchestrator.Projects)
            {
                if (project?.Handler != null)
                    result.Add(project);
            }
        }
        catch (InvalidOperationException)
        {
            // The list changed on another thread: the next change will refresh what was missed
        }

        return result;
    }

    private static void RefreshAllProjects()
    {
        foreach (var project in SnapshotProjects())
            _ = RefreshProjectDataSafeAsync(project);
    }

    /// <summary>
    /// Re-reads the localization-dependent data of a project after a language or project context change.
    /// </summary>
    public static async Task RefreshProjectDataAsync(ProjectEntry? project)
    {
        var handler = project?.Handler;
        if (project == null || handler == null)
            return;

        if (handler.ProjectData != null)
            await handler.ProjectData.SetupAliases();

        if (handler.ParamData != null)
        {
            await handler.ParamData.SetupParamAnnotations();
            await handler.ParamData.SetupParamEnums();
            await handler.ParamData.SetupParamCategories();
            await handler.ParamData.SetupGraphAnnotations();
            await handler.ParamData.SetupRowFmgAnnotations();
        }

        if (handler.GparamData != null)
        {
            await handler.GparamData.SetupGparamAnnotations();
            await handler.GparamData.SetupGparamEnums();
        }

        if (handler.MapData != null)
        {
            await handler.MapData.SetupMapObjectNames();
            await handler.MapData.SetupAssetMasks();
        }

        handler.TimeActData?.ReloadLocalization();
    }

    private static async Task RefreshProjectDataSafeAsync(ProjectEntry project)
    {
        try
        {
            await RefreshProjectDataAsync(project);
        }
        catch (Exception e)
        {
            Smithbox.LogError(typeof(LocalizedAssets),
                LOC.Get("L10N_Refresh_Project_Data_Failed", project.Descriptor?.ProjectName ?? ""), e);
        }
    }
}
