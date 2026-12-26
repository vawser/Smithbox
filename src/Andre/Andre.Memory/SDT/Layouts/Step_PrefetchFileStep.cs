using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>NS_SPRJ::Step&lt;NS_SPRJ::PrefetchFileStep&gt;</summary>
[GameClass("NS_SPRJ::Step<NS_SPRJ::PrefetchFileStep>", Vtable = 0x2A41C38, Size = 0x28)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x28)]
public unsafe struct Step_PrefetchFileStep
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>Index of the step that runs</summary>
    [FieldOffset(0x10)]
    [Source("A7C2D0 indexes StepTable with it and stops when it is negative")]
    public int CurrentStep;

    /// <summary>True to run the next step without waiting for the next frame</summary>
    [FieldOffset(0x1C)]
    [Source("A7C2D0 clears it and runs the next step in the same frame, at most 80h times")]
    public bool RunNextStepNow;

    /// <summary>Table of the step functions, 8 bytes each</summary>
    [FieldOffset(0x20)]
    [Source("A7B9E0 stores the table 3D7B1F0; A7C2D0 calls the entry of CurrentStep")]
    public nint StepTable;
}
