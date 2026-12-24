using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::CSRegulationStep</summary>
[GameClass("CS::CSRegulationStep", Vtable = 0x2BDE9F0, Size = 0xE0)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xE0)]
public unsafe struct CSRegulationStep
{
    [FieldOffset(0x0)]
    public CSStepTask_CSRegulationStep Base;

    [FieldOffset(0xB8)]
    public nint Unk_B8;

    [FieldOffset(0xD0)]
    public nint Unk_D0;
}
