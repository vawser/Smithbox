using System.Runtime.InteropServices;

namespace Andre.Memory.DS1;

/// <summary>NS_FRPG::FrpgFgFgIns. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("NS_FRPG::FrpgFgFgIns", Vtable = 0xDD6660)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x60)]
public unsafe struct FrpgFgFgIns
{
    [FieldOffset(0x0)]
    public uint Vtable;

    [FieldOffset(0x8)]
    public uint Unk_8;

    [FieldOffset(0x3C)]
    public uint Unk_3C;

    [FieldOffset(0x40)]
    public uint Unk_40;

    [FieldOffset(0x44)]
    public uint Unk_44;

    [FieldOffset(0x48)]
    public uint Unk_48;

    [FieldOffset(0x5C)]
    public uint Unk_5C;
}
