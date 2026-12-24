using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>FD4::FD4StepTemplateBase&lt;CS::CSEventNetworkErrorReturnTitleStep,FD4::FD4StepBaseInterface&gt;. Step machine of the return to the title after a network error: a table of steps, the step that runs now and the step asked for next</summary>
[GameClass("FD4::FD4StepTemplateBase<CS::CSEventNetworkErrorReturnTitleStep,FD4::FD4StepBaseInterface>", Vtable = 0x2A78FE0, Size = 0xA8)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xA8)]
public unsafe struct FD4StepTemplateBase_CSEventNetworkErrorReturnTitleStep_FD4StepBaseInte
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>Table of the steps: 16 bytes per step, the step method and its name</summary>
    [FieldOffset(0x8)]
    [Source("ctor argument; Execute indexes it by step in rows of 16 bytes")]
    public nint StepTable;

    /// <summary>Components attached to the machine by name; all of them run each frame before the step, and finished ones are taken out</summary>
    [FieldOffset(0x10)]
    [Source("constructed here; 265A640 walks the whole map and runs every component")]
    public FD4ComponentAttachSystemBase AttachedComponents;

    /// <summary>Index of the step that runs now; -1 when the machine has finished</summary>
    [FieldOffset(0x40)]
    [Source("Execute picks the row with it; the finished test compares it with -1")]
    public int CurrentStep;

    /// <summary>Index of the step that runs next; -1 to finish</summary>
    [FieldOffset(0x44)]
    [Source("written by the step request, copied to CurrentStep; assertion about an undefined destination step")]
    public int NextStep;

    /// <summary>True to go on to the next step in the same frame instead of the next one, at most 128 steps a frame</summary>
    [FieldOffset(0x48)]
    [Source("assertion that the burst count passed its maximum, in the loop this member keeps going")]
    public bool RunNextStepNow;

    /// <summary>Allocator used for the debug information of the machine</summary>
    [FieldOffset(0x50)]
    [Source("constructor stores what the seed returns for the allocator; the component list and the string get the same one")]
    public nint Allocator;

    /// <summary>How many times each step has run, one uint per step; null until the debug information is made</summary>
    [FieldOffset(0x58)]
    [Source("allocated with one count per step, raised for the step that ran")]
    public nint StepRunCounts;

    /// <summary>True if this machine may keep debug information</summary>
    [FieldOffset(0x60)]
    [Source("constructor argument; tested before the debug information is made")]
    public bool IsDebugInfoAllowed;

    /// <summary>True while the step counts, the step name and the forced debug step are in use</summary>
    [FieldOffset(0x61)]
    [Source("gates the counts, the step name and the forced step in Execute")]
    public bool IsDebugInfoActive;

    /// <summary>Text for the debug display of the machine</summary>
    [FieldOffset(0x68)]
    [Source("inferred: string constructed here, emptied with the debug information when the machine is destroyed")]
    public DLString DebugText;

    /// <summary>Name of the step that runs now, for debugging; only kept up to date while debug information is active</summary>
    [FieldOffset(0x98)]
    [Source("starts as NotExecuting, ends as State Finished")]
    public nint CurrentStepName;

    /// <summary>True if DebugStep is to replace the next step, once</summary>
    [FieldOffset(0xA0)]
    [Source("Execute tests and clears it before using DebugStep")]
    public bool HasDebugStep;

    /// <summary>Step to jump to for debugging; -1 for none</summary>
    [FieldOffset(0xA4)]
    [Source("replaces the step in Execute when HasDebugStep is set")]
    public int DebugStep;
}
