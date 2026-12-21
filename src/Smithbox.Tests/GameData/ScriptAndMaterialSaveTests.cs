using Andre.IO.VFS;
using SoulsFormats;
using StudioCore.Application;
using StudioCore.Editors.Common;
using StudioCore.Editors.EmevdEditor;
using StudioCore.Editors.EsdEditor;
using StudioCore.Editors.LuaEditor;
using StudioCore.Editors.MaterialEditor;
using Xunit.Abstractions;

namespace SmithboxTests.GameData;

/// <summary>
/// Background saves of the Lua, ESD, EMEVD and Material editors, on a game's own files and a temporary project folder:
/// the project gets what the file held when the save began, an edit made during it stays unsaved, and the next save
/// writes that one too.
/// </summary>
[Trait("Category", "GameData")]
public class ScriptAndMaterialSaveTests(ITestOutputHelper output)
{
    [GameDataTheory]
    [InlineData("SDT")]
    [InlineData("DS3")]
    public async Task EditDuringASave_IsKeptForTheNextOne(string game)
    {
        var folder = GameDataSource.FolderOf(game);
        if (folder == null)
        {
            output.WriteLine($"No folder for {game} in the game data file");
            return;
        }

        TestLogging.Init();
        CFG.Current ??= new CFG();

        var vanilla = GameDataSource.FileSystemOf(game, folder);
        var projectFolder = Path.Combine(Path.GetTempPath(), "SmithboxSave_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(projectFolder);

        try
        {
            var projectFs = new RealVirtualFileSystem(projectFolder, false);
            var fs = new CompundVirtualFileSystem([projectFs, vanilla]);
            var project = new ProjectEntry
            {
                Descriptor = new ProjectDescriptor
                {
                    ProjectName = "UnitTestProject",
                    ProjectType = game == "SDT" ? ProjectType.SDT : ProjectType.DS3,
                    ProjectPath = projectFolder
                }
            };
            project.VFS = new ProjectVFS(project) { FS = fs, ProjectFS = projectFs, VanillaFS = vanilla };

            string First(string dir, string regex) => "/" + GameDataSource.Find(vanilla, dir, regex).First().TrimStart('/');
            BND4 Saved(string path) => BND4.Read(projectFs.ReadFile(path)!.Value.ToArray());

            CheckLua(new LuaBank(project, fs), First("script", @".*m\d\d_[^/]*\.luabnd\.dcx$"), Saved);
            CheckEsd(new EsdBank(project, fs), First("script/talk", @".*\.talkesdbnd\.dcx$"), Saved, vanilla);
            CheckEmevd(new EmevdBank(project, fs), First("event", @".*common\.emevd\.dcx$"), projectFs);
            await CheckMaterial(project, fs, First("mtd", @".*\.mtdbnd\.dcx$"), Saved);
        }
        finally
        {
            Directory.Delete(projectFolder, true);
        }
    }

    private static string NameOf(string path) => Path.GetFileName(path).Split('.')[0];

    private static void CheckLua(LuaBank bank, string path, Func<string, BND4> saved)
    {
        var container = new LuaContainer(bank, path, NameOf(path), LuaBinderKind.Map, false);
        bank.Insert(container);
        Assert.True(container.EnsureLoaded(), container.LoadError);

        var script = container.Scripts.First(s => s.SaveProblem() == null);
        string Written() => LuaLexer.ShiftJis.GetString(saved(path).Files
            .First(f => f.Name.EndsWith(script.EntryName, StringComparison.OrdinalIgnoreCase)).Bytes.Span);

        var first = script.Text + "\n-- first";
        script.Commit(first);
        bank.SaveAllDirty();
        script.Commit(first + "\n-- second");
        bank.Saves.Finish();

        Assert.Equal(first, Written());
        Assert.True(container.InProject);
        Assert.True(container.IsDirty);

        // Undoing to what was written is clean
        script.Undo();
        Assert.False(container.IsDirty);
        script.Redo();

        bank.SaveAllDirty(wait: true);
        Assert.Equal(first + "\n-- second", Written());
        Assert.False(container.IsDirty);
    }

    private static void CheckEsd(EsdBank bank, string path, Func<string, BND4> saved, VirtualFileSystem vanilla)
    {
        var container = new EsdContainer(bank, path, NameOf(path), true, EsdScriptKind.Talk, false, null);
        bank.Insert(container);
        Assert.True(container.EnsureLoaded(), container.LoadError);

        var finished = 0;
        container.MarkChanged();
        bank.SaveAllDirty(finished: () => finished++);
        container.MarkUndone();
        container.MarkChanged();
        bank.Saves.Finish();

        Assert.Equal(1, finished);
        Assert.True(container.InProject);
        Assert.True(container.IsDirty);

        // No ESD was changed, so every entry is still the game's
        var original = BND4.Read(vanilla.ReadFile(path)!.Value.ToArray());
        var written = saved(path);
        Assert.Equal(original.Files.Select(f => f.Name), written.Files.Select(f => f.Name));
        Assert.All(original.Files.Zip(written.Files), x => Assert.True(x.First.Bytes.Span.SequenceEqual(x.Second.Bytes.Span), x.First.Name));

        bank.SaveAllDirty(wait: true);
        Assert.False(container.IsDirty);
    }

    private static void CheckEmevd(EmevdBank bank, string path, VirtualFileSystem projectFs)
    {
        var file = new EmevdFileWrapper(bank, path, NameOf(path), false, null);
        bank.Files.Add(file);
        Assert.True(file.EnsureLoaded(), file.LoadError);

        var ev = file.Emevd.Events[0];
        long Written() => EMEVD.Read(projectFs.ReadFile(path)!.Value.ToArray()).Events[0].ID;

        ev.ID = 777001;
        file.MarkChanged();
        bank.SaveAllDirty();
        ev.ID = 777002;
        file.MarkChanged();
        bank.Saves.Finish();

        Assert.Equal(777001, Written());
        Assert.True(file.IsDirty);

        bank.SaveAllDirty(wait: true);
        Assert.Equal(777002, Written());
        Assert.False(file.IsDirty);
    }

    private static async Task CheckMaterial(ProjectEntry project, VirtualFileSystem fs, string path, Func<string, BND4> saved)
    {
        var binder = new MTDWrapper(project, new FileDictionaryEntry { Path = path, Filename = NameOf(path) }, fs);
        Assert.True(await binder.Load());

        var saves = new BackgroundSave();
        var files = binder.GetFiles().Cast<MTDFileWrapper>().Take(2).ToList();
        string Written(MTDFileWrapper f) => MTD.Read(saved(path).Files.First(x => x.Name == f.Key).Bytes).Description;
        void Edit(MTDFileWrapper f, string text)
        {
            f.MTD.Description = text;
            f.MarkChanged();
        }

        var untouched = files[1].MTD.Description;
        Edit(files[0], "first");
        saves.Start([binder.PrepareSave()]);
        Edit(files[1], "second");
        saves.Finish();

        Assert.Equal("first", Written(files[0]));
        Assert.Equal(untouched, Written(files[1]));
        Assert.False(files[0].IsDirty);
        Assert.True(files[1].IsDirty);

        saves.Start([binder.PrepareSave()]);
        saves.Finish();
        Assert.Equal("second", Written(files[1]));
        Assert.False(binder.IsDirty());
    }
}
