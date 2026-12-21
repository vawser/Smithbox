using Andre.IO.VFS;
using Havok.Shared;
using SoulsFormats;
using StudioCore.Application;
using StudioCore.Editors.BehaviorEditor;
using StudioCore.Editors.CutsceneEditor;
using StudioCore.Editors.HavokEditor;
using StudioCore.Editors.ModelEditor;
using Xunit.Abstractions;

namespace SmithboxTests.GameData;

/// <summary>
/// Background saves of the Model, Havok, Cutscene and Behavior (AC6) editors, on a game's own files and a temporary
/// project folder: every changed file of a binder reaches the project, what is changed during the save stays unsaved,
/// and the next save writes that too.
/// </summary>
[Trait("Category", "GameData")]
public class ModelAndHavokSaveTests(ITestOutputHelper output)
{
    private void Run(string game, ProjectType type, Action<ProjectEntry, VirtualFileSystem, VirtualFileSystem> check)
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
                    ProjectType = type,
                    ProjectPath = projectFolder
                }
            };
            project.VFS = new ProjectVFS(project) { FS = fs, ProjectFS = projectFs, VanillaFS = vanilla };

            check(project, projectFs, vanilla);
        }
        finally
        {
            Directory.Delete(projectFolder, true);
        }
    }

    private static FileDictionaryEntry EntryOf(string path) => new()
    {
        Path = path,
        Filename = Path.GetFileName(path).Split('.')[0],
        Extension = Path.GetFileName(path).Split('.')[1]
    };

    private static BND4 Read(VirtualFileSystem fs, string path) => BND4.Read(fs.ReadFile(path)!.Value.ToArray());

    [GameDataTheory]
    [InlineData("SDT", ProjectType.SDT)]
    [InlineData("DS3", ProjectType.DS3)]
    public void Models_OfOneBinder_AreAllWritten(string game, ProjectType type) => Run(game, type, (project, projectFs, vanilla) =>
    {
        static bool IsFlver(BinderFile f) => f.Name.EndsWith(".flver", StringComparison.OrdinalIgnoreCase);

        var path = GameDataSource.Find(vanilla, "obj", @".*\.objbnd\.dcx$").Select(p => "/" + p.TrimStart('/'))
            .First(p => Read(vanilla, p).Files.Count(IsFlver) >= 2);
        output.WriteLine(path);

        var entry = EntryOf(path);
        var bank = new ModelBank("Primary", project, project.VFS.FS);
        var container = new ModelContainerWrapper(project, entry, project.VFS.FS);
        bank.Models.Add(entry, container);
        container.PopulateModelList();

        var models = container.Models.Take(2).ToList();

        void Edit(ModelWrapper model, float value)
        {
            model.LoadForEdit();
            model.FLVER.Nodes[0].Translation = new System.Numerics.Vector3(value, 0, 0);
            model.IsDirty = true;
        }

        float Written(ModelWrapper model) => FLVER2.Read(Read(projectFs, path).Files
            .First(f => IsFlver(f) && Path.GetFileNameWithoutExtension(f.Name.Replace('\\', '/')).Equals(model.Name, StringComparison.OrdinalIgnoreCase))
            .Bytes).Nodes[0].Translation.X;

        Edit(models[0], 1);
        Edit(models[1], 2);
        bank.SaveAllModels();

        // During the save, on the UI thread as in the app. Set directly: LoadForEdit would wait for the save.
        models[1].FLVER.Nodes[0].Translation = new System.Numerics.Vector3(3, 0, 0);
        models[1].IsDirty = true;
        bank.Saves.Finish();

        Assert.Equal(1, Written(models[0]));
        Assert.Equal(2, Written(models[1]));
        Assert.False(models[0].IsDirty);
        Assert.True(models[1].IsDirty);

        // One model of the binder: the other keeps what the project has
        bank.SaveModels([models[1]], wait: true);
        Assert.Equal(1, Written(models[0]));
        Assert.Equal(3, Written(models[1]));
        Assert.False(container.IsDirty());

        // Everything else is still the game's
        var original = Read(vanilla, path);
        var written = Read(projectFs, path);
        Assert.Equal(original.Files.Select(f => f.Name), written.Files.Select(f => f.Name));
        Assert.All(original.Files.Zip(written.Files).Where(x => !IsFlver(x.First)),
            x => Assert.True(x.First.Bytes.Span.SequenceEqual(x.Second.Bytes.Span), x.First.Name));
    });

    [GameDataTheory]
    [InlineData("ER", ProjectType.ER)]
    [InlineData("SDT", ProjectType.SDT)]
    [InlineData("DS3", ProjectType.DS3)]
    public void Cutscene_EditsAndRename_AroundASave(string game, ProjectType type) => Run(game, type, (project, projectFs, vanilla) =>
    {
        var path = new[] { "cutscene", "remo" }.SelectMany(d => GameDataSource.Find(vanilla, d, @".*\.(cutscenebnd|remobnd)\.dcx$"))
            .Select(p => "/" + p.TrimStart('/')).Take(20)
            // A small one: the largest take ten seconds to compress, and this writes it five times
            .Select(p => (Path: p, vanilla.ReadFile(p)!.Value.Length)).OrderBy(x => x.Length)
            .First(x => Read(vanilla, x.Path).Files.Any(f => f.Name.EndsWith(".hkx", StringComparison.OrdinalIgnoreCase))).Path;
        output.WriteLine(path);

        var data = new CutsceneData(project);
        var file = new CutsceneFile(EntryOf(path));
        data.Files.Add(file);
        Assert.True(file.Load(project), file.LoadError);
        Assert.False(file.IsDirty);

        static bool Is(BinderFile f, string extension) => f.Name.EndsWith(extension, StringComparison.OrdinalIgnoreCase);
        float Framerate(string p) => MQB.Read(Read(projectFs, p).Files.First(f => Is(f, ".mqb")).Bytes).Framerate;
        CutsceneEditAction Edit(float value)
        {
            var edit = CutsceneEditAction.Set(file, () => file.Mqb!.Framerate, v => file.Mqb!.Framerate = v, value);
            edit.Execute();
            return edit;
        }

        var hkt = file.Mqb!.Resources.First(r => file.GetHavokFile(r) != null);
        var original = file.GetHavokFile(hkt)!;
        byte[] Changed(byte last) => [.. original[..^1], last];
        bool HasHavok(byte last) => Read(projectFs, path).Files.Any(f => Is(f, ".hkx")
            && (DCX.Is(f.Bytes) ? DCX.Decompress(f.Bytes) : f.Bytes).Span.SequenceEqual(Changed(last)));

        var first = (byte)(original[^1] + 1);
        var second = (byte)(original[^1] + 2);

        // Edits before and during a save
        file.SetHavokFile(hkt, Changed(first));
        Edit(11);
        data.SaveFiles([file]);
        file.SetHavokFile(hkt, Changed(second));
        var during = Edit(12);
        data.Saves.Finish();

        Assert.Equal(11, Framerate(path));
        Assert.True(HasHavok(first));
        Assert.True(file.IsDirty);

        data.SaveFiles([file], wait: true);
        Assert.Equal(12, Framerate(path));
        Assert.True(HasHavok(second));
        Assert.False(file.IsDirty);

        // Nothing else of the binder changed
        var written = Read(projectFs, path);
        var game1 = Read(vanilla, path);
        Assert.Equal(game1.Files.Select(f => f.Name).Order(), written.Files.Select(f => f.Name).Order());

        // Undoing what was saved is a change to the saved file
        during.Undo();
        Assert.True(file.IsDirty);
        during.Execute();

        // Renamed while its old file is written: a new file, with the old one written as it was
        data.SaveFiles([file]);
        var newName = data.SuggestName(file);
        var rename = CutsceneFileOps.Rename(data, file, newName);
        Assert.NotNull(rename);
        rename!.Execute();
        Assert.True(file.IsNew);
        Edit(13);
        data.SaveFiles([file], wait: true);

        Assert.Equal(12, Framerate(path));
        Assert.Equal(13, Framerate(file.Entry.Path));
        Assert.False(file.IsNew);
        Assert.False(file.IsDirty);
    });

    [GameDataTheory]
    [InlineData("AC6", ProjectType.AC6)]
    public void Bhv_EditDuringASave_IsKeptForTheNextOne(string game, ProjectType type) => Run(game, type, (project, projectFs, vanilla) =>
    {
        var path = "/" + GameDataSource.Find(vanilla, "chr", @".*\.behbnd\.dcx$")
            .First(p => Read(vanilla, p).Files.Count(f => f.Name.EndsWith(".bhv", StringComparison.OrdinalIgnoreCase)) >= 2).TrimStart('/');
        output.WriteLine(path);

        var bank = new BhvBank(project, project.VFS.FS);
        var binder = new BhvBinderWrapper(project, EntryOf(path), project.VFS.FS);
        Assert.True(binder.Load().Result);
        bank.Binders.Add(binder);

        var file = binder.Files[0];
        void Edit()
        {
            file.BHV.States[0].ID++;
            file.MarkChanged();
        }

        byte[] Written(BhvFileWrapper f) => Read(projectFs, path).Files.First(e => e.Name == f.Key).Bytes.ToArray();

        var before = file.BHV.Write();
        file.MarkChanged();
        bank.SaveAllDirty();
        Edit();
        bank.Saves.Finish();

        Assert.Equal(before, Written(file));
        Assert.True(file.IsDirty);

        bank.SaveAllDirty(wait: true);
        Assert.Equal(file.BHV.Write(), Written(file));
        Assert.Empty(bank.GetDirtyFiles());

        // An undo after the save, then another edit, is still unsaved
        file.MarkUndone();
        file.MarkChanged();
        Assert.True(file.IsDirty);

        var original = Read(vanilla, path);
        var written = Read(projectFs, path);
        Assert.All(original.Files.Zip(written.Files).Where(x => x.First.Name != file.Key),
            x => Assert.True(x.First.Name == x.Second.Name && x.First.Bytes.Span.SequenceEqual(x.Second.Bytes.Span), x.First.Name));
    });

    [GameDataTheory]
    [InlineData("SDT", ProjectType.SDT)]
    [InlineData("DS3", ProjectType.DS3)]
    public void Havok_EditsAndFileActions_DuringASave(string game, ProjectType type) => Run(game, type, (project, projectFs, vanilla) =>
    {
        var path = "/" + GameDataSource.Find(vanilla, "chr", @".*c[1-9]\d{3}\.behbnd\.dcx$").First().TrimStart('/');
        output.WriteLine(path);

        var entry = EntryOf(path);
        var bank = new HavokBank(project);
        bank.PopulateBehaviorBank(entry);
        bank.PopulateCharacterBank(entry);

        var category = HavokCategoryMode.Behavior;
        var files = bank.GetBank(category)[entry];
        var names = files.Keys.Where(k => k.EndsWith(".hkx", StringComparison.OrdinalIgnoreCase)).Take(3).ToList();
        Assert.True(names.Count >= 2);

        foreach (var name in names)
        {
            bank.LoadBehaviorFile(entry, name);
            Assert.True(files[name].IsLoaded(), name);
        }

        var finished = new List<bool>();
        List<string> Written() => Read(projectFs, path).Files.Select(f => f.Name).ToList();
        var all = Read(vanilla, path).Files.Select(f => f.Name).ToList();

        // An edited file, read from the stored binder
        files[names[0]].IsDirty = true;
        bank.SaveAllHavokFiles(finished.Add);
        files[names[1]].IsDirty = true;
        bank.Saves.Finish();

        Assert.Equal([true], finished);
        Assert.Equal(all, Written());
        Assert.False(files[names[0]].IsDirty);
        Assert.True(files[names[1]].IsDirty);

        // A file action while the binder is being written: not in that write, still to be saved, and then written
        bank.SaveAllHavokFiles(finished.Add);
        var delete = bank.DeleteHavokFile(new HavokFileView.FileAction
        {
            BankDict = bank.GetBank(category),
            BinderEntry = entry,
            MultipleFilePaths = [names[^1]]
        });
        delete.Execute();
        bank.Saves.Finish();

        Assert.Equal(all, Written());
        Assert.True(bank.HasStagedChanges(entry));

        // The same from the working binder: its undo during the write is the next save's
        bank.SaveAllHavokFiles(finished.Add);
        delete.Undo();
        bank.Saves.Finish();

        Assert.Equal(all.Where(n => n != names[^1]), Written());
        Assert.True(bank.HasStagedChanges(entry));

        bank.SaveAllHavokFiles(finished.Add);
        bank.Saves.Finish();

        Assert.Equal(all, Written());
        Assert.False(bank.HasStagedChanges(entry));
        Assert.Empty(bank.GetDirtyFiles());
        Assert.Equal([true, true, true, true], finished);

        // Nothing left to write
        bank.SaveAllHavokFiles(finished.Add);
        Assert.False(finished[^1]);

        // Files nobody edited are still the game's
        var original = Read(vanilla, path);
        var written = Read(projectFs, path);
        Assert.All(original.Files.Zip(written.Files).Where(x => !names.Contains(x.First.Name)),
            x => Assert.True(x.First.Bytes.Span.SequenceEqual(x.Second.Bytes.Span), x.First.Name));
    });
}
