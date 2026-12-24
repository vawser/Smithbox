using System.Runtime.InteropServices;

namespace Andre.Memory.DS1R;

/// <summary>NS_FRPG::FrpgSixaxis</summary>
[GameClass("NS_FRPG::FrpgSixaxis", Vtable = 0x12DDAF0, Size = 0xC48)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xC48)]
public unsafe struct FrpgSixaxis
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0x8)]
    public uint Unk_8;
}
