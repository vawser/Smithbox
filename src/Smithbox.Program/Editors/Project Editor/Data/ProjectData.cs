#nullable enable
using StudioCore.Editors.MetadataEditor;
using System.Text.Json;

namespace StudioCore.Editors.Common;

public class ProjectData : IDisposable
{
    public ProjectEntry Project;

    // Empty until SetupAliases has run, so callers never see null
    public AliasStore Aliases = new();

    private ErEventFlagAllocation? eventFlags;
    private bool eventFlagsBuilt;

    public ProjectData(ProjectEntry project)
    {
        Project = project;
    }

    /// <summary>
    /// The event flags the game stores (ER only; null for other games or when the data can't be read).
    /// Built on first use from the project's eventflagalloclist files.
    /// </summary>
    public ErEventFlagAllocation? EventFlags
    {
        get
        {
            if (!eventFlagsBuilt && Project?.VFS != null)
            {
                eventFlagsBuilt = true;
                if (Project.Descriptor.ProjectType == ProjectType.ER)
                    eventFlags = ErEventFlagAllocation.TryBuild(Project);
            }
            return eventFlags;
        }
    }

    /// <summary>Rebuilds the event flag allocation on next use (after the eventflagalloclist files change)</summary>
    public void ResetEventFlags()
    {
        eventFlags = null;
        eventFlagsBuilt = false;
    }

    public async Task<bool> Setup()
    {
        await Task.Yield();

        // Aliases
        Task<bool> aliasesTask = SetupAliases();
        bool aliasesSetup = await aliasesTask;

        if (aliasesSetup)
        {
            Smithbox.Log(this,
                LOC.Get("PROJECT_Data_Setup_Aliases_PASS", Project.Descriptor.ProjectName));
        }
        else
        {
            Smithbox.LogError(this,
                LOC.Get("PROJECT_Data_Setup_Aliases_FAIL", Project.Descriptor.ProjectName));
        }

        return true;
    }

    public async void ReloadAliases()
    {
        // Aliases
        bool aliasesSetup;

        // async void: an exception after the await would end the program without the crash save
        try
        {
            aliasesSetup = await SetupAliases();
        }
        catch (Exception e)
        {
            Smithbox.LogError(this, LOC.Get("PROJECT_Data_Reload_Aliases_FAIL", Project.Descriptor.ProjectName), e);
            return;
        }

        if (aliasesSetup)
        {
            Smithbox.Log(this,
                LOC.Get("PROJECT_Data_Reload_Aliases_PASS", Project.Descriptor.ProjectName));
        }
        else
        {
            Smithbox.LogError(this,
                LOC.Get("PROJECT_Data_Reload_Aliases_FAIL", Project.Descriptor.ProjectName));
        }
    }

    /// <summary>
    /// Setup the alias store for this project. Aliases resolve project-localized → base language pack → legacy
    /// flat project file → bundled English, merged by ID; the base/project source toggles still gate each group.
    /// </summary>
    /// <returns></returns>
    public async Task<bool> SetupAliases()
    {
        await Task.Yield();

        var resolver = LocalizedAssets.CreateForProjectPath(Project.Descriptor.ProjectPath);

        var store = await LocalizedAliases.LoadAsync(
            resolver,
            Project.Descriptor.ProjectType,
            CFG.Current.Project.Project_Alias_Editor_Use_Base_Source,
            CFG.Current.Project.Project_Alias_Editor_Use_Project_Source,
            (sourceFile, e) =>
            {
                Smithbox.LogError(this, LOC.Get("PROJECT_Data_Deseralize_Alias_FAIL", sourceFile), e);
            },
            sourceFile =>
            {
                StudioCore.Application.ConfigFiles.KeepUnreadable(sourceFile, typeof(ProjectData));
            });

        Aliases = store;
        AliasHelper.InvalidateCache();

        return true;
    }

    #region Dispose
    public void Dispose()
    {
        // Swapped for an empty store rather than null: editors may still read it after the project closes
        Aliases = new();
        AliasHelper.InvalidateCache();
        eventFlags = null;
        GC.SuppressFinalize(this);
    }
    #endregion
}