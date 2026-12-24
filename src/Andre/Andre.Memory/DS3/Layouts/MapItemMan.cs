using System.Runtime.InteropServices;

namespace Andre.Memory.DS3;

/// <summary>NS_SPRJ::MapItemManImpl</summary>
[GameClass("NS_SPRJ::MapItemManImpl", Vtable = 0x28281A0, Size = 0x158)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x158)]
public unsafe struct MapItemMan
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0x8)]
    public uint Unk_8;

    [FieldOffset(0xC)]
    public uint Unk_C;

    [FieldOffset(0x10)]
    public uint Unk_10;

    [FieldOffset(0x14)]
    public uint Unk_14;

    [FieldOffset(0x18)]
    public MapItemMan_18* Unk_18;

    [FieldOffset(0x20)]
    public MapItemMan_18* Unk_20;

    [FieldOffset(0x28)]
    public MapItemMan_28* Unk_28;

    [FieldOffset(0x30)]
    public MapItemMan_28* Unk_30;

    [FieldOffset(0x38)]
    public MapItemMan_38* Unk_38;

    [FieldOffset(0x40)]
    public MapItemMan_38* Unk_40;

    [FieldOffset(0x48)]
    public ulong Unk_48;

    [FieldOffset(0x60)]
    public ulong Unk_60;

    [FieldOffset(0x88)]
    public CSMapItemDropChanger* MapItemDropChanger;

    [FieldOffset(0x90)]
    public MenuHandle MenuHandle;

    [FieldOffset(0xF8)]
    public ulong Unk_F8;

    [FieldOffset(0x138)]
    public ulong Unk_138;

    [FieldOffset(0x140)]
    public ulong Unk_140;

    [FieldOffset(0x148)]
    public ulong Unk_148;
}
