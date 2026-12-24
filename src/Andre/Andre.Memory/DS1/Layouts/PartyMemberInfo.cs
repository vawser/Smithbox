using System.Runtime.InteropServices;

namespace Andre.Memory.DS1;

/// <summary>NS_FRPG::PartyMemberInfo</summary>
[GameClass("NS_FRPG::PartyMemberInfo", Vtable = 0xD83BE4, Size = 0x8C)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x8C)]
public unsafe struct PartyMemberInfo
{
    [FieldOffset(0x0)]
    public uint Vtable;

    [FieldOffset(0x4)]
    public uint Unk_4;

    [FieldOffset(0x8)]
    public uint Unk_8;

    [FieldOffset(0xC)]
    public uint Unk_C;

    [FieldOffset(0x10)]
    public uint Unk_10;

    [FieldOffset(0x14)]
    public uint Unk_14;

    [FieldOffset(0x18)]
    public uint Unk_18;

    [FieldOffset(0x1C)]
    public uint Unk_1C;

    [FieldOffset(0x24)]
    public uint Unk_24;

    [FieldOffset(0x28)]
    public uint Unk_28;

    [FieldOffset(0x7C)]
    public uint Unk_7C;

    [FieldOffset(0x88)]
    public uint Unk_88;
}
