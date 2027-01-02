using SoulsFormats;
using StudioCore.Application;
using StudioCore.Editors.Common;
using StudioCore.Editors.MetadataEditor;
using StudioCore.Editors.ModelEditor;
using StudioCore.Editors.ParamEditor;
using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Text.Json;

namespace StudioCore.Editors.TimeActEditor;

public class TimeActData : IDisposable
{
    public ProjectEntry Project;

    public TimeActBank PrimaryBank;

    /// <summary>
    /// The metadata of the game, laid out as the param metadata is:
    /// TAE/{Game}/Defs/{Def}.xml holds the event layouts, with internal names,
    /// TAE/{Game}/Enums/{Key}.json the enums the defs name,
    /// TAE/{Game}/Meta/{Def}.json what the fields of each event refer to and how they are edited,
    /// and TAE/{Game}/Annotations/{Language}/{Def}.json the annotated names of the fields of each event.
    /// Meta and annotations are keyed by event ID and the internal name of the field.
    /// </summary>
    private class TimeActDef
    {
        public string Name;
        public TAE.Template.BankTemplate Template;
        public TimeActMeta Meta = new();
        public TimeActAnnotations Annotations = new();

        // Keyed by event type and the internal name of the parameter
        public Dictionary<(int EventType, string Field), TimeActField> MetaFields = new();
        public Dictionary<(int EventType, string Field), TimeActFieldAnnotation> AnnotationFields = new();

        // Keyed by event type. Only the events the meta gives a known role are here.
        public Dictionary<int, TimeActSimulationRole> SimulationRoles = new();
        public Dictionary<int, long> AnimationBases = new();
        public Dictionary<int, long> AnimationSteps = new();

        public void BuildIndex()
        {
            MetaFields.Clear();
            AnnotationFields.Clear();
            SimulationRoles.Clear();
            AnimationBases.Clear();
            AnimationSteps.Clear();

            foreach (var ev in Meta.Events)
            {
                if (!string.IsNullOrEmpty(ev.Simulation) && Enum.TryParse(ev.Simulation, out TimeActSimulationRole role))
                {
                    SimulationRoles.TryAdd(ev.ID, role);
                    AnimationBases.TryAdd(ev.ID, ev.AnimationBase);
                    AnimationSteps.TryAdd(ev.ID, ev.AnimationStep);
                }

                foreach (var field in ev.Fields)
                {
                    MetaFields.TryAdd((ev.ID, field.Field), field);
                }
            }

            foreach (var ev in Annotations.Events)
            {
                foreach (var field in ev.Fields)
                {
                    AnnotationFields.TryAdd((ev.ID, field.Field), field);
                }
            }
        }
    }

    // Keyed by def name. A def whose template failed to load has a null template.
    private Dictionary<string, TimeActDef> Defs = new();

    // The def each event layout came from, so that an event finds its meta
    private Dictionary<TAE.Template.EventTemplate, TimeActDef> EventDefs = new();

    // Shared by the defs of the game. Read on first use.
    private Dictionary<string, ParamEnumEntry> Enums;

    public TimeActData(ProjectEntry project)
    {
        Project = project;
    }
    public async Task<bool> Setup()
    {
        await Task.Yield();

        PrimaryBank = new("Primary", Project, Project.VFS.FS);

        // Primary Bank
        Task<bool> primaryBankTask = PrimaryBank.Setup();
        bool primaryBankTaskResult = await primaryBankTask;

        if (!primaryBankTaskResult)
        {
            Smithbox.LogError(this, LOC.Get("TAE_Data_Setup_Primary_Bank_FAIL"));
        }
        else
        {
            Smithbox.Log(this, LOC.Get("TAE_Data_Setup_Primary_Bank_PASS"));
        }

        return primaryBankTaskResult;
    }

    /// <summary>
    /// Gets the meta of a parameter of an event, or null if there is none
    /// </summary>
    public TimeActField GetFieldMeta(TAE.Event ev, string parameterName)
    {
        if (ev?.Template is not { } eventTemplate || !EventDefs.TryGetValue(eventTemplate, out var def))
            return null;

        return def.MetaFields.GetValueOrDefault((ev.Type, parameterName));
    }

    /// <summary>
    /// Whether any parameter meta of the defs read so far matches, so a search can skip the time acts when none can
    /// hold what it looks for (the defs are read with <see cref="GetTemplate"/>)
    /// </summary>
    public bool AnyFieldMeta(Func<TimeActField, bool> match)
    {
        foreach (var def in Defs.Values)
        {
            if (def?.MetaFields.Values.Any(match) == true)
                return true;
        }

        return false;
    }

    /// <summary>
    /// What the viewport simulates for the event, from the Simulation of its meta
    /// </summary>
    public TimeActSimulationRole GetSimulationRole(TAE.Event ev)
    {
        if (ev?.Template is not { } eventTemplate || !EventDefs.TryGetValue(eventTemplate, out var def))
            return TimeActSimulationRole.None;

        return def.SimulationRoles.GetValueOrDefault(ev.Type, TimeActSimulationRole.None);
    }

    /// <summary>
    /// The AnimationStep of the meta of the event, which its AnimType is multiplied by, or 1
    /// </summary>
    public long GetAnimationStep(TAE.Event ev)
    {
        if (ev?.Template is not { } eventTemplate || !EventDefs.TryGetValue(eventTemplate, out var def))
            return 1;

        return def.AnimationSteps.GetValueOrDefault(ev.Type, 1);
    }

    /// <summary>
    /// The AnimationBase of the meta of the event, which its AnimType is added to
    /// </summary>
    public long GetAnimationBase(TAE.Event ev)
    {
        if (ev?.Template is not { } eventTemplate || !EventDefs.TryGetValue(eventTemplate, out var def))
            return 0;

        return def.AnimationBases.GetValueOrDefault(ev.Type);
    }

    /// <summary>
    /// Whether the meta tags any parameter of the event with the alias type, such as the FFXID of an effect event
    /// </summary>
    public bool HasAliasField(TAE.Event ev, ProjectAliasType aliasType) => GetAliasParameter(ev, aliasType) != null;

    /// <summary>
    /// The name of the first parameter of the event the meta tags with the alias type, or null if there is none
    /// </summary>
    public string GetAliasParameter(TAE.Event ev, ProjectAliasType aliasType)
    {
        if (ev?.Parameters == null)
            return null;

        var alias = aliasType.ToString();

        foreach (var parameter in ev.Parameters.Template.Values)
        {
            if (GetFieldMeta(ev, parameter.Name) is { } meta && meta.Alias == alias)
                return parameter.Name;
        }

        return null;
    }

    private Dictionary<int, string> SoundTypeLetters;

    /// <summary>
    /// The letter a SoundType value stands for in sound event names (1 → c for c000001000), read from the
    /// "(c)" in the English names of the SoundType enum, as the letters differ past 9 between games.
    /// Null when the enum has no letter for the value.
    /// </summary>
    public string GetSoundTypeLetter(int soundType)
    {
        if (SoundTypeLetters == null)
        {
            SoundTypeLetters = new();
            Enums ??= LoadEnums();

            if (Enums.TryGetValue("SoundType", out var entry))
            {
                foreach (var option in entry.Options)
                {
                    var text = option.Names.FirstOrDefault(n => n.Language == "English")?.Text ?? "";
                    var match = System.Text.RegularExpressions.Regex.Match(text, @"\(([a-z])\)");

                    if (match.Success && int.TryParse(option.Key, out var value))
                        SoundTypeLetters[value] = match.Groups[1].Value;
                }
            }
        }

        return SoundTypeLetters.GetValueOrDefault(soundType);
    }

    /// <summary>
    /// Gets the annotation of a parameter of an event, or null if there is none
    /// </summary>
    public TimeActFieldAnnotation GetFieldAnnotation(TAE.Event ev, string parameterName)
    {
        if (ev?.Template is not { } eventTemplate || !EventDefs.TryGetValue(eventTemplate, out var def))
            return null;

        return def.AnnotationFields.GetValueOrDefault((ev.Type, parameterName));
    }

    /// <summary>
    /// Gets the meta of a parameter of an event template, for when there is no event to hand, such as in a picker
    /// </summary>
    public TimeActField GetFieldMeta(TAE.Template.EventTemplate eventTemplate, string parameterName)
    {
        if (eventTemplate == null || !EventDefs.TryGetValue(eventTemplate, out var def))
            return null;

        return def.MetaFields.GetValueOrDefault((eventTemplate.ID, parameterName));
    }

    /// <summary>
    /// Gets the annotation of a parameter of an event template, for when there is no event to hand
    /// </summary>
    public TimeActFieldAnnotation GetFieldAnnotation(TAE.Template.EventTemplate eventTemplate, string parameterName)
    {
        if (eventTemplate == null || !EventDefs.TryGetValue(eventTemplate, out var def))
            return null;

        return def.AnnotationFields.GetValueOrDefault((eventTemplate.ID, parameterName));
    }

    /// <summary>
    /// The name a parameter of an event template is shown with, as <see cref="GetFieldDisplayName(TAE.Event, string)"/>
    /// </summary>
    public string GetFieldDisplayName(TAE.Template.EventTemplate eventTemplate, string parameterName)
    {
        if (CFG.Current.TimeActEditor.TimeActEditor_Field_Name_Mode is TimeActFieldNameMode.Annotation &&
            GetFieldAnnotation(eventTemplate, parameterName) is { Name.Length: > 0 } annotation)
        {
            return annotation.Name;
        }

        return parameterName;
    }

    /// <summary>
    /// The name a parameter is shown with: its annotation when there is one and annotations are on,
    /// or else the internal name in the event def
    /// </summary>
    public string GetFieldDisplayName(TAE.Event ev, string parameterName)
    {
        if (CFG.Current.TimeActEditor.TimeActEditor_Field_Name_Mode is TimeActFieldNameMode.Annotation &&
            GetFieldAnnotation(ev, parameterName) is { Name.Length: > 0 } annotation)
        {
            return annotation.Name;
        }

        return parameterName;
    }

    /// <summary>
    /// Whether the project's time acts can be saved. Every game's can: the Demon's Souls writer, once read-only for
    /// losing event data, writes all 128 DES time acts back byte-identical (Tools/DesFormatRoundTrip, 2026-11-08).
    /// </summary>
    public bool CanSaveTimeActs => true;

    /// <summary>
    /// Gets the event templates for a source. These don't have banks, as each file covers a single set of events.
    /// </summary>
    public TAE.Template.BankTemplate GetTemplate(TimeActContainerWrapper source)
    {
        var defName = GetDefName(source);

        if (defName == null || GetGameFolder() == null)
            return null;

        if (!Defs.TryGetValue(defName, out var def))
        {
            def = LoadDef(defName);
            Defs[defName] = def;
        }

        return def.Template;
    }

    /// <summary>
    /// Object time acts in Dark Souls have their own events. Every other time act uses the character def.
    /// </summary>
    private string GetDefName(TimeActContainerWrapper source)
    {
        return Project.Descriptor.ProjectType switch
        {
            ProjectType.DS1 or ProjectType.DS1R when source.Name.StartsWith('o') => "Object",
            ProjectType.DES or ProjectType.DS1 or ProjectType.DS1R or ProjectType.BB or ProjectType.DS3 or
                ProjectType.SDT or ProjectType.ER or ProjectType.AC6 or ProjectType.NR or
                ProjectType.DB or ProjectType.DB_NT => "Character",
            _ => null
        };
    }

    /// <summary>
    /// The folder under Assets/TAE with the metadata of the project's game. The remaster shares the time acts
    /// of Dark Souls, and both Duskbloods types share one set.
    /// </summary>
    private string GetGameFolder()
    {
        var game = Project.Descriptor.ProjectType switch
        {
            ProjectType.DS1R => ProjectType.DS1,
            ProjectType.DB_NT => ProjectType.DB,
            var type => type
        };

        var folder = Path.Join(AppContext.BaseDirectory, "Assets", "TAE", ProjectUtils.GetGameDirectory(game));

#if DEBUG
        if (CFG.Current.Developer.Developer_Enable_Tools)
        {
            folder = Path.Join(CFG.Current.Developer.Developer_Smithbox_Build_Folder, "src", "Smithbox.Data", "Assets", "TAE",
                ProjectUtils.GetGameDirectory(game));
        }
#endif

        return Directory.Exists(folder) ? folder : null;
    }

    // Read on first use; empty if the game has no Groups.json
    private TimeActGroupLookup GroupMap;

    /// <summary>
    /// The event group each event type sits in, in the game's own files (TAE/{Game}/Groups.json), for the editor to
    /// match when it makes a group. Empty if there is no file for the game.
    /// </summary>
    public TimeActGroupLookup GetGroupMap()
    {
        if (GroupMap != null)
            return GroupMap;

        GroupMap = TimeActGroupLookup.Empty;

        var folder = GetGameFolder();

        if (folder == null)
            return GroupMap;

        var path = Path.Join(folder, "Groups.json");

        if (!File.Exists(path))
            return GroupMap;

        try
        {
            var map = JsonSerializer.Deserialize(File.ReadAllText(path),
                TimeActEditorJsonSerializerContext.Default.TimeActGroupMap);

            GroupMap = new TimeActGroupLookup(map);
        }
        catch (Exception e)
        {
            Smithbox.LogError(this, LOC.Get("TAE_Data_Failed_To_Read_Group_Map", path), e);
        }

        return GroupMap;
    }

    private TimeActDef LoadDef(string defName)
    {
        var folder = GetGameFolder();
        var def = new TimeActDef { Name = defName };

        var defPath = Path.Join(folder, "Defs", $"{defName}.xml");

        try
        {
            def.Template = TAE.Template.ReadXMLFile(defPath, key => ResolveEnum(defName, key))[0];

            foreach (var eventTemplate in def.Template.Values)
            {
                EventDefs[eventTemplate] = def;
            }
        }
        catch (Exception e)
        {
            Smithbox.LogError(this, LOC.Get("TAE_Data_Failed_To_Read_Template", defPath), e);
        }

        var metaPath = Path.Join(folder, "Meta", $"{defName}.json");

        if (File.Exists(metaPath))
        {
            try
            {
                def.Meta = JsonSerializer.Deserialize(File.ReadAllText(metaPath),
                    TimeActEditorJsonSerializerContext.Default.TimeActMeta) ?? new TimeActMeta();
            }
            catch (Exception e)
            {
                Smithbox.LogError(this, LOC.Get("TAE_Data_Failed_To_Read_Meta", metaPath), e);
            }
        }

        var annotations = LoadAnnotations(defName);

        if (annotations != null)
            def.Annotations = annotations;

        def.BuildIndex();

        return def;
    }

    /// <summary>
    /// The annotations for a def, in the language picked for the param annotations, merged across layers:
    /// project current language → base current language → project English → base English. Fields or events only
    /// the lower layer defines keep falling back to it.
    /// </summary>
    private TimeActAnnotations LoadAnnotations(string defName)
    {
        var game = Project.Descriptor.ProjectType switch
        {
            ProjectType.DS1R => ProjectType.DS1,
            ProjectType.DB_NT => ProjectType.DB,
            var type => type
        };
        var gameDirectory = ProjectUtils.GetGameDirectory(game);
        var languageFolder = LocalizedAssets.GetLanguageFolder(CFG.Current.ParamEditor.ParamEditor_Annotation_Language);
        var resolver = LocalizedAssets.CreateForProjectPath(Project.Descriptor.ProjectPath, languageFolder);
        var candidates = resolver.GetLanguageFolderCandidates($"TAE/{gameDirectory}/Annotations/{defName}.json");

        TimeActAnnotations merged = null;

        // Low priority first: base English → project English → base language → project language
        foreach (var candidate in LocalizedAssetResolver.MergeOrder(candidates))
        {
            if (!File.Exists(candidate.Path))
                continue;

            try
            {
                var loaded = JsonSerializer.Deserialize(File.ReadAllText(candidate.Path),
                    TimeActEditorJsonSerializerContext.Default.TimeActAnnotations);

                if (loaded == null)
                    continue;

                merged ??= new TimeActAnnotations();
                LocalizedDataMerge.MergeTimeActAnnotations(merged, loaded);
            }
            catch (Exception e)
            {
                Smithbox.LogError(this, LOC.Get("TAE_Data_Failed_To_Read_Annotations", candidate.Path), e);
            }
        }

        return merged;
    }

    /// <summary>
    /// The options of an enum a def names, in their order in the file. They are named in the annotation language
    /// when they have a name in it, and otherwise in English.
    /// </summary>
    private IEnumerable<KeyValuePair<string, string>> ResolveEnum(string defName, string key)
    {
        Enums ??= LoadEnums();

        if (!Enums.TryGetValue(key, out var entry))
        {
            Smithbox.LogError(this, LOC.Get("TAE_Data_Missing_Enum", defName, key));
            return null;
        }

        string NameOf(ParamEnumOption option) =>
            option.Names.FirstOrDefault(n => n.Language == CFG.Current.ParamEditor.ParamEditor_Annotation_Language)?.Text
            ?? option.Names.FirstOrDefault(n => n.Language == "English")?.Text
            ?? option.Names.FirstOrDefault()?.Text
            ?? option.Key;

        return entry.Options.Select(o => new KeyValuePair<string, string>(NameOf(o), o.Key)).ToList();
    }

    private Dictionary<string, ParamEnumEntry> LoadEnums()
    {
        var enums = new Dictionary<string, ParamEnumEntry>();
        var gameDirectory = ProjectUtils.GetGameDirectory(GetGame());
        var resolver = LocalizedAssets.CreateForProjectPath(Project.Descriptor.ProjectPath);

        void ReadFolder(string folder)
        {
            if (string.IsNullOrEmpty(folder) || !Directory.Exists(folder))
                return;

            foreach (var path in Directory.EnumerateFiles(folder, "*.json"))
            {
                try
                {
                    var entry = JsonSerializer.Deserialize(File.ReadAllText(path),
                        ParamEditorJsonSerializerContext.Default.ParamEnumEntry);

                    if (entry?.Key == null)
                        continue;

                    // Base first, then the project's entries merged over it by key and language node
                    if (enums.TryGetValue(entry.Key, out var existing))
                        LocalizedDataMerge.MergeParamEnumEntry(existing, entry);
                    else
                        enums[entry.Key] = entry;
                }
                catch (Exception e)
                {
                    Smithbox.LogError(this, LOC.Get("TAE_Data_Failed_To_Read_Enum", path), e);
                }
            }
        }

        ReadFolder(resolver.ResolveBasePath($"TAE/{gameDirectory}/Enums"));
        ReadFolder(resolver.ResolveProjectRootPath($".smithbox/Assets/TAE/{gameDirectory}/Enums"));

        return enums;
    }

    private ProjectType GetGame()
    {
        return Project.Descriptor.ProjectType switch
        {
            ProjectType.DS1R => ProjectType.DS1,
            ProjectType.DB_NT => ProjectType.DB,
            var type => type
        };
    }

    /// <summary>
    /// Drops the lazily loaded defs/enums so annotations are re-read in the new language/project context on next use.
    /// </summary>
    public void ReloadLocalization()
    {
        Defs = new();
        EventDefs = new();
        Enums = null;
        SoundTypeLetters = null;
    }

    #region Dispose
    public void Dispose()
    {
        PrimaryBank?.Dispose();

        PrimaryBank = null;
        GC.SuppressFinalize(this);
    }
    #endregion
}
