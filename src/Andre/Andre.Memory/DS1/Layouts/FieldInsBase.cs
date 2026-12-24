using System.Runtime.InteropServices;

namespace Andre.Memory.DS1;

/// <summary>NS_FRPG::FieldInsBase. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("NS_FRPG::FieldInsBase", Vtable = 0xD84AD0)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x8)]
public unsafe struct FieldInsBase
{
    [FieldOffset(0x0)]
    public uint Vtable;

    [FieldOffset(0x6)]
    public ushort Unk_6;
}
