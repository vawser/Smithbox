using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>FD4::FD4StepTemplateBase&lt;CS::CSPlaygoWaitStabilizeSecondChunkBackread,FD4::FD4StepBaseInterface&gt;. Step machine of the wait for the part of the game installed last: a table of steps, the step that runs now and the step asked for next</summary>
[GameClass("FD4::FD4StepTemplateBase<CS::CSPlaygoWaitStabilizeSecondChunkBackread,FD4::FD4StepBaseInterface>", Vtable = 0x2BE8FA8, Size = 0xA8)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xA8)]
public unsafe struct FD4StepTemplateBase_CSPlaygoWaitStabilizeSecondChunkBackread_FD4StepBa
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>Table of the steps: 16 bytes per step, the step method and its name</summary>
    [FieldOffset(0x8)]
    [Source("execute E3A750 calls entry CurrentStep of it, rows of 16 bytes, name in the second half")]
    public nint StepTable;

    /// <summary>Components attached to the machine by name; all of them run each frame before the step, and finished ones are taken out</summary>
    [FieldOffset(0x10)]
    [Source("execute E3A750 runs them all with the walk over the attached components")]
    public FD4ComponentAttachSystemBase AttachedComponents;

    /// <summary>Index of the step that runs now; -1 when the machine has finished</summary>
    [FieldOffset(0x40)]
    [Source("execute E3A750 picks the row of StepTable with it; -1 shows State Finished")]
    public int CurrentStep;

    /// <summary>Index of the step that runs next; -1 to finish</summary>
    [FieldOffset(0x44)]
    [Source("execute E3A750 copies it to CurrentStep before and after the step")]
    public int NextStep;

    /// <summary>True to go on to the next step in the same frame instead of the next one, at most 128 steps a frame</summary>
    [FieldOffset(0x48)]
    [Source("execute E3A750 loops while a step has set it, and reports a burst count over the maximum at 128")]
    public bool RunNextStepNow;

    /// <summary>How many times each step has run, one uint per step; null until the debug information is made</summary>
    [FieldOffset(0x58)]
    [Source("execute E3A750 raises the uint of the step that runs; destructor E3A100 frees it")]
    public nint StepRunCounts;

    /// <summary>True if this machine may keep debug information</summary>
    [FieldOffset(0x60)]
    [Source("destructor E3A100 only takes the debug information down when it is set")]
    public bool IsDebugInfoAllowed;

    /// <summary>True while the step counts, the step name and the forced debug step are in use</summary>
    [FieldOffset(0x61)]
    [Source("execute E3A750 tests it before the counts, the step name and the forced step")]
    public bool IsDebugInfoActive;

    /// <summary>Text for the debug display of the machine</summary>
    [FieldOffset(0x68)]
    [Source("inferred: emptied with the debug information and freed as a string by destructor E3A100")]
    public DLString DebugText;

    /// <summary>Name of the step that runs now, for debugging; only kept up to date while debug information is active</summary>
    [FieldOffset(0x98)]
    [Source("execute E3A750 sets it from StepTable or to State Finished")]
    public nint CurrentStepName;

    /// <summary>True if DebugStep is to replace the step that is about to run, once</summary>
    [FieldOffset(0xA0)]
    [Source("execute E3A750 tests and clears it before using DebugStep")]
    public bool HasDebugStep;

    /// <summary>Step to jump to for debugging; -1 for none</summary>
    [FieldOffset(0xA4)]
    [Source("execute E3A750 copies it to CurrentStep and NextStep when HasDebugStep is set")]
    public int DebugStep;
}
