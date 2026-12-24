using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::PcOptionData</summary>
[GameClass("CS::PcOptionData", Vtable = 0x29EAD08, Size = 0xC0)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xC0)]
public unsafe struct PcOptionData
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0xF)]
    public byte Unk_F;
}
