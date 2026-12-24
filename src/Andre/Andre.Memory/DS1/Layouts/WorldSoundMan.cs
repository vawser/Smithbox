using System.Runtime.InteropServices;

namespace Andre.Memory.DS1;

/// <summary>NS_FRPG::WorldSoundManImp</summary>
[GameClass("NS_FRPG::WorldSoundManImp", Vtable = 0xD94DCC, Size = 0x570)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x570)]
public unsafe struct WorldSoundMan
{
    [FieldOffset(0x0)]
    public uint Vtable;

    [FieldOffset(0x10)]
    public uint Unk_10;

    [FieldOffset(0x18)]
    public uint Unk_18;

    [FieldOffset(0x1C)]
    public uint Unk_1C;

    [FieldOffset(0x20)]
    public uint Unk_20;

    [FieldOffset(0x24)]
    public uint Unk_24;

    [FieldOffset(0x564)]
    public uint Unk_564;
}
