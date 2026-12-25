using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>FD4::FD4StepTemplateBase&lt;CS::CSRemoMan,FD4::FD4StepBaseInterface&gt;. Step machine of the cutscene manager: a table of steps, the step that runs now and the step asked for next.</summary>
[GameClass("FD4::FD4StepTemplateBase<CS::CSRemoMan,FD4::FD4StepBaseInterface>", Vtable = 0x3A3E5D0, Size = 0xA8)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xA8)]
public unsafe struct FD4StepTemplateBase_CSRemoMan_FD4StepBaseInterface
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>Table of the steps: 16 bytes per step, the step method and its name.</summary>
    [FieldOffset(0x8)]
    [Source("Execute 11F0520 indexes it by step in rows of 16 bytes")]
    public nint StepTable;

    /// <summary>Index of the step that runs now; -1 when the machine has finished.</summary>
    [FieldOffset(0x40)]
    [Source("11F0520 picks the row with it; the finished test 11F0BF0 compares it with -1")]
    public int CurrentStep;

    /// <summary>Index of the step that runs next; -1 to finish.</summary>
    [FieldOffset(0x44)]
    [Source("11F3CD0 writes it, 11F0520 copies it to CurrentStep")]
    public int NextStep;

    /// <summary>True to go on to the next step in the same frame instead of the next one.</summary>
    [FieldOffset(0x48)]
    [Source("the loop in 11F0520 goes on while it is set")]
    public bool RunNextStepNow;

    /// <summary>How many times each step has run, one uint per step; null until the debug information is made.</summary>
    [FieldOffset(0x58)]
    [Source("11F0520 raises the count of the step that ran")]
    public nint StepRunCounts;

    /// <summary>True if this machine may keep debug information.</summary>
    [FieldOffset(0x60)]
    [Source("11EF590 tests it before it makes the debug information")]
    public bool IsDebugInfoAllowed;

    /// <summary>True while the step counts, the step name and the forced debug step are in use.</summary>
    [FieldOffset(0x61)]
    [Source("gates the counts, the step name and the forced step in 11F0520")]
    public bool IsDebugInfoActive;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 68; address passed as rcx to 4524A9.</summary>
    [FieldOffset(0x68)]
    public ulong Unk_68;

    /// <summary>Not named yet. Seen: set to 0.</summary>
    [FieldOffset(0x70)]
    public ulong Unk_70;

    /// <summary>Not named yet. Seen: compared with 8; set to 7.</summary>
    [FieldOffset(0x88)]
    public ulong Unk_88;

    /// <summary>Name of the step that runs now, for debugging; only kept up to date while debug information is active.</summary>
    [FieldOffset(0x98)]
    [Source("11F0520 stores the name from the row of the step")]
    public nint CurrentStepName;

    /// <summary>True if DebugStep is to replace the next step, once.</summary>
    [FieldOffset(0xA0)]
    [Source("11F0520 tests and clears it before it uses DebugStep")]
    public bool HasDebugStep;

    /// <summary>Step to jump to for debugging; -1 for none.</summary>
    [FieldOffset(0xA4)]
    [Source("replaces the step in 11F0520 when HasDebugStep is set")]
    public int DebugStep;
}
