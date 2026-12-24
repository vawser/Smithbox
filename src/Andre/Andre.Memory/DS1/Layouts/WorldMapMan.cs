using System.Runtime.InteropServices;

namespace Andre.Memory.DS1;

/// <summary>NS_FRPG::WorldMapManImp</summary>
[GameClass("NS_FRPG::WorldMapManImp", Vtable = 0xD84734, Size = 0xAA0)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xAA0)]
public unsafe struct WorldMapMan
{
    [FieldOffset(0x0)]
    public uint Vtable;

    [FieldOffset(0xC)]
    public uint Unk_C;

    [FieldOffset(0x14)]
    public uint Unk_14;

    [FieldOffset(0x18)]
    public uint Unk_18;

    [FieldOffset(0x1C)]
    public uint Unk_1C;

    [FieldOffset(0x20)]
    public uint Unk_20;

    [FieldOffset(0xA74)]
    public uint Unk_A74;

    [FieldOffset(0xA84)]
    public uint Unk_A84;

    [FieldOffset(0xA90)]
    public uint Unk_A90;

    [FieldOffset(0xA94)]
    public uint Unk_A94;
}
