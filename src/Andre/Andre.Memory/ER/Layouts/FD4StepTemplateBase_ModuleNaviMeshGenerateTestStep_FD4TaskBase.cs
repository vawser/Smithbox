using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>FD4::FD4StepTemplateBase&lt;CS::ModuleNaviMeshGenerateTestStep,FD4::FD4TaskBase&gt;. Step machine of the navmesh generation test, which is also a task</summary>
[GameClass("FD4::FD4StepTemplateBase<CS::ModuleNaviMeshGenerateTestStep,FD4::FD4TaskBase>", Vtable = 0x29FAE58, Size = 0xB0)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xB0)]
public unsafe struct FD4StepTemplateBase_ModuleNaviMeshGenerateTestStep_FD4TaskBase
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>Table of the steps: 16 bytes per step, the step method and its name</summary>
    [FieldOffset(0x10)]
    [Source("Execute 298380 indexes it by step in rows of 16 bytes")]
    public nint StepTable;

    /// <summary>Components attached to the machine by name; all of them run each frame before the step, and finished ones are taken out</summary>
    [FieldOffset(0x18)]
    [Source("constructed here; 265A640 walks the whole map and runs every component")]
    public FD4ComponentAttachSystemBase AttachedComponents;

    /// <summary>Index of the step that runs now; -1 when the machine has finished</summary>
    [FieldOffset(0x48)]
    [Source("Execute picks the row with it")]
    public int CurrentStep;

    /// <summary>Index of the step that runs next; -1 to finish</summary>
    [FieldOffset(0x4C)]
    [Source("copied to CurrentStep by Execute")]
    public int NextStep;

    /// <summary>True to go on to the next step in the same frame instead of the next one, at most 128 steps a frame</summary>
    [FieldOffset(0x50)]
    [Source("the loop in Execute goes on while it is set")]
    public bool RunNextStepNow;

    /// <summary>Allocator used for the debug information of the machine</summary>
    [FieldOffset(0x58)]
    [Source("constructor stores what the seed returns for the allocator; the component list and the string get the same one")]
    public nint Allocator;

    /// <summary>How many times each step has run, one uint per step; null until the debug information is made</summary>
    [FieldOffset(0x60)]
    [Source("raised for the step that ran")]
    public nint StepRunCounts;

    /// <summary>True if this machine may keep debug information</summary>
    [FieldOffset(0x68)]
    [Source("constructor argument; tested before the debug information is made")]
    public bool IsDebugInfoAllowed;

    /// <summary>True while the step counts, the step name and the forced debug step are in use</summary>
    [FieldOffset(0x69)]
    [Source("gates the counts, the step name and the forced step in Execute")]
    public bool IsDebugInfoActive;

    /// <summary>Text for the debug display of the machine</summary>
    [FieldOffset(0x70)]
    [Source("inferred: string constructed here, emptied with the debug information when the machine is destroyed")]
    public DLString DebugText;

    /// <summary>Name of the step that runs now, for debugging; only kept up to date while debug information is active</summary>
    [FieldOffset(0xA0)]
    [Source("starts as NotExecuting, ends as State Finished")]
    public nint CurrentStepName;

    /// <summary>True if DebugStep is to replace the next step, once</summary>
    [FieldOffset(0xA8)]
    [Source("Execute tests and clears it before using DebugStep")]
    public bool HasDebugStep;

    /// <summary>Step to jump to for debugging; -1 for none</summary>
    [FieldOffset(0xAC)]
    [Source("replaces the step in Execute when HasDebugStep is set")]
    public int DebugStep;
}
