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
    /// Setup the alias store for this project
    /// </summary>
    /// <returns></returns>
    public async Task<bool> SetupAliases()
    {
        await Task.Yield();

        Aliases = new();

        HashSet<string> sourceDirectories = new();

        if(CFG.Current.Project.Project_Alias_Editor_Use_Base_Source)
        {
            var baseDir = Path.Join(AppContext.BaseDirectory, "Assets", "Aliases", ProjectUtils.GetGameDirectory(Project.Descriptor.ProjectType));

            sourceDirectories.Add(baseDir);
        }

        if (CFG.Current.Project.Project_Alias_Editor_Use_Project_Source)
        {
            var projectDir = Path.Join(Project.Descriptor.ProjectPath, ".smithbox", "Assets", "Aliases");

            sourceDirectories.Add(projectDir);
        }

        List<string> sourceFiles = sourceDirectories.Where(Directory.Exists).Select(dir => Directory.GetFiles(dir, "*.json")).SelectMany(f => f).ToList();

        foreach (string sourceFile in sourceFiles)
        {
            try
            {
                if (!Enum.TryParse(Path.GetFileNameWithoutExtension(sourceFile), out ProjectAliasType type)) continue;
                string text = await File.ReadAllTextAsync(sourceFile);
                try
                {
                    // A file holding "null" gave a null list, which made the sort below throw and stop every alias
                    // from loading
                    var entries = JsonSerializer.Deserialize(text, ProjectJsonSerializerContext.Default.ListAliasEntry) ?? new();
                    if (!Aliases.ContainsKey(type))
                    {
                        Aliases.TryAdd(type, entries);
                        continue;
                    }
                    Aliases[type] = entries.UnionBy(Aliases[type], e => e.ID).ToList();
                }
                catch (Exception e)
                {
                    Smithbox.LogError(this,
                        LOC.Get("PROJECT_Data_Deseralize_Alias_FAIL", sourceFile), e);

                    // The next alias save would write the aliases that did load over this file, losing the user's
                    // own: a copy is kept as .bak (or, if that fails, the file isn't saved over this session)
                    StudioCore.Application.ConfigFiles.KeepUnreadable(sourceFile, typeof(ProjectData));
                }
            }
            catch (Exception e)
            {
                Smithbox.LogError(this,
                    LOC.Get("PROJECT_Data_Read_Alias_FAIL", sourceFile), e);
            }
        }

        foreach ((ProjectAliasType type, List<AliasEntry> entries) in Aliases)
        {
            Aliases[type] = entries.OrderBy(e => e.ID).ToList();
        }

        return true;
    }

    #region Dispose
    public void Dispose()
    {
        // Swapped for an empty store rather than null: editors may still read it after the project closes
        Aliases = new();
        eventFlags = null;
        GC.SuppressFinalize(this);
    }
    #endregion
}