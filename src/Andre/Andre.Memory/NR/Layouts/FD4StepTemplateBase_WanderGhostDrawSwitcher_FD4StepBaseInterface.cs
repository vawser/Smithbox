using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>FD4::FD4StepTemplateBase&lt;CS::WanderGhostDrawSwitcher,FD4::FD4StepBaseInterface&gt;. Step machine that switches how a wandering ghost is drawn</summary>
[GameClass("FD4::FD4StepTemplateBase<CS::WanderGhostDrawSwitcher,FD4::FD4StepBaseInterface>", Vtable = 0x2C35850, Size = 0xA8)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xA8)]
public unsafe struct FD4StepTemplateBase_WanderGhostDrawSwitcher_FD4StepBaseInterface
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>Table of the steps: 16 bytes per step, the step method and its name.</summary>
    [FieldOffset(0x8)]
    [Source("constructor 7427B0 stores the table of the class")]
    public nint StepTable;

    /// <summary>Components attached to the machine; they run each frame before the step.</summary>
    [FieldOffset(0x10)]
    [Source("constructor 7427B0 sets it up")]
    public FD4ComponentAttachSystemBase AttachedComponents;

    /// <summary>Index of the step that runs now; -1 when the machine has finished.</summary>
    [FieldOffset(0x40)]
    [Source("743510 returns it, 7438A0 compares it with -1 to tell whether the machine has finished")]
    public int CurrentStep;

    /// <summary>Index of the step that runs next; -1 to finish.</summary>
    [FieldOffset(0x44)]
    [Source("SetNextStep 743D60 stores its argument")]
    public int NextStep;

    /// <summary>True to go on to the next step in the same frame.</summary>
    [FieldOffset(0x48)]
    [Source("743C40 sets it; execute 743180 clears it and runs the next step while it is set, at most 128 times")]
    public bool RunNextStepNow;

    /// <summary>How many times each step has run, one uint per step; null until the debug information is made.</summary>
    [FieldOffset(0x58)]
    [Source("execute 743180 raises the count of the step that ran")]
    public nint StepRunCounts;

    /// <summary>True if this machine may keep debug information.</summary>
    [FieldOffset(0x60)]
    [Source("constructor 7427B0 stores what the seed returns, next to IsDebugInfoActive")]
    public bool IsDebugInfoAllowed;

    /// <summary>Debug information about the steps is kept.</summary>
    [FieldOffset(0x61)]
    [Source("execute 743180 keeps the counts and the name of the step and looks at HasDebugStep only while it is set")]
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

    /// <summary>Name of the step that runs now.</summary>
    [FieldOffset(0x98)]
    [Source("execute 743180 stores the name from the row of StepTable while IsDebugInfoActive is set, a fixed name for -1")]
    public nint CurrentStepName;

    /// <summary>Debug: go to DebugStep next.</summary>
    [FieldOffset(0xA0)]
    [Source("execute 743180 takes DebugStep when it is set and clears it")]
    public bool HasDebugStep;

    /// <summary>Debug: index of the step to go to.</summary>
    [FieldOffset(0xA4)]
    [Source("execute 743180 copies it to CurrentStep and NextStep when HasDebugStep is set; the constructor sets -1")]
    public int DebugStep;
}
