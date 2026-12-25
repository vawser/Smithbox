using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>FD4::FD4StepTemplateBase&lt;CS::GameRootStep,FD4::FD4TaskBase&gt;. Step machine of the whole game, which is also a task: a table of steps, the step that runs now and the step asked for next</summary>
[GameClass("FD4::FD4StepTemplateBase<CS::GameRootStep,FD4::FD4TaskBase>", Vtable = 0x3A534F0, Size = 0xB0)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xB0)]
public unsafe struct FD4StepTemplateBase_GameRootStep_FD4TaskBase
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>Table of the steps: 16 bytes per step, the step method and its name</summary>
    [FieldOffset(0x10)]
    [Source("execute 125DD00 calls entry CurrentStep of it, rows of 16 bytes, name in the second half")]
    public nint StepTable;

    /// <summary>Components attached to the machine by name; all of them run each frame before the step, and finished ones are taken out</summary>
    [FieldOffset(0x18)]
    [Source("execute 125DD00 runs them with 3223C40, which walks the whole map")]
    public FD4ComponentAttachSystemBase AttachedComponents;

    /// <summary>Index of the step that runs now, -1 when the machine has finished: 0 BootInit_A, 1 BootInitWait_A, 2 BootInit_B, 3 BootInitWait_B, 4 BootInit_C, 5 BootInitWait_C, 6 BootInit_D, 7 BootInitWait_D, 8 BootUpdate, 9 ReloadMsg_DeleteWait, 10 ReloadMsg_CreateWait, 11 ShutdownWait, 12 Shutdown</summary>
    [FieldOffset(0x48)]
    [Source("execute 125DD00 picks the row of StepTable with it; the names of the steps stand in the table")]
    public int CurrentStep;

    /// <summary>Index of the step that runs next, numbered as in CurrentStep; -1 to finish</summary>
    [FieldOffset(0x4C)]
    [Source("execute 125DD00 copies it to CurrentStep before and after the step")]
    public int NextStep;

    /// <summary>True to go on to the next step in the same frame instead of the next one, at most 128 steps a frame</summary>
    [FieldOffset(0x50)]
    [Source("execute 125DD00 loops while a step has set it, and reports a burst count over the maximum at 128")]
    public bool RunNextStepNow;

    /// <summary>Allocator the machine was made with</summary>
    [FieldOffset(0x58)]
    [Source("constructor 125D080 stores what the seed returns for the allocator; the component list gets the same one")]
    public nint Allocator;

    /// <summary>How many times each step has run, one uint per step; null until the debug information is made</summary>
    [FieldOffset(0x60)]
    [Source("execute 125DD00 raises the uint of the step that runs")]
    public nint StepRunCounts;

    /// <summary>True if this machine may keep debug information</summary>
    [FieldOffset(0x68)]
    [Source("constructor 125D080 stores the answer of the seed")]
    public bool IsDebugInfoAllowed;

    /// <summary>True while the step counts, the step name and the forced debug step are in use</summary>
    [FieldOffset(0x69)]
    [Source("execute 125DD00 tests it before the counts, the step name and the forced step")]
    public bool IsDebugInfoActive;

    /// <summary>Text for the debug display of the machine</summary>
    [FieldOffset(0x70)]
    [Source("inferred: constructor 125D080 makes a string here with the debug allocator")]
    public DLString DebugText;

    /// <summary>Name of the step that runs now, for debugging; only kept up to date while debug information is active</summary>
    [FieldOffset(0xA0)]
    [Source("execute 125DD00 sets it from StepTable or to State Finished")]
    public nint CurrentStepName;

    /// <summary>True if DebugStep is to replace the step that is about to run, once</summary>
    [FieldOffset(0xA8)]
    [Source("execute 125DD00 tests and clears it before using DebugStep")]
    public bool HasDebugStep;

    /// <summary>Step to jump to for debugging; -1 for none</summary>
    [FieldOffset(0xAC)]
    [Source("constructor 125D080 sets it to -1")]
    public int DebugStep;
}
