using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>FD4::FD4StepTemplateBase&lt;CS::CSEventCutsceneWarpCtrl,FD4::FD4StepBaseInterface&gt;. Step machine of the warp that follows a cutscene: a table of steps, the step that runs now and the step asked for next</summary>
[GameClass("FD4::FD4StepTemplateBase<CS::CSEventCutsceneWarpCtrl,FD4::FD4StepBaseInterface>", Vtable = 0x2C2B690, Size = 0xA8)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xA8)]
public unsafe struct FD4StepTemplateBase_CSEventCutsceneWarpCtrl_FD4StepBaseInterface
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>Table of the steps: 16 bytes per step, the step method and its name</summary>
    [FieldOffset(0x8)]
    [Source("constructor 60EEA0 stores the table of the steps")]
    public nint StepTable;

    /// <summary>Components attached to the machine by name; all of them run each frame before the step, and finished ones are taken out</summary>
    [FieldOffset(0x10)]
    [Source("constructed here; Execute runs the components kept under the name of the step")]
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
    [Source("the loop in Execute goes on while it is set")]
    public bool RunNextStepNow;

    /// <summary>Allocator used for the debug information of the machine</summary>
    [FieldOffset(0x50)]
    [Source("constructor 60EEA0 stores what the seed returns for the allocator")]
    public nint Allocator;

    /// <summary>How many times each step has run, one uint per step; null until the debug information is made</summary>
    [FieldOffset(0x58)]
    [Source("allocated with one count per step, raised for the step that ran")]
    public nint StepRunCounts;

    /// <summary>True if this machine may keep debug information</summary>
    [FieldOffset(0x60)]
    [Source("constructor 60EEA0 asks the seed for it")]
    public bool IsDebugInfoAllowed;

    /// <summary>True while the step counts, the step name and the forced debug step are in use</summary>
    [FieldOffset(0x61)]
    [Source("gates the counts, the step name and the forced step in Execute")]
    public bool IsDebugInfoActive;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 68.</summary>
    [FieldOffset(0x68)]
    public ulong Unk_68;

    /// <summary>Not named yet. Seen: set to 0.</summary>
    [FieldOffset(0x70)]
    public ulong Unk_70;

    /// <summary>Not named yet. Seen: compared with 8; set to 7.</summary>
    [FieldOffset(0x88)]
    public ulong Unk_88;

    /// <summary>Name of the step that runs now, for debugging; only kept up to date while debug information is active</summary>
    [FieldOffset(0x98)]
    [Source("constructor 60EEA0 sets the text NotExecuting")]
    public nint CurrentStepName;

    /// <summary>True if DebugStep is to replace the next step, once</summary>
    [FieldOffset(0xA0)]
    [Source("constructor 60EEA0 clears it beside DebugStep, same use as in ER")]
    public bool HasDebugStep;

    /// <summary>Step to jump to for debugging; -1 for none</summary>
    [FieldOffset(0xA4)]
    [Source("constructor 60EEA0 sets -1")]
    public int DebugStep;
}
