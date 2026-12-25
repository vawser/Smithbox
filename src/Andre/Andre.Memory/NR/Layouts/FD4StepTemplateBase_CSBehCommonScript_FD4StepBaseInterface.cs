using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>FD4::FD4StepTemplateBase&lt;CS::CSBehCommonScript,FD4::FD4StepBaseInterface&gt;. Step machine of a behaviour script: a table of steps, the step that runs now and the step asked for next</summary>
[GameClass("FD4::FD4StepTemplateBase<CS::CSBehCommonScript,FD4::FD4StepBaseInterface>", Vtable = 0x2C9CD40, Size = 0xA8)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xA8)]
public unsafe struct FD4StepTemplateBase_CSBehCommonScript_FD4StepBaseInterface
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>Index of the step that runs now; -1 when the machine has finished</summary>
    [FieldOffset(0x40)]
    [Source("virtual 50 (D80520) returns it; virtual 18 (1453567) compares it with -1")]
    public int CurrentStep;

    /// <summary>Index of the step that runs next; -1 to finish</summary>
    [FieldOffset(0x44)]
    [Source("virtual 20 (D80C30) sets it to the step asked for")]
    public int NextStep;

    /// <summary>True to go on to the next step in the same frame instead of the next one</summary>
    [FieldOffset(0x48)]
    [Source("virtual 30 (D80B60) sets it, virtual 38 (D800D0) clears it, virtual 28 returns it")]
    public bool RunNextStepNow;

    /// <summary>How many times each step has run, one uint per step; null until the debug information is made</summary>
    [FieldOffset(0x58)]
    [Source("destructor D7FE00 frees it with the debug information")]
    public nint StepRunCounts;

    /// <summary>True if this machine may keep debug information</summary>
    [FieldOffset(0x60)]
    [Source("destructor D7FE00 only takes the debug information down when it is set")]
    public bool IsDebugInfoAllowed;

    /// <summary>True while the step counts, the step name and the forced debug step are in use</summary>
    [FieldOffset(0x61)]
    [Source("destructor D7FE00 clears it before it frees the debug information")]
    public bool IsDebugInfoActive;

    /// <summary>Text for the debug display of the machine</summary>
    [FieldOffset(0x68)]
    [Source("inferred: emptied with the debug information and freed as a string by destructor D7FE00")]
    public DLString DebugText;
}
