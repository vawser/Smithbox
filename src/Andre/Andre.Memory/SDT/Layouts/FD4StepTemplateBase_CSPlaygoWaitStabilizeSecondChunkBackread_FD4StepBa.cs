using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>FD4::FD4StepTemplateBase&lt;NS_SPRJ::CSPlaygoWaitStabilizeSecondChunkBackread,FD4::FD4StepBaseInterface&gt;. Step machine of the wait for the part of the game installed last: a table of steps, the step that runs now and the step asked for next</summary>
[GameClass("FD4::FD4StepTemplateBase<NS_SPRJ::CSPlaygoWaitStabilizeSecondChunkBackread,FD4::FD4StepBaseInterface>", Vtable = 0x2BBFF20, Size = 0xA8)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xA8)]
public unsafe struct FD4StepTemplateBase_CSPlaygoWaitStabilizeSecondChunkBackread_FD4StepBa
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>Table of the steps: 16 bytes per step, the step method and its name</summary>
    [FieldOffset(0x8)]
    [Source("execute 1176940 calls entry CurrentStep of it, rows of 16 bytes, name in the second half")]
    public nint StepTable;

    /// <summary>Components attached to the machine by name; all of them run before every step</summary>
    [FieldOffset(0x10)]
    [Source("execute 1176940 passes it to 25E6A90, which runs them")]
    public FD4ComponentAttachSystemBase AttachedComponents;

    /// <summary>Index of the step that runs now; -1 when the machine has finished</summary>
    [FieldOffset(0x40)]
    [Source("execute 1176940 picks the row of StepTable with it; -1 shows State Finished")]
    public int CurrentStep;

    /// <summary>Index of the step that runs next; -1 to finish</summary>
    [FieldOffset(0x44)]
    [Source("execute 1176940 copies it to CurrentStep before and after the step")]
    public int NextStep;

    /// <summary>True to go on to the next step in the same frame instead of the next one, at most 128 steps a frame</summary>
    [FieldOffset(0x48)]
    [Source("execute 1176940 loops while a step has set it, and reports a burst count over the maximum at 128")]
    public bool RunNextStepNow;

    /// <summary>Allocator used for the debug information of the machine</summary>
    [FieldOffset(0x50)]
    [Source("the function that makes the debug information allocates the run counts from it (1162750 for CSMovieIns)")]
    public nint Allocator;

    /// <summary>True if this machine may keep debug information</summary>
    [FieldOffset(0x58)]
    [Source("execute 1176940 tests it before the counts, the step name and the forced step; nothing is set up while it is 0")]
    public bool IsDebugInfoAllowed;

    /// <summary>True while the step counts, the step name and the forced debug step are in use</summary>
    [FieldOffset(0x59)]
    [Source("execute 1176940 tests it with IsDebugInfoAllowed; set once the debug menu and the run counts are made")]
    public bool IsDebugInfoActive;

    /// <summary>Name of the debug menu entry of the machine; empty without one</summary>
    [FieldOffset(0x60)]
    [Source("gets the name of the debug menu node the machine makes; used to find that node again and take it down (1162750, 1162470 for CSMovieIns)")]
    public DLString DebugMenuPath;

    /// <summary>How many times each step has run, one uint per step; null until the debug information is made</summary>
    [FieldOffset(0x90)]
    [Source("execute 1176940 raises the uint of the step that runs")]
    public nint StepRunCounts;

    /// <summary>Name of the step that runs now, for debugging; only kept up to date while debug information is active</summary>
    [FieldOffset(0x98)]
    [Source("execute 1176940 sets it from StepTable or to State Finished; debug menu text CurrentStepMethod")]
    public nint CurrentStepName;

    /// <summary>True if DebugStep is to replace the step that is about to run, once</summary>
    [FieldOffset(0xA0)]
    [Source("execute 1176940 tests and clears it before using DebugStep")]
    public bool HasDebugStep;

    /// <summary>Step to jump to for debugging</summary>
    [FieldOffset(0xA4)]
    [Source("execute 1176940 copies it to CurrentStep and NextStep when HasDebugStep is set")]
    public int DebugStep;
}
