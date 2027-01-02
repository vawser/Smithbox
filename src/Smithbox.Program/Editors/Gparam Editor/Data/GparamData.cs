using Microsoft.Extensions.Logging;
using StudioCore.Application;
using StudioCore.Editors.Common;
using StudioCore.Editors.ParamEditor;
using StudioCore.Logger;
using StudioCore.Utilities;
using System;
using System.IO;
using System.Linq;
using System.Text.Json;
using System.Threading.Tasks;

namespace StudioCore.Editors.GparamEditor;

public class GparamData : IDisposable
{
    public ProjectEntry Project;

    public GparamBank PrimaryBank;
    public GparamBank VanillaBank;

    public GparamAnnotationLanguages GparamAnnotationLanguages = new();

    // Annotations serve as both definitions (for add operations) and meta (for editing operations)
    public GparamAnnotations Annotations = new();
    public GparamEnums Enums;

    public GparamData(ProjectEntry project)
    {
        Project = project;
    }

    public async Task<bool> Setup()
    {
        await Task.Yield();

        PrimaryBank = new("Primary", Project, Project.VFS.FS);
        VanillaBank = new("Vanilla", Project, Project.VFS.VanillaFS);

        // Primary Bank
        Task<bool> primaryBankTask = PrimaryBank.Setup();
        bool primaryBankTaskResult = await primaryBankTask;

        if (!primaryBankTaskResult)
        {
            Smithbox.LogError(this, LOC.Get("GPARAM_Data_Setup_Primary_Bank_FAIL"));
        }
        else
        {
            Smithbox.Log(this, LOC.Get("GPARAM_Data_Setup_Primary_Bank_PASS"));
        }

        // Vanilla Bank
        Task<bool> vanillaBankTask = VanillaBank.Setup();
        bool vanillaBankTaskResult = await vanillaBankTask;

        if (!vanillaBankTaskResult)
        {
            Smithbox.LogError(this, LOC.Get("GPARAM_Data_Setup_Vanilla_Bank_FAIL"));
        }
        else
        {
            Smithbox.Log(this, LOC.Get("GPARAM_Data_Setup_Vanilla_Bank_PASS"));
        }

        // Gparam Annotations
        Task<bool> gparamAnnotationTask = SetupGparamAnnotations();
        bool gparamAnnotationTaskResult = await gparamAnnotationTask;

        if (!gparamAnnotationTaskResult)
        {
            Smithbox.LogError(this, LOC.Get("GPARAM_Data_Setup_GPARAM_Annotations_FAIL"));
        }
        else
        {
            Smithbox.Log(this, LOC.Get("GPARAM_Data_Setup_GPARAM_Annotations_PASS"));
        }

        // Gparam Enums
        Task<bool> gparamEnumsTask = SetupGparamEnums();
        bool gparamEnumsTaskResult = await gparamEnumsTask;

        if (!gparamEnumsTaskResult)
        {
            Smithbox.LogError(this, LOC.Get("GPARAM_Data_Setup_GPARAM_Enums_FAIL"));
        }
        else
        {
            Smithbox.Log(this, LOC.Get("GPARAM_Data_Setup_GPARAM_Enums_PASS"));
        }

        return primaryBankTaskResult && vanillaBankTaskResult;
    }

    public async Task<bool> SetupGparamAnnotations()
    {
        await Task.Yield();

        var resolver = LocalizedAssets.CreateForProjectPath(Project.Descriptor.ProjectPath);
        var game = ProjectUtils.GetGameDirectory(Project.Descriptor.ProjectType);

        // Build the language list first (base registration, plus any project additions)
        var languages = new GparamAnnotationLanguages();

        async Task ReadRegistration(string path)
        {
            if (string.IsNullOrEmpty(path) || !File.Exists(path))
                return;

            try
            {
                var file = await File.ReadAllTextAsync(path);
                var loaded = JsonSerializer.Deserialize(file, GparamEditorJsonSerializerContext.Default.GparamAnnotationLanguages);

                if (loaded?.Languages == null)
                    return;

                foreach (var lang in loaded.Languages)
                {
                    if (lang == null || string.IsNullOrEmpty(lang.Name))
                        continue;

                    var existing = languages.Languages.FirstOrDefault(e =>
                        string.Equals(e.Name, lang.Name, StringComparison.OrdinalIgnoreCase));

                    if (existing == null)
                        languages.Languages.Add(lang);
                    else if (!string.IsNullOrEmpty(lang.Folder))
                        existing.Folder = lang.Folder;
                }
            }
            catch (Exception e)
            {
                Smithbox.LogError(this, LOC.Get("GPARAM_Data_Failed_Deserialize_GPARAM_Annotation_Langs", path), e);
            }
        }

        await ReadRegistration(resolver.ResolveBasePath("GPARAM/Annotation Languages.json"));
        await ReadRegistration(resolver.ResolveProjectRootPath(".smithbox/Assets/GPARAM/Annotation Languages.json"));

        if (!languages.Languages.Any(e => string.Equals(e.Name, LocalizedAssetResolver.EnglishFolder, StringComparison.OrdinalIgnoreCase)))
        {
            languages.Languages.Add(new GparamAnnotationLanguageEntry
            {
                Name = LocalizedAssetResolver.EnglishFolder,
                Folder = LocalizedAssetResolver.EnglishFolder,
            });
        }

        // Then build the annotations
        var annotations = new GparamAnnotations();

        foreach (var lang in languages.Languages)
        {
            var paramList = new GparamAnnotationList();
            annotations.Entries.Add(lang, paramList);

            if (string.IsNullOrEmpty(lang.Folder))
                continue;

            var currentRelative = $"GPARAM/{game}/Gparam Annotations/{lang.Folder}";
            var defaultRelative = $"GPARAM/{game}/Gparam Annotations/{LocalizedAssetResolver.EnglishFolder}";
            var directories = resolver.GetCandidates(currentRelative, currentRelative, defaultRelative, defaultRelative);

            // Low priority first: base English → project English → base language → project language
            foreach (var directory in LocalizedAssetResolver.MergeOrder(directories))
            {
                if (!Directory.Exists(directory.Path))
                    continue;

                foreach (var entry in Directory.EnumerateFiles(directory.Path))
                {
                    try
                    {
                        var file = await File.ReadAllTextAsync(entry);
                        var layout = JsonSerializer.Deserialize(file, GparamEditorJsonSerializerContext.Default.GparamAnnotationEntry);

                        if (layout == null)
                            continue;

                        LocalizedDataMerge.MergeGparamAnnotationEntries(paramList.Params, new[] { layout });
                    }
                    catch (Exception e)
                    {
                        Smithbox.LogError(this, LOC.Get("GPARAM_Data_Failed_Deserialize_GPARAM_Annotation", entry), e);
                    }
                }
            }
        }

        GparamAnnotationLanguages = languages;
        Annotations = annotations;

        return true;
    }


    public async Task<bool> SetupGparamEnums()
    {
        await Task.Yield();

        var resolver = LocalizedAssets.CreateForProjectPath(Project.Descriptor.ProjectPath);
        var game = ProjectUtils.GetGameDirectory(Project.Descriptor.ProjectType);
        var enums = new GparamEnums();

        async Task ReadFolder(string folder)
        {
            if (string.IsNullOrEmpty(folder) || !Directory.Exists(folder))
                return;

            foreach (var entry in Directory.EnumerateFiles(folder))
            {
                try
                {
                    var file = await File.ReadAllTextAsync(entry);
                    var layout = JsonSerializer.Deserialize(file, GparamEditorJsonSerializerContext.Default.GparamEnumEntry);

                    if (layout == null || string.IsNullOrEmpty(layout.Key))
                        continue;

                    LocalizedDataMerge.MergeGparamEnumEntries(enums.List, new[] { layout });
                }
                catch (Exception e)
                {
                    Smithbox.LogError(this, LOC.Get("GPARAM_Data_Failed_Deserialize_GPARAM_Enum", entry), e);
                }
            }
        }

        // Base first, then the project's entries merged over it by key and language node
        await ReadFolder(resolver.ResolveBasePath($"GPARAM/{game}/Gparam Enums"));
        await ReadFolder(resolver.ResolveProjectRootPath($".smithbox/Assets/GPARAM/{game}/Gparam Enums"));

        Enums = enums;

        return true;
    }

    #region Dispose
    public void Dispose()
    {
        PrimaryBank?.Dispose();
        VanillaBank?.Dispose();

        PrimaryBank = null;
        VanillaBank = null;

        Annotations = null;
        Enums = null;
        GC.SuppressFinalize(this);
    }
    #endregion
}
