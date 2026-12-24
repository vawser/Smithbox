using System.Runtime.InteropServices;

namespace Andre.Memory.DS1;

/// <summary>NS_FRPG::ThrowBankMan</summary>
[GameClass("NS_FRPG::ThrowBankMan", Vtable = 0xDA71F4, Size = 0x8)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x8)]
public unsafe struct ThrowBankMan
{
    [FieldOffset(0x0)]
    public uint Vtable;

    [FieldOffset(0x4)]
    public uint Unk_4;
}
