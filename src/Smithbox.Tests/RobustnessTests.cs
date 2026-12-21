using Andre.IO.VFS;
using StudioCore.Editors.Common;
using StudioCore.Editors.ParamEditor;
using System.Text.RegularExpressions;

namespace SmithboxTests;

/// <summary>
///     Pins the fixes from the code quality review (Claude/Documentation/Code Quality Review.md), so they aren't
///     undone by later changes: a failing undo step, a half-run compound action, unsafe file names, runaway search
///     regexes and half-written files.
/// </summary>
public class RobustnessTests
{
    private sealed class Step(string name)
    {
        public string Name { get; } = name;
        public bool FailUndo, FailRedo, FailExecute;
    }

    private static UndoStack<Step> Stack(List<string> log) => new(
        s => { if (s.FailExecute) throw new InvalidOperationException("do"); log.Add($"do {s.Name}"); return ActionEvent.NoEvent; },
        s => { if (s.FailUndo) throw new InvalidOperationException("undo"); log.Add($"undo {s.Name}"); return ActionEvent.NoEvent; },
        s => { if (s.FailRedo) throw new InvalidOperationException("redo"); log.Add($"redo {s.Name}"); return ActionEvent.NoEvent; });

    // §6.1: a throwing undo used to be popped first, so it was lost from both stacks
    [Fact]
    public void FailingUndo_StaysOnTheUndoStack_AndCanBeRetried()
    {
        var log = new List<string>();
        var stack = Stack(log);
        var step = new Step("a");
        stack.Execute(step);

        step.FailUndo = true;
        Assert.Throws<InvalidOperationException>(() => stack.Undo());
        Assert.Equal(1, stack.UndoCount);
        Assert.Equal(0, stack.RedoCount);

        step.FailUndo = false;
        Assert.True(stack.Undo());
        Assert.Equal(["do a", "undo a"], log);
        Assert.Equal(1, stack.RedoCount);
    }

    [Fact]
    public void FailingRedo_StaysOnTheRedoStack()
    {
        var stack = Stack(new());
        var step = new Step("a");
        stack.Execute(step);
        stack.Undo();

        step.FailRedo = true;
        Assert.Throws<InvalidOperationException>(() => stack.Redo());
        Assert.Equal(0, stack.UndoCount);
        Assert.Equal(1, stack.RedoCount);
    }

    // A failed step isn't recorded, but is still announced so caches built from the data are rebuilt
    [Fact]
    public void FailingExecute_IsNotRecorded_ButIsAnnounced()
    {
        var stack = Stack(new());
        var announced = 0;
        stack.ActionPerformed += () => announced++;

        Assert.Throws<InvalidOperationException>(() => stack.Execute(new Step("a") { FailExecute = true }));
        Assert.Equal(0, stack.UndoCount);
        Assert.Equal(1, announced);
    }

    private sealed class Child(List<string> log, string name, bool failExecute = false, bool failUndo = false) : EditorAction
    {
        public override ActionEvent Execute()
        {
            if (failExecute) throw new InvalidOperationException(name);
            log.Add($"do {name}");
            return ActionEvent.NoEvent;
        }

        public override ActionEvent Undo()
        {
            if (failUndo) throw new InvalidOperationException(name);
            log.Add($"undo {name}");
            return ActionEvent.NoEvent;
        }
    }

    [Fact]
    public void CompoundAction_FailingChild_UndoesTheChildrenAlreadyRun()
    {
        var log = new List<string>();
        var compound = new CompoundAction([new Child(log, "a"), new Child(log, "b"), new Child(log, "c", failExecute: true)]);

        Assert.Throws<InvalidOperationException>(() => compound.Execute());
        Assert.Equal(["do a", "do b", "undo b", "undo a"], log);
    }

    [Fact]
    public void CompoundAction_FailingUndo_RedoesTheChildrenAlreadyUndone()
    {
        var log = new List<string>();
        var compound = new CompoundAction([new Child(log, "a", failUndo: true), new Child(log, "b"), new Child(log, "c")]);
        compound.Execute();
        log.Clear();

        Assert.Throws<InvalidOperationException>(() => compound.Undo());
        Assert.Equal(["undo c", "undo b", "do b", "do c"], log);
    }

    // §6.3: names typed by the user become file names in the project folder
    [Theory]
    [InlineData("Weapons", true)]
    [InlineData("武器 グループ", true)]
    [InlineData("v1.2 test", true)]
    [InlineData("", false)]
    [InlineData(" ", false)]
    [InlineData(".", false)]
    [InlineData("..", false)]
    [InlineData(@"..\x", false)]
    [InlineData("../x", false)]
    [InlineData(@"C:\x", false)]
    [InlineData("a:b", false)]
    [InlineData("a*b", false)]
    [InlineData("name.", false)]
    [InlineData("name ", false)]
    [InlineData("CON", false)]
    [InlineData("com1", false)]
    [InlineData("nul.txt", false)]
    public void IsSafeFileName_RejectsPathsAndReservedNames(string name, bool expected)
    {
        Assert.Equal(expected, FilePathUtils.IsSafeFileName(name));
    }

    // §6.4: a backtracking pattern typed into a search bar used to freeze the UI thread
    [Fact]
    public void SearchRegex_TimesOutOnCatastrophicBacktracking()
    {
        var rx = SearchRegex.Create("^(a+)+$");
        var input = new string('a', 40) + "!";

        Assert.Throws<RegexMatchTimeoutException>(() => rx.IsMatch(input));
    }

    [Fact]
    public void SearchRegex_MatchesNormally()
    {
        Assert.Matches(SearchRegex.Create("^sword", RegexOptions.IgnoreCase), "Sword of Night");
    }

    // Q2: files are written to a temp file and moved over, so a failed write never leaves a half-written file
    [Fact]
    public void RealFileSystem_WriteFile_ReplacesTheFileAndLeavesNoTemp()
    {
        var dir = Path.Combine(Path.GetTempPath(), "SmithboxTests_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(dir);

        try
        {
            var fs = new RealVirtualFileSystem(dir, false);
            fs.WriteFile("data.bin", [1, 2, 3, 4]);
            fs.WriteFile("data.bin", [9]);

            Assert.Equal([(byte)9], File.ReadAllBytes(Path.Combine(dir, "data.bin")));
            Assert.Equal(["data.bin"], Directory.GetFiles(dir).Select(Path.GetFileName));
        }
        finally
        {
            Directory.Delete(dir, true);
        }
    }

    // A first save used to create an empty file before writing: when the write failed it stayed, and overrode the
    // game's copy
    [Fact]
    public void RealFileSystem_FailedFirstWrite_LeavesNoEmptyFile()
    {
        InTempFolder(dir =>
        {
            var fs = new RealVirtualFileSystem(dir, false);

            // Makes the write itself fail
            using (new FileStream(Path.Combine(dir, "data.bin.tmp"), FileMode.Create, FileAccess.ReadWrite, FileShare.None))
                Assert.ThrowsAny<IOException>(() => fs.WriteFile("data.bin", [1, 2, 3]));

            Assert.False(File.Exists(Path.Combine(dir, "data.bin")));

            fs.WriteFile("new/folder/data.bin", [1, 2, 3]);
            Assert.Equal([(byte)1, 2, 3], File.ReadAllBytes(Path.Combine(dir, "new", "folder", "data.bin")));
        });
    }

    // Crash recovery: every write goes to the other folder, and reads see it over the project's files
    [Fact]
    public void RealFileSystem_RedirectedWrites_LeaveTheRootUntouched()
    {
        InTempFolder(dir =>
        {
            var root = Path.Combine(dir, "mod");
            var recovery = Path.Combine(root, ".recovery", "now");
            Directory.CreateDirectory(Path.Combine(root, "map"));
            Directory.CreateDirectory(recovery);
            File.WriteAllBytes(Path.Combine(root, "map", "a.bin"), [1]);
            File.WriteAllBytes(Path.Combine(root, "map", "b.bin"), [2]);

            var fs = new RealVirtualFileSystem(root, false);
            // Kept by the editors' banks from before the redirect
            var compound = new CompundVirtualFileSystem([fs]);

            fs.RedirectWrites(recovery);

            Assert.Equal([(byte)1], fs.ReadFile("map/a.bin")!.Value.ToArray());

            fs.WriteFile("map/a.bin", [9]);
            Assert.Equal([(byte)9], fs.ReadFile("map/a.bin")!.Value.ToArray());
            Assert.Equal([(byte)9], compound.ReadFile("/map/a.bin")!.Value.ToArray());

            // As WriteWithBackup does: temp file, backup of the old one, move over it
            fs.WriteFile("map/b.bin.temp", [8]);
            fs.Copy("map/b.bin", "map/b.bin.prev");
            fs.Move("map/b.bin.temp", "map/b.bin");
            Assert.Equal([(byte)8], fs.ReadFile("map/b.bin")!.Value.ToArray());

            // Deleting, or moving away, a file the mod has
            fs.Delete("map/a.bin");
            fs.Delete("other/none.bin");
            fs.Move("map/a.bin", ".backup/a.bin");

            Assert.Equal([(byte)1], File.ReadAllBytes(Path.Combine(root, "map", "a.bin")));
            Assert.Equal([(byte)2], File.ReadAllBytes(Path.Combine(root, "map", "b.bin")));
            Assert.Equal(["a.bin", "b.bin"], Directory.GetFiles(Path.Combine(root, "map")).Select(Path.GetFileName).Order());
            Assert.Equal([(byte)8], File.ReadAllBytes(Path.Combine(recovery, "map", "b.bin")));
            Assert.Equal([(byte)2], File.ReadAllBytes(Path.Combine(recovery, "map", "b.bin.prev")));
            Assert.Equal([(byte)1], File.ReadAllBytes(Path.Combine(recovery, ".backup", "a.bin")));
        });
    }

    // An edit made while a background save runs used to be cleared with the rest, and lost on exit
    [Fact]
    public void EditState_EditDuringSave_StaysUnsaved()
    {
        var state = new EditState();
        state.Set(true);

        var version = state.BeginSave();
        state.Set(true);

        Assert.False(state.ClearIfUnchanged(version));
        Assert.True(state.IsDirty);

        Assert.True(state.ClearIfUnchanged(state.BeginSave()));
        Assert.False(state.IsDirty);
    }

    // The threads used to catch their own cancellation and loop, logging an error each time
    [Fact]
    public async Task JobScheduler_Dispose_EndsItsThreads()
    {
        TestLogging.Init();

        using var ended = new CountdownEvent(2);
        var scheduler = new StudioCore.Utilities.QueuedTaskScheduler(2, "Test", threadFinally: () => ended.Signal());

        // A failing task doesn't end them
        var failing = Task.Factory.StartNew(() => throw new InvalidOperationException("job"), CancellationToken.None, TaskCreationOptions.None, scheduler);
        await Assert.ThrowsAsync<InvalidOperationException>(() => failing);
        Assert.Equal(5, await Task.Factory.StartNew(() => 5, CancellationToken.None, TaskCreationOptions.None, scheduler));
        Assert.Equal(2, ended.CurrentCount);

        scheduler.Dispose();

        Assert.True(ended.Wait(5000), "The scheduler's threads were still running after Dispose");
    }

    private static void InTempFolder(Action<string> test)
    {
        var dir = Path.Combine(Path.GetTempPath(), "SmithboxTests_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(dir);

        try
        {
            test(dir);
        }
        finally
        {
            Directory.Delete(dir, true);
        }
    }

    // A binder's header indexes its data file: when the data can't be replaced, the old header has to stay too
    [Fact]
    public void RealFileSystem_WritePair_FailedSecond_PutsTheFirstBack()
    {
        InTempFolder(dir =>
        {
            var fs = new RealVirtualFileSystem(dir, false);
            var bhd = Path.Combine(dir, "map", "a.bhd");
            var bdt = Path.Combine(dir, "map", "a.bdt");

            fs.WritePair("map/a.bhd", [1], "map/a.bdt", [2]);
            fs.WritePair("map/a.bhd", [3], "map/a.bdt", [4]);
            Assert.Equal([(byte)3], File.ReadAllBytes(bhd));
            Assert.Equal([(byte)4], File.ReadAllBytes(bdt));

            // Open elsewhere, so it can't be replaced
            using (new FileStream(bdt, FileMode.Open, FileAccess.Read, FileShare.Read))
                Assert.ThrowsAny<Exception>(() => fs.WritePair("map/a.bhd", [5], "map/a.bdt", [6]));

            Assert.Equal([(byte)3], File.ReadAllBytes(bhd));
            Assert.Equal([(byte)4], File.ReadAllBytes(bdt));

            // With no header before, none is left
            File.Delete(bhd);
            using (new FileStream(bdt, FileMode.Open, FileAccess.Read, FileShare.Read))
                Assert.ThrowsAny<Exception>(() => fs.WritePair("map/a.bhd", [5], "map/a.bdt", [6]));
            Assert.Equal(["a.bdt"], Directory.GetFiles(Path.Combine(dir, "map")).Select(Path.GetFileName));

            // Follows the crash recovery folder
            var recovery = Path.Combine(dir, "recovery");
            Directory.CreateDirectory(recovery);
            fs.RedirectWrites(recovery);
            fs.WritePair("map/a.bhd", [7], "map/a.bdt", [8]);
            Assert.Equal([(byte)4], File.ReadAllBytes(bdt));
            Assert.Equal(["a.bdt", "a.bhd"], Directory.GetFiles(Path.Combine(recovery, "map")).Select(Path.GetFileName).Order());
        });
    }

    // The bytes are written on a worker, and an edit made meanwhile stays unsaved
    [Fact]
    public void BackgroundSave_EditWhileWriting_StaysUnsaved()
    {
        var saves = new BackgroundSave();
        var edited = new EditState();
        var untouched = new EditState();
        edited.Set(true);
        untouched.Set(true);

        using var written = new ManualResetEventSlim();
        var writeThread = 0;
        var finished = false;

        SaveJob Job(EditState state)
        {
            var version = state.BeginSave();
            return new SaveJob(() => { writeThread = Environment.CurrentManagedThreadId; written.Wait(5000); }, e =>
            {
                Assert.Null(e);
                state.ClearIfUnchanged(version);
            });
        }

        saves.Start([Job(edited), Job(untouched)], () => finished = true);

        Assert.True(saves.IsWriting);
        saves.Poll();
        Assert.False(finished);

        edited.Set(true);
        written.Set();
        saves.Finish();

        Assert.False(saves.IsWriting);
        Assert.True(finished);
        Assert.True(edited.IsDirty);
        Assert.False(untouched.IsDirty);
        Assert.NotEqual(Environment.CurrentManagedThreadId, writeThread);
    }

    // A failed file is reported to its own job, and a newer save is written after the running one
    [Fact]
    public void BackgroundSave_FailureAndOverlap()
    {
        TestLogging.Init();
        var saves = new BackgroundSave();
        var log = new List<string>();

        saves.Start([
            new SaveJob(() => throw new IOException("full"), e => log.Add($"a {e?.Message}")),
            new SaveJob(() => Thread.Sleep(50), e => { log.Add($"b {e == null}"); throw new InvalidOperationException("callback"); }),
            new SaveJob(() => { }, e => log.Add($"c {e == null}"))]);
        saves.Start([new SaveJob(() => { lock (log) log.Add("write d"); }, e => log.Add($"d {e == null}"))]);
        saves.Finish();

        Assert.Equal(["a full", "b True", "c True", "write d", "d True"], log);
    }


    // Undoing to the saved state is clean, but another edit after an undo isn't the saved one
    [Fact]
    public void UndoEditState_TellsStatesApart()
    {
        var edits = new UndoEditState();
        edits.MarkChanged();
        Assert.True(edits.IsDirty);
        edits.MarkUndone();
        Assert.False(edits.IsDirty);

        edits.MarkChanged();
        edits.MarkSaved();
        edits.MarkUndone();
        Assert.True(edits.IsDirty);
        edits.MarkChanged();
        Assert.True(edits.IsDirty);

        // Edited while a save writes: unsaved, until undone to what was written
        var state = edits.BeginSave();
        edits.MarkChanged();
        edits.EndSave(state);
        Assert.True(edits.IsDirty);
        edits.MarkUndone();
        Assert.False(edits.IsDirty);

        // Saved with no edit, and undone past the state it was loaded in
        edits.MarkUnsaved();
        Assert.True(edits.IsDirty);
        edits.EndSave(edits.BeginSave());
        Assert.False(edits.IsDirty);
        var loaded = new UndoEditState();
        loaded.MarkUndone();
        Assert.True(loaded.IsDirty);
    }


    // Anything that asks for a file a save is about to write gets the new one, also when the project had none yet,
    // and the files of one save don't wait for each other
    [Fact]
    public async Task BackgroundSave_OthersWaitForItsFiles()
    {
        var folder = Path.Combine(Path.GetTempPath(), "SmithboxPending_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(folder);

        try
        {
            var fs = new RealVirtualFileSystem(folder, false);
            fs.WriteFile("/a.bin", new byte[] { 1 });

            using var go = new ManualResetEventSlim();
            var saves = new BackgroundSave();

            SaveJob Job(string path, byte value, string other) => new(() =>
            {
                go.Wait(5000);
                fs.FileExists(other);
                fs.WriteFile(path, new[] { value });
            }, Assert.Null) { Files = (fs, [path]) };

            saves.Start([Job("/a.bin", 2, "/new.bin"), Job("/new.bin", 3, "/a.bin")]);

            var changed = Task.Run(() => fs.ReadFile("/a.bin")!.Value.ToArray());
            var added = Task.Run(() => fs.FileExists("/new.bin") ? fs.ReadFile("/new.bin")!.Value.ToArray() : null);
            await Task.Delay(50);
            Assert.False(changed.IsCompleted);
            Assert.False(added.IsCompleted);

            go.Set();
            Assert.Equal(new byte[] { 2 }, await changed.WaitAsync(TimeSpan.FromSeconds(5)));
            Assert.Equal(new byte[] { 3 }, await added.WaitAsync(TimeSpan.FromSeconds(5)));
            saves.Finish();

            // Two jobs for one file, or a file named twice, don't wait for themselves
            saves.Start([
                new SaveJob(() => fs.WriteFile("/a.bin", new byte[] { 8 }), Assert.Null) { Files = (fs, ["/a.bin", "a.bin"]) },
                new SaveJob(() => fs.WriteFile("/a.bin", new byte[] { 2 }), Assert.Null) { Files = (fs, ["/A.bin"]) }
            ]);
            saves.Finish();

            // A failed write lets go of its file too
            saves.Start([new SaveJob(() => throw new IOException("full"), _ => { }) { Files = (fs, ["/a.bin"]) }]);
            saves.Finish();
            Assert.Equal(new byte[] { 2 }, fs.ReadFile("/a.bin")!.Value.ToArray());
        }
        finally
        {
            Directory.Delete(folder, true);
        }
    }
}
