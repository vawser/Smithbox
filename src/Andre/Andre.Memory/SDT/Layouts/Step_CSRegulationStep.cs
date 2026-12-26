using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>NS_SPRJ::Step&lt;NS_SPRJ::CSRegulationStep&gt;</summary>
[GameClass("NS_SPRJ::Step<NS_SPRJ::CSRegulationStep>", Vtable = 0x2BB6FD0, Size = 0x28)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x28)]
public unsafe struct Step_CSRegulationStep
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>Index of the step that runs</summary>
    [FieldOffset(0x10)]
    [Source("114F8E0 indexes StepTable with it and stops when it is negative")]
    public int CurrentStep;

    /// <summary>True to run the next step without waiting for the next frame</summary>
    [FieldOffset(0x1C)]
    [Source("114F8E0 clears it and runs the next step in the same frame")]
    public bool RunNextStepNow;

    /// <summary>Table of the step functions, 8 bytes each</summary>
    [FieldOffset(0x20)]
    [Source("114F220 stores the table; 114F8E0 calls the entry of CurrentStep")]
    public nint StepTable;
}
