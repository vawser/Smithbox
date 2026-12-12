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
}
