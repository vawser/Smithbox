using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>NS_SPRJ::MapItemManImpl</summary>
[GameClass("NS_SPRJ::MapItemManImpl", Vtable = 0x2A005B8, Size = 0x198)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x198)]
public unsafe struct MapItemMan
{
    [FieldOffset(0x0)] public nint Vtable;
    [FieldOffset(0x20)] public ulong Unk_20;
    [FieldOffset(0x30)] public ulong Unk_30;
    [FieldOffset(0x40)] public ulong Unk_40;
    [FieldOffset(0x50)] public ulong Unk_50;
    [FieldOffset(0x60)] public ulong Unk_60;
    [FieldOffset(0x68)] public ulong Unk_68;
    [FieldOffset(0x78)] public ulong Unk_78;
    [FieldOffset(0x80)] public ulong Unk_80;
    [FieldOffset(0x88)] public ulong Unk_88;
    [FieldOffset(0xA0)] public ulong Unk_A0;
    [FieldOffset(0xA8)] public ulong Unk_A8;
    [FieldOffset(0xB8)] public CSMapItemDropChanger* MapItemDropChanger;
    [FieldOffset(0xC0)] public MenuHandle MenuHandle;
    [FieldOffset(0x128)] public ulong Unk_128;
    [FieldOffset(0x134)] public ulong Unk_134;
    [FieldOffset(0x15C)] public byte Unk_15C;
    [FieldOffset(0x160)] public uint Unk_160;
    [FieldOffset(0x191)] public byte Unk_191;
}
