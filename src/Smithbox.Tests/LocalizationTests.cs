using StudioCore.Application;
using StudioCore.Editors.Common;
using StudioCore.Editors.GparamEditor;
using StudioCore.Editors.LuaEditor;
using StudioCore.Editors.MetadataEditor;
using StudioCore.Editors.ParamEditor;
using StudioCore.Interface;
using StudioCore.Preferences;
using System.Text.Json;

namespace SmithboxTests;

/// <summary>
///     Localization resolution: project-level localization over the base language pack over the bundled English,
///     with per-entry fallback and cache invalidation on language/project changes.
/// </summary>
public class LocalizationTests : IDisposable
{
    private readonly string _root;

    private string BaseAssets => Path.Combine(_root, "install", "Assets");
    private string ProjectDir => Path.Combine(_root, "project");

    public LocalizationTests()
    {
        _root = Path.Combine(Path.GetTempPath(), "smithbox-l10n-tests-" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(BaseAssets);
        Directory.CreateDirectory(ProjectDir);

        CFG.Current ??= new CFG();
    }

    public void Dispose()
    {
        try
        {
            if (Directory.Exists(_root))
                Directory.Delete(_root, true);
        }
        catch (IOException)
        {
        }
    }

    private void Write(string path, string content)
    {
        Directory.CreateDirectory(Path.GetDirectoryName(path)!);
        File.WriteAllText(path, content);
    }

    private static string AliasJson(params (string Id, string Name)[] entries)
        => "[" + string.Join(",", entries.Select(e =>
            $"{{\"ID\":\"{e.Id}\",\"Name\":\"{e.Name}\",\"Description\":\"\",\"Tags\":[]}}")) + "]";

    [Fact]
    public void Resolver_OrdersCandidates_ProjectCurrent_BaseCurrent_ProjectDefault_BaseDefault()
    {
        var resolver = new LocalizedAssetResolver(BaseAssets, ProjectDir, "Chinese");

        // Subfolder-language layout: base default is flat, localized copies live in <Lang>/
        var candidates = resolver.GetSubfolderLanguageCandidates("ESD/Docs/ER.json");

        Assert.Equal(4, candidates.Count);
        Assert.Equal(LocalizedAssetLayer.ProjectCurrentLanguage, candidates[0].Layer);
        Assert.Equal(Path.Combine(ProjectDir, ".smithbox", "Assets", "ESD", "Docs", "Chinese", "ER.json"), candidates[0].Path);
        Assert.Equal(LocalizedAssetLayer.BaseCurrentLanguage, candidates[1].Layer);
        Assert.Equal(Path.Combine(BaseAssets, "ESD", "Docs", "Chinese", "ER.json"), candidates[1].Path);
        Assert.Equal(LocalizedAssetLayer.ProjectDefault, candidates[2].Layer);
        Assert.Equal(Path.Combine(ProjectDir, ".smithbox", "Assets", "ESD", "Docs", "ER.json"), candidates[2].Path);
        Assert.Equal(LocalizedAssetLayer.BaseDefault, candidates[3].Layer);
        Assert.Equal(Path.Combine(BaseAssets, "ESD", "Docs", "ER.json"), candidates[3].Path);

        foreach (var candidate in candidates)
            Write(candidate.Path, candidate.Layer.ToString());

        Assert.Equal(candidates[0].Path, resolver.ResolveFirstExisting(candidates));

        // Each layer takes over once the higher ones are gone
        File.Delete(candidates[0].Path);
        Assert.Equal(candidates[1].Path, resolver.ResolveFirstExisting(candidates));
        File.Delete(candidates[1].Path);
        Assert.Equal(candidates[2].Path, resolver.ResolveFirstExisting(candidates));
        File.Delete(candidates[2].Path);
        Assert.Equal(candidates[3].Path, resolver.ResolveFirstExisting(candidates));
        File.Delete(candidates[3].Path);
        Assert.Null(resolver.ResolveFirstExisting(candidates));
    }

    [Fact]
    public void Resolver_LanguageFolderLayout_UsesEnglishFolderForDefault()
    {
        var resolver = new LocalizedAssetResolver(BaseAssets, ProjectDir, "Chinese");

        var candidates = resolver.GetLanguageFolderCandidates("PARAM/ER/Param Annotations/Camp.json");

        Assert.Equal(new[]
        {
            Path.Combine(ProjectDir, ".smithbox", "Assets", "PARAM", "ER", "Param Annotations", "Chinese", "Camp.json"),
            Path.Combine(BaseAssets, "PARAM", "ER", "Param Annotations", "Chinese", "Camp.json"),
            Path.Combine(ProjectDir, ".smithbox", "Assets", "PARAM", "ER", "Param Annotations", "English", "Camp.json"),
            Path.Combine(BaseAssets, "PARAM", "ER", "Param Annotations", "English", "Camp.json"),
        }, candidates.Select(c => c.Path).ToArray());
    }

    [Fact]
    public void Resolver_WithoutProject_OnlyHasBaseLayers()
    {
        var resolver = new LocalizedAssetResolver(BaseAssets, null, "Chinese");
        var candidates = resolver.GetSubfolderLanguageCandidates("ESD/Docs/ER.json");

        Assert.Equal(2, candidates.Count);
        Assert.All(candidates, c => Assert.False(c.IsProject));
        Assert.Equal(LocalizedAssetLayer.BaseCurrentLanguage, candidates[0].Layer);
        Assert.Equal(LocalizedAssetLayer.BaseDefault, candidates[1].Layer);
    }

    [Fact]
    public void Aliases_MergeById_FollowingPriority_AndKeepMissingEntries()
    {
        // Base English
        Write(Path.Combine(BaseAssets, "Aliases", "ER", "Characters.json"),
            AliasJson(("1", "BaseEn1"), ("2", "BaseEn2"), ("3", "BaseEn3"), ("4", "BaseEn4")));

        // Base language pack
        Write(Path.Combine(BaseAssets, "Aliases", "ER", "Chinese", "Characters.json"),
            AliasJson(("2", "BaseZh2"), ("3", "BaseZh3")));

        // Legacy flat project file (no game folder), lower than the base language pack
        Write(Path.Combine(ProjectDir, ".smithbox", "Assets", "Aliases", "Characters.json"),
            AliasJson(("1", "ProjFlat1"), ("2", "ProjFlat2")));

        // Project-level localization, highest priority
        Write(Path.Combine(ProjectDir, ".smithbox", "Assets", "Aliases", "ER", "Chinese", "Characters.json"),
            AliasJson(("3", "ProjZh3")));

        var resolver = new LocalizedAssetResolver(BaseAssets, ProjectDir, "Chinese");
        var store = LocalizedAliases.Load(resolver, ProjectType.ER, useBase: true, useProject: true);
        var aliases = store[ProjectAliasType.Characters];

        Assert.Equal(new[] { "1", "2", "3", "4" }, aliases.Select(e => e.ID).ToArray());
        Assert.Equal("ProjFlat1", aliases.Single(e => e.ID == "1").Name); // project flat beats base English
        Assert.Equal("BaseZh2", aliases.Single(e => e.ID == "2").Name); // base language beats project flat
        Assert.Equal("ProjZh3", aliases.Single(e => e.ID == "3").Name); // project language beats base language
        Assert.Equal("BaseEn4", aliases.Single(e => e.ID == "4").Name); // partial translations keep English fallback
    }

    [Fact]
    public void Aliases_LanguageSwitch_ChineseAndEnglishResolveDifferently()
    {
        Write(Path.Combine(BaseAssets, "Aliases", "ER", "MapNames.json"),
            AliasJson(("m10", "BaseEn")));
        Write(Path.Combine(BaseAssets, "Aliases", "ER", "Chinese", "MapNames.json"),
            AliasJson(("m10", "BaseZh")));
        Write(Path.Combine(ProjectDir, ".smithbox", "Assets", "Aliases", "ER", "Chinese", "MapNames.json"),
            AliasJson(("m10", "ProjZh")));

        var chinese = LocalizedAliases.Load(new LocalizedAssetResolver(BaseAssets, ProjectDir, "Chinese"),
            ProjectType.ER, true, true)[ProjectAliasType.MapNames];
        var english = LocalizedAliases.Load(new LocalizedAssetResolver(BaseAssets, ProjectDir, "English"),
            ProjectType.ER, true, true)[ProjectAliasType.MapNames];

        Assert.Equal("ProjZh", chinese.Single().Name);
        Assert.Equal("BaseEn", english.Single().Name);
    }

    [Fact]
    public void Aliases_BaseAndProjectToggles_StillGateTheirLayers()
    {
        Write(Path.Combine(BaseAssets, "Aliases", "ER", "Characters.json"), AliasJson(("1", "BaseEn")));
        Write(Path.Combine(ProjectDir, ".smithbox", "Assets", "Aliases", "Characters.json"), AliasJson(("2", "Proj")));

        var resolver = new LocalizedAssetResolver(BaseAssets, ProjectDir, "Chinese");

        var baseOnly = LocalizedAliases.Load(resolver, ProjectType.ER, useBase: true, useProject: false);
        Assert.Equal(new[] { "1" }, baseOnly[ProjectAliasType.Characters].Select(e => e.ID).ToArray());

        var projectOnly = LocalizedAliases.Load(resolver, ProjectType.ER, useBase: false, useProject: true);
        Assert.Equal(new[] { "2" }, projectOnly[ProjectAliasType.Characters].Select(e => e.ID).ToArray());
    }

    [Fact]
    public void ScriptDocs_ResolvesProjectCurrent_ThenBaseCurrent_ThenBaseEnglish()
    {
        static string Doc(string text)
            => $"{{\"Game\":\"ER\",\"Entries\":[{{\"Type\":\"Function\",\"Id\":1,\"Description\":\"{text}\"}}]}}";

        Write(Path.Combine(BaseAssets, "ESD", "Docs", "ER.json"), Doc("base-en"));
        Write(Path.Combine(BaseAssets, "ESD", "Docs", "Chinese", "ER.json"), Doc("base-zh"));
        Write(Path.Combine(ProjectDir, ".smithbox", "Assets", "ESD", "Docs", "Chinese", "ER.json"), Doc("project-zh"));

        var resolver = new LocalizedAssetResolver(BaseAssets, ProjectDir, "Chinese");

        ScriptDocs.ClearCache();
        Assert.Equal("project-zh", ScriptDocs.Load("ESD/Docs", ProjectType.ER, resolver).Entries[0].Description);

        File.Delete(Path.Combine(ProjectDir, ".smithbox", "Assets", "ESD", "Docs", "Chinese", "ER.json"));
        ScriptDocs.ClearCache();
        Assert.Equal("base-zh", ScriptDocs.Load("ESD/Docs", ProjectType.ER, resolver).Entries[0].Description);

        File.Delete(Path.Combine(BaseAssets, "ESD", "Docs", "Chinese", "ER.json"));
        ScriptDocs.ClearCache();
        Assert.Equal("base-en", ScriptDocs.Load("ESD/Docs", ProjectType.ER, resolver).Entries[0].Description);
    }

    [Fact]
    public void ScriptDocs_CacheKeysProjectAndLanguage_AndIsClearedByInvalidate()
    {
        static string Doc(string text)
            => $"{{\"Game\":\"ER\",\"Entries\":[{{\"Type\":\"Function\",\"Id\":1,\"Description\":\"{text}\"}}]}}";

        var otherProject = Path.Combine(_root, "project2");
        var chinese = new LocalizedAssetResolver(BaseAssets, ProjectDir, "Chinese");
        var english = new LocalizedAssetResolver(BaseAssets, ProjectDir, "English");
        var other = new LocalizedAssetResolver(BaseAssets, otherProject, "Chinese");

        Write(Path.Combine(ProjectDir, ".smithbox", "Assets", "LUA", "Docs", "Chinese", "ER.json"), Doc("A"));
        Write(Path.Combine(ProjectDir, ".smithbox", "Assets", "LUA", "Docs", "English", "ER.json"), Doc("A-en"));
        Write(Path.Combine(otherProject, ".smithbox", "Assets", "LUA", "Docs", "Chinese", "ER.json"), Doc("B"));

        ScriptDocs.ClearCache();

        // A different project or language has its own cache entry
        Assert.Equal("A", ScriptDocs.Load("LUA/Docs", ProjectType.ER, chinese).Entries[0].Description);
        Assert.Equal("A-en", ScriptDocs.Load("LUA/Docs", ProjectType.ER, english).Entries[0].Description);
        Assert.Equal("B", ScriptDocs.Load("LUA/Docs", ProjectType.ER, other).Entries[0].Description);

        // Same resolved file stays cached until cleared
        var file = Path.Combine(ProjectDir, ".smithbox", "Assets", "LUA", "Docs", "Chinese", "ER.json");
        File.WriteAllText(file, Doc("A2"));
        Assert.Equal("A", ScriptDocs.Load("LUA/Docs", ProjectType.ER, chinese).Entries[0].Description);

        // Project/language change clears the caches through the shared event
        LocalizedAssets.Invalidate();
        Assert.Equal("A2", ScriptDocs.Load("LUA/Docs", ProjectType.ER, chinese).Entries[0].Description);
    }

    [Fact]
    public void LuaAiMethods_ResolvesProjectCurrent_AndInvalidates()
    {
        static string Methods(string description)
            => $"{{\"Methods\":[{{\"Receiver\":\"ai\",\"Name\":\"GetDist\",\"Description\":\"{description}\"}}]}}";

        var resolver = new LocalizedAssetResolver(BaseAssets, ProjectDir, "Chinese");

        Write(Path.Combine(BaseAssets, "LUA", "AI Methods.json"), Methods("base-en"));
        Write(Path.Combine(BaseAssets, "LUA", "Chinese", "AI Methods.json"), Methods("base-zh"));
        Write(Path.Combine(ProjectDir, ".smithbox", "Assets", "LUA", "Chinese", "AI Methods.json"), Methods("project-zh"));

        Assert.Equal("project-zh", LuaAiMethods.Load(resolver).Methods["GetDist"].Description);

        File.Delete(Path.Combine(ProjectDir, ".smithbox", "Assets", "LUA", "Chinese", "AI Methods.json"));
        Assert.Equal("base-zh", LuaAiMethods.Load(resolver).Methods["GetDist"].Description);

        // And the ambient cache is dropped by the shared invalidation event
        LocalizedAssets.Invalidate();
        LuaAiMethods.Invalidate();
        Assert.Equal("base-zh", LuaAiMethods.Load(resolver).Methods["GetDist"].Description);
    }

    [Fact]
    public void ParamEnums_MergeLanguageNodes_ProjectOverridesBase_AndFallsBackToEnglish()
    {
        CFG.Current.ParamEditor.ParamEditor_Annotation_Language = "Chinese";

        var baseEntry = new ParamEnumEntry
        {
            Key = "TEST_ENUM",
            Names = new List<ParamCategoryTextEntry> { new("English", "Base Name"), new("Chinese", "基础名") },
            Options = new List<ParamEnumOption>
            {
                new()
                {
                    Key = "0",
                    Names = new List<ParamCategoryTextEntry> { new("English", "Base En 0"), new("Chinese", "基础0") },
                    Descriptions = new List<ParamCategoryTextEntry> { new("English", "Base Desc 0") },
                },
                new()
                {
                    Key = "1",
                    Names = new List<ParamCategoryTextEntry> { new("English", "Base En 1") },
                },
            },
        };

        var projectEntry = new ParamEnumEntry
        {
            Key = "TEST_ENUM",
            Names = new List<ParamCategoryTextEntry> { new("Chinese", "项目名") },
            Options = new List<ParamEnumOption>
            {
                new()
                {
                    Key = "0",
                    Names = new List<ParamCategoryTextEntry> { new("Chinese", "项目0") },
                    Descriptions = new List<ParamCategoryTextEntry> { new("Chinese", "项目描述0") },
                },
                new()
                {
                    Key = "2",
                    Names = new List<ParamCategoryTextEntry> { new("English", "Project En 2"), new("Chinese", "项目2") },
                },
            },
        };

        var list = new List<ParamEnumEntry>();
        LocalizedDataMerge.MergeParamEnumEntries(list, new[] { baseEntry });
        LocalizedDataMerge.MergeParamEnumEntries(list, new[] { projectEntry });

        var merged = Assert.Single(list);
        Assert.Equal(3, merged.Options.Count);

        // Project current language node wins; base English node kept for fallback
        Assert.Equal("项目名", merged.GetName());
        Assert.Equal("项目名", LocalizedDataMerge.GetLocalizedText(merged.Names, "Chinese"));
        Assert.Equal("Base Name", LocalizedDataMerge.GetLocalizedText(merged.Names, "English"));

        var option0 = merged.Options.Single(o => o.Key == "0");
        Assert.Equal("项目0", option0.GetName());
        Assert.Equal("项目描述0", option0.GetDescription());
        Assert.Equal("Base En 0", LocalizedDataMerge.GetLocalizedText(option0.Names, "English"));

        // Option only defined in base keeps its Chinese; option only defined in project is added
        var option1 = merged.Options.Single(o => o.Key == "1");
        Assert.Equal("Base En 1", option1.GetName()); // no Chinese node: falls back to English

        var option2 = merged.Options.Single(o => o.Key == "2");
        Assert.Equal("项目2", option2.GetName());
        Assert.Equal("Project En 2", LocalizedDataMerge.GetLocalizedText(option2.Names, "English"));
    }

    [Fact]
    public void ParamCategories_MergeDisplayNames_ProjectOverrides_AndFallsBackToEnglish()
    {
        CFG.Current.ParamEditor.ParamEditor_Annotation_Language = "Chinese";

        var baseCategory = new ParamCategoryEntry
        {
            Key = "Common",
            Params = new List<string> { "A" },
            DisplayNames = new List<ParamCategoryNameEntry>
            {
                new() { Language = "English", Name = "Common" },
                new() { Language = "Chinese", Name = "基础分类" },
            },
        };

        var projectCategory = new ParamCategoryEntry
        {
            Key = "Common",
            DisplayNames = new List<ParamCategoryNameEntry>
            {
                new() { Language = "Chinese", Name = "项目分类" },
            },
        };

        var list = new List<ParamCategoryEntry>();
        LocalizedDataMerge.MergeParamCategoryEntries(list, new[] { baseCategory });
        LocalizedDataMerge.MergeParamCategoryEntries(list, new[] { projectCategory });

        var merged = Assert.Single(list);
        Assert.Equal("项目分类", merged.GetDisplayName());
        Assert.Equal(new[] { "A" }, merged.Params.ToArray()); // base params kept when the overlay only renames

        CFG.Current.ParamEditor.ParamEditor_Annotation_Language = "Japanese"; // no Japanese node: English fallback
        Assert.Equal("Common", merged.GetDisplayName());
    }

    [Fact]
    public async Task MapObjectNames_ProjectMissingMap_FallsBackToBase_AndFollowsLayerPriority()
    {
        static string Map(string name, string id, string entryName)
            => $"{{\"Name\":\"{name}\",\"Entries\":[{{\"ID\":\"{id}\",\"Name\":\"{entryName}\"}}]}}";

        var baseFolder = Path.Combine(BaseAssets, "MSB", "ER", "Map Object Names");
        var baseZhFolder = Path.Combine(baseFolder, "Chinese");
        var projectFolder = Path.Combine(ProjectDir, ".smithbox", "Project", "Map Object Names");
        var projectZhFolder = Path.Combine(projectFolder, "Chinese");

        // Base English has both maps; the project only has m10 in its own Chinese folder
        Write(Path.Combine(baseFolder, "m10_00_00_00.json"), Map("m10_00_00_00", "100", "BaseEn10"));
        Write(Path.Combine(baseFolder, "m11_00_00_00.json"), Map("m11_00_00_00", "200", "BaseEn11"));
        Write(Path.Combine(projectZhFolder, "m10_00_00_00.json"), Map("m10_00_00_00", "100", "ProjZh10"));

        var resolver = new LocalizedAssetResolver(BaseAssets, ProjectDir, "Chinese");
        var names = await LocalizedMapObjectNames.LoadAsync(resolver, "ER");

        // Project directory exists but lacks m11: the bundled map still loads
        Assert.Equal("ProjZh10", names["m10_00_00_00"].Entries[0].Name);
        Assert.Equal("BaseEn11", names["m11_00_00_00"].Entries[0].Name);

        // Base current language beats the project's legacy flat file
        Write(Path.Combine(projectFolder, "m10_00_00_00.json"), Map("m10_00_00_00", "100", "ProjFlat10"));
        Write(Path.Combine(baseZhFolder, "m10_00_00_00.json"), Map("m10_00_00_00", "100", "BaseZh10"));

        names = await LocalizedMapObjectNames.LoadAsync(resolver, "ER");
        Assert.Equal("ProjZh10", names["m10_00_00_00"].Entries[0].Name); // project current wins

        File.Delete(Path.Combine(projectZhFolder, "m10_00_00_00.json"));
        names = await LocalizedMapObjectNames.LoadAsync(resolver, "ER");
        Assert.Equal("BaseZh10", names["m10_00_00_00"].Entries[0].Name);

        File.Delete(Path.Combine(baseZhFolder, "m10_00_00_00.json"));
        names = await LocalizedMapObjectNames.LoadAsync(resolver, "ER");
        Assert.Equal("ProjFlat10", names["m10_00_00_00"].Entries[0].Name);

        // Entries missing from the project file keep falling back to base entries of the same map
        Write(Path.Combine(projectFolder, "m10_00_00_00.json"),
            "{\"Name\":\"m10_00_00_00\",\"Entries\":[{\"ID\":\"101\",\"Name\":\"Extra\"}]}");
        Write(Path.Combine(baseFolder, "m10_00_00_00.json"),
            "{\"Name\":\"m10_00_00_00\",\"Entries\":[{\"ID\":\"100\",\"Name\":\"BaseEn10\"},{\"ID\":\"101\",\"Name\":\"BaseEn101\"}]}");

        names = await LocalizedMapObjectNames.LoadAsync(resolver, "ER");
        Assert.Equal("BaseEn10", names["m10_00_00_00"].Entries.Single(e => e.ID == "100").Name);
        Assert.Equal("Extra", names["m10_00_00_00"].Entries.Single(e => e.ID == "101").Name);

        // Switching to English drops the Chinese folders
        var english = new LocalizedAssetResolver(BaseAssets, ProjectDir, "English");
        names = await LocalizedMapObjectNames.LoadAsync(english, "ER");
        Assert.Equal("Extra", names["m10_00_00_00"].Entries.Single(e => e.ID == "101").Name);
    }

    [Fact]
    public void RowNames_MergeRowsById_WithFallback()
    {
        var lower = new RowNameParam
        {
            Name = "Weapon",
            Entries = new List<RowNameEntry>
            {
                new() { ID = 10, Entries = new List<string> { "BaseEn 10" } },
                new() { ID = 20, Entries = new List<string> { "BaseEn 20" } },
            },
        };
        var higher = new RowNameParam
        {
            Name = "Weapon",
            Entries = new List<RowNameEntry>
            {
                new() { ID = 10, Entries = new List<string> { "项目 10" } },
                new() { ID = 30, Entries = new List<string> { "项目 30" } },
            },
        };

        var list = new List<RowNameParam>();
        LocalizedDataMerge.MergeRowNameParams(list, new[] { lower });
        LocalizedDataMerge.MergeRowNameParams(list, new[] { higher });

        var merged = Assert.Single(list);
        Assert.Equal(new[] { 10, 20, 30 }, merged.Entries.Select(e => e.ID).ToArray());
        Assert.Equal("项目 10", merged.Entries.Single(e => e.ID == 10).Entries[0]);
        Assert.Equal("BaseEn 20", merged.Entries.Single(e => e.ID == 20).Entries[0]);
        Assert.Equal("项目 30", merged.Entries.Single(e => e.ID == 30).Entries[0]);
    }
}

/// <summary>
///     LOC reads process wide static state (Startup.Current, Languages, the lookup tables), so tests touching it
///     must not run alongside other collections.
/// </summary>
[CollectionDefinition("LOC static state", DisableParallelization = true)]
public class LocStaticStateCollection
{
}

[Collection("LOC static state")]
public class LocBaseLocalizationTests : IDisposable
{
    private readonly string _root;
    private readonly string? _previousBaseAssets;
    private readonly string? _previousProject;
    private readonly string _previousProgramLanguage;
    private readonly bool _previousSetProgramLanguage;

    private string BaseAssets => Path.Combine(_root, "install", "Assets");
    private string ProjectDir => Path.Combine(_root, "project");

    public LocBaseLocalizationTests()
    {
        _root = Path.Combine(Path.GetTempPath(), "smithbox-loc-tests-" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(BaseAssets);
        Directory.CreateDirectory(ProjectDir);

        _previousBaseAssets = LocalizedAssets.BaseAssetsRootOverride;
        _previousProject = LocalizedAssets.ProjectPathOverride;

        // TestLogging may not have run for this collection yet
        Startup.Current ??= new Startup();
        _previousProgramLanguage = Startup.Current.Program_Language;
        _previousSetProgramLanguage = Startup.Current.SetProgramLanguage;

        LocalizedAssets.BaseAssetsRootOverride = BaseAssets;
        LocalizedAssets.ProjectPathOverride = ProjectDir;

        WriteLanguages();
        WriteLocalization("English", "TEST_KEY", "Base English");
        WriteLocalization("English", "ONLY_BASE_EN", "Only Base EN");
        WriteLocalization("Chinese", "TEST_KEY", "基础中文");
        WriteLocalization("Chinese", "ONLY_BASE_ZH", "仅基础中文");

        Startup.Current.SetProgramLanguage = true;
    }

    public void Dispose()
    {
        Startup.Current.Program_Language = _previousProgramLanguage;
        Startup.Current.SetProgramLanguage = _previousSetProgramLanguage;
        LocalizedAssets.BaseAssetsRootOverride = _previousBaseAssets;
        LocalizedAssets.ProjectPathOverride = _previousProject;

        try
        {
            if (Directory.Exists(_root))
                Directory.Delete(_root, true);
        }
        catch (IOException)
        {
        }
    }

    private static void Write(string path, string content)
    {
        Directory.CreateDirectory(Path.GetDirectoryName(path)!);
        File.WriteAllText(path, content);
    }

    private void WriteLanguages()
    {
        Write(Path.Combine(BaseAssets, "Localization", "Languages.json"),
            """
            {
              "Languages": [
                { "Key": "SYS_Language_English", "Name": "English", "Folder": "English", "UICulture": "en" },
                { "Key": "SYS_Language_Chinese", "Name": "Chinese", "Folder": "Chinese", "UICulture": "zh" }
              ]
            }
            """);
    }

    private static string EntriesJson(params (string Key, string Text)[] entries)
        => "{\"Entries\":[" + string.Join(",", entries.Select(e =>
            $"{{\"Key\":\"{e.Key}\",\"Text\":\"{e.Text}\"}}")) + "]}";

    private void WriteLocalization(string folder, string key, string text)
    {
        var path = Path.Combine(BaseAssets, "Localization", folder, "Terms.json");
        var existing = File.Exists(path) ? File.ReadAllText(path) : null;
        AppendEntry(path, existing, key, text);
    }

    private void WriteProject(string folder, string key, string text)
    {
        var path = Path.Combine(ProjectDir, ".smithbox", "Assets", "Localization", folder, "Terms.json");
        var existing = File.Exists(path) ? File.ReadAllText(path) : null;
        AppendEntry(path, existing, key, text);
    }

    // Simple merge into the Entries array: each helper call adds one entry to the same file
    private static void AppendEntry(string path, string? existing, string key, string text)
    {
        var entry = $"{{\"Key\":\"{key}\",\"Text\":\"{text}\"}}";
        string json;
        if (existing == null)
            json = EntriesJson((key, text));
        else
            json = existing.Substring(0, existing.Length - 2) + "," + entry + "]}";

        Write(path, json);
    }

    private static void UseLanguage(string name)
    {
        Startup.Current.Program_Language = name;
        LOC.Setup();
        LOC.Load();
    }

    [Fact]
    public void Loc_BaseCurrentLanguage_OverridesEnglish_AndSwitchingLanguageRefreshesTexts()
    {
        UseLanguage("Chinese");

        Assert.Equal("基础中文", LOC.Get("TEST_KEY"));
        Assert.Equal("仅基础中文", LOC.Get("ONLY_BASE_ZH"));
        // English is the fallback for keys missing from the current language
        Assert.Equal("Only Base EN", LOC.Get("ONLY_BASE_EN"));
        Assert.Equal("MISSING_KEY", LOC.Get("MISSING_KEY"));

        UseLanguage("English");

        Assert.Equal("Base English", LOC.Get("TEST_KEY"));
        Assert.Equal("Only Base EN", LOC.Get("ONLY_BASE_EN"));
        // Chinese-only entries must not leak into English
        Assert.Equal("ONLY_BASE_ZH", LOC.Get("ONLY_BASE_ZH"));
        Assert.Equal("MISSING_KEY", LOC.Get("MISSING_KEY"));
    }

    [Fact]
    public void Loc_ProjectLocalizationFolder_IsIgnored()
    {
        // Even with a selected project and UI override files present, LOC only reads the base pack
        WriteProject("Chinese", "TEST_KEY", "项目中文");
        WriteProject("Chinese", "ONLY_PROJECT", "仅项目条目");
        WriteProject("English", "TEST_KEY", "Project English");

        UseLanguage("Chinese");
        Assert.Equal("基础中文", LOC.Get("TEST_KEY"));
        Assert.Equal("ONLY_PROJECT", LOC.Get("ONLY_PROJECT"));
        Assert.Equal("Only Base EN", LOC.Get("ONLY_BASE_EN"));

        LocalizedAssets.OnProjectChanged();
        Assert.Equal("基础中文", LOC.Get("TEST_KEY"));

        UseLanguage("English");
        Assert.Equal("Base English", LOC.Get("TEST_KEY"));
        Assert.Equal("ONLY_PROJECT", LOC.Get("ONLY_PROJECT"));
    }

    [Fact]
    public void AnnotationLanguageRegistrations_IncludeChinese_AndGparamHasSettingsDropdown()
    {
        foreach (var relative in new[] { "PARAM/Annotation Languages.json", "GPARAM/Annotation Languages.json" })
        {
            using var doc = JsonDocument.Parse(File.ReadAllText(Path.Combine(TestPaths.AssetsFolder, relative)));
            var chinese = doc.RootElement.GetProperty("Languages").EnumerateArray()
                .FirstOrDefault(e => e.GetProperty("Name").GetString() == "Chinese");
            Assert.True(chinese.ValueKind == JsonValueKind.Object, $"Chinese is not registered in {relative}");
            Assert.Equal("Chinese", chinese.GetProperty("Folder").GetString());
            Assert.False(string.IsNullOrEmpty(chinese.GetProperty("Key").GetString()));
        }

        var gparamLanguage = JsonSerializer.Deserialize<GparamAnnotationLanguageEntry>(
            "{\"Key\":\"SYS_Language_Chinese\",\"Name\":\"Chinese\",\"Folder\":\"Chinese\"}");
        Assert.Equal("SYS_Language_Chinese", gparamLanguage!.Key);

        var gparamPrefs = new PreferencesMenu().SetupPrefList(GparamEditorPrefs.GetPrefType());
        Assert.Contains(gparamPrefs, p => p.Title == "PREF_GparamEditor_Annotation_Language");

        foreach (var language in new[] { "English", "Chinese" })
        {
            var path = Path.Combine(TestPaths.AssetsFolder, "Localization", language, "Preferences-Gparam-Editor.json");
            using var doc = JsonDocument.Parse(File.ReadAllText(path));
            var keys = doc.RootElement.GetProperty("Entries").EnumerateArray()
                .Select(e => e.GetProperty("Key").GetString()).ToList();
            Assert.Contains("PREF_GparamEditor_Annotation_Language", keys);
            Assert.Contains("PREF_GparamEditor_Annotation_Language_TT", keys);
        }
    }

    [Fact]
    public void RowImportLanguages_Er_RegistersChineseMatchingPackFolder()
    {
        var path = Path.Combine(TestPaths.AssetsFolder, "PARAM", "ER", "Row Import Languages.json");
        using var doc = JsonDocument.Parse(File.ReadAllText(path));
        var chinese = doc.RootElement.GetProperty("Options").EnumerateArray()
            .FirstOrDefault(e => e.GetProperty("Name").GetString() == "Chinese");
        Assert.True(chinese.ValueKind == JsonValueKind.Object);
        Assert.Equal("Chinese", chinese.GetProperty("Folder").GetString());
        Assert.Equal("PARAM_Language_SimplifiedChinese", chinese.GetProperty("Key").GetString());
        Assert.True(Directory.Exists(Path.Combine(TestPaths.AssetsFolder, "PARAM", "ER", "Param Row Names", "Chinese")));
    }

    [Fact]
    public void BundledChineseLocalization_CoversEveryEnglishKey()
    {
        var enDir = Path.Combine(TestPaths.AssetsFolder, "Localization", "English");
        var zhDir = Path.Combine(TestPaths.AssetsFolder, "Localization", "Chinese");

        foreach (var enPath in Directory.EnumerateFiles(enDir, "*.json").OrderBy(e => e))
        {
            var zhPath = Path.Combine(zhDir, Path.GetFileName(enPath));
            Assert.True(File.Exists(zhPath), $"Missing Chinese localization file: {Path.GetFileName(enPath)}");

            using var enDoc = JsonDocument.Parse(File.ReadAllText(enPath));
            using var zhDoc = JsonDocument.Parse(File.ReadAllText(zhPath));

            var enKeys = enDoc.RootElement.GetProperty("Entries").EnumerateArray()
                .Select(e => e.GetProperty("Key").GetString()!).ToHashSet();
            var zhKeys = zhDoc.RootElement.GetProperty("Entries").EnumerateArray()
                .Select(e => e.GetProperty("Key").GetString()!).ToHashSet();

            Assert.Empty(enKeys.Except(zhKeys).OrderBy(e => e));
        }

        foreach (var language in new[] { "English", "Chinese" })
        {
            var path = Path.Combine(TestPaths.AssetsFolder, "Localization", language, "Project-Setup.json");
            using var doc = JsonDocument.Parse(File.ReadAllText(path));
            var keys = doc.RootElement.GetProperty("Entries").EnumerateArray()
                .Select(e => e.GetProperty("Key").GetString()).ToList();
            Assert.Contains("PROJECT_Setup_Progress_Title", keys);
        }
    }
}
