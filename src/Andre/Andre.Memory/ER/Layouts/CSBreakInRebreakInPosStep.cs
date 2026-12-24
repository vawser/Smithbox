using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::CSBreakInRebreakInPosStep</summary>
[GameClass("CS::CSBreakInRebreakInPosStep", Vtable = 0x2B3B908, Size = 0xC0)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xC0)]
public unsafe struct CSBreakInRebreakInPosStep
{
    [FieldOffset(0x0)]
    public CSStepLocal_CSBreakInRebreakInPosStep Base;

    [FieldOffset(0xBC)]
    public byte Unk_BC;
}
