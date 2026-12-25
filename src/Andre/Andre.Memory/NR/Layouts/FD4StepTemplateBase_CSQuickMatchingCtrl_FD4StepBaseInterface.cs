using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>FD4::FD4StepTemplateBase&lt;CS::CSQuickMatchingCtrl,FD4::FD4StepBaseInterface&gt;. Step machine of the matching: a table of steps, the step that runs now and the step asked for next</summary>
[GameClass("FD4::FD4StepTemplateBase<CS::CSQuickMatchingCtrl,FD4::FD4StepBaseInterface>", Vtable = 0x2C76A48, Size = 0xA8)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xA8)]
public unsafe struct FD4StepTemplateBase_CSQuickMatchingCtrl_FD4StepBaseInterface
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>Table of the steps: 16 bytes per step, the step method and its name</summary>
    [FieldOffset(0x8)]
    [Source("Execute B4E360 indexes it by step in rows of 16 bytes")]
    public nint StepTable;

    /// <summary>Components attached to the machine by name; all of them run each frame before the step, and finished ones are taken out</summary>
    [FieldOffset(0x10)]
    [Source("constructed here; Execute B4E360 runs the components kept under the name of the step")]
    public FD4ComponentAttachSystemBase AttachedComponents;

    /// <summary>Index of the step that runs now; -1 when the machine has finished. 23 is the expedition itself.</summary>
    [FieldOffset(0x40)]
    [Source("Execute B4E360 picks the row with it; the finished test B4F440 compares it with -1; B4F910 goes on from 22 to 23, B4F500 tests 23")]
    public int CurrentStep;

    /// <summary>Index of the step that runs next; -1 to finish</summary>
    [FieldOffset(0x44)]
    [Source("Execute B4E360 copies it to CurrentStep")]
    public int NextStep;

    /// <summary>True to go on to the next step in the same frame instead of the next one, at most 128 steps a frame</summary>
    [FieldOffset(0x48)]
    [Source("the loop in Execute B4E360 goes on while it is set")]
    public bool RunNextStepNow;

    /// <summary>How many times each step has run, one uint per step; null until the debug information is made</summary>
    [FieldOffset(0x58)]
    [Source("Execute B4E360 raises the count of the step that ran")]
    public nint StepRunCounts;

    /// <summary>True if this machine may keep debug information</summary>
    [FieldOffset(0x60)]
    [Source("constructor B49E00 stores what the seed returns; destructor B4A7B0 only clears the debug information if it is set")]
    public bool IsDebugInfoAllowed;

    /// <summary>True while the step counts, the step name and the forced debug step are in use</summary>
    [FieldOffset(0x61)]
    [Source("constructor B49E00 clears it; gates the counts, the step name and the forced step in Execute B4E360")]
    public bool IsDebugInfoActive;

    /// <summary>Not named yet. Seen: set to 0.</summary>
    [FieldOffset(0x70)]
    public ulong Unk_70;

    /// <summary>Not named yet. Seen: compared with 8.</summary>
    [FieldOffset(0x88)]
    public ulong Unk_88;

    /// <summary>Name of the step that runs now, for debugging; only kept up to date while debug information is active</summary>
    [FieldOffset(0x98)]
    [Source("Execute B4E360 copies the name from the step table")]
    public nint CurrentStepName;

    /// <summary>True if DebugStep is to replace the next step, once</summary>
    [FieldOffset(0xA0)]
    [Source("Execute B4E360 tests and clears it before using DebugStep")]
    public bool HasDebugStep;

    /// <summary>Step to run next instead of NextStep</summary>
    [FieldOffset(0xA4)]
    [Source("Execute B4E360 takes it as the next step")]
    public int DebugStep;
}
