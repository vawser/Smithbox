using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>FD4::FD4StepTemplateBase&lt;CS::TitleStep,FD4::FD4TaskBase&gt;. Step machine of the title screen and what follows it, which is also a task: a table of steps, the step that runs now and the step asked for next</summary>
[GameClass("FD4::FD4StepTemplateBase<CS::TitleStep,FD4::FD4TaskBase>", Vtable = 0x3A62BB8, Size = 0xB0)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xB0)]
public unsafe struct FD4StepTemplateBase_TitleStep_FD4TaskBase
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>Table of the steps: 16 bytes per step, the step method and its name</summary>
    [FieldOffset(0x10)]
    [Source("execute 1283A20 calls entry CurrentStep of it, rows of 16 bytes, name in the second half")]
    public nint StepTable;

    /// <summary>Components attached to the machine by name; all of them run each frame before the step, and finished ones are taken out</summary>
    [FieldOffset(0x18)]
    [Source("execute 1283A20 runs them with 3223C40, which walks the whole map")]
    public FD4ComponentAttachSystemBase AttachedComponents;

    /// <summary>Index of the step that runs now, -1 when the machine has finished: 0 InitMenu, 1 BeginLogo, 2 BeginTitle, 3 BeginNewGame, 4 PlayGame, 5 GameStepWait, 6 EndFlow, 7 EndFlowWait, 8 NextLap, 9 MenuJobWait, 10 Finish</summary>
    [FieldOffset(0x48)]
    [Source("execute 1283A20 picks the row of StepTable with it; the names of the steps stand in the table")]
    public int CurrentStep;

    /// <summary>Index of the step that runs next, numbered as in CurrentStep; -1 to finish</summary>
    [FieldOffset(0x4C)]
    [Source("execute 1283A20 copies it to CurrentStep before and after the step")]
    public int NextStep;

    /// <summary>True to go on to the next step in the same frame instead of the next one, at most 128 steps a frame</summary>
    [FieldOffset(0x50)]
    [Source("execute 1283A20 loops while a step has set it, and reports a burst count over the maximum at 128")]
    public bool RunNextStepNow;

    /// <summary>Allocator the machine was made with</summary>
    [FieldOffset(0x58)]
    [Source("the constructor stores what the seed returns for the allocator; the component list gets the same one; seen in 1282BD0")]
    public nint Allocator;

    /// <summary>How many times each step has run, one uint per step; null until the debug information is made</summary>
    [FieldOffset(0x60)]
    [Source("execute 1283A20 raises the uint of the step that runs")]
    public nint StepRunCounts;

    /// <summary>True if this machine may keep debug information</summary>
    [FieldOffset(0x68)]
    [Source("destructor 1283110 only takes the debug information down when it is set")]
    public bool IsDebugInfoAllowed;

    /// <summary>True while the step counts, the step name and the forced debug step are in use</summary>
    [FieldOffset(0x69)]
    [Source("execute 1283A20 tests it before the counts, the step name and the forced step")]
    public bool IsDebugInfoActive;

    /// <summary>Text for the debug display of the machine</summary>
    [FieldOffset(0x70)]
    [Source("inferred: destructor 1283110 empties it with the debug information")]
    public DLString DebugText;

    /// <summary>Name of the step that runs now, for debugging; only kept up to date while debug information is active</summary>
    [FieldOffset(0xA0)]
    [Source("execute 1283A20 sets it from StepTable or to State Finished")]
    public nint CurrentStepName;

    /// <summary>True if DebugStep is to replace the step that is about to run, once</summary>
    [FieldOffset(0xA8)]
    [Source("execute 1283A20 tests and clears it before using DebugStep")]
    public bool HasDebugStep;

    /// <summary>Step to jump to for debugging; -1 for none</summary>
    [FieldOffset(0xAC)]
    [Source("execute 1283A20 copies it to CurrentStep and NextStep when HasDebugStep is set")]
    public int DebugStep;
}
