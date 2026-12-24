using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>NS_SPRJ::SprjChrActionFlagModule</summary>
[GameClass("NS_SPRJ::SprjChrActionFlagModule", Vtable = 0x2A72158, Size = 0xE18)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xE18)]
public unsafe struct SprjChrActionFlagModule
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0x10)]
    public uint Unk_10;

    [FieldOffset(0x1C)]
    public byte Unk_1C;

    [FieldOffset(0x20)]
    public byte Unk_20;

    [FieldOffset(0x70)]
    public ulong Unk_70;

    [FieldOffset(0x358)]
    public uint Unk_358;

    [FieldOffset(0x384)]
    public uint Unk_384;

    [FieldOffset(0x39C)]
    public uint Unk_39C;

    [FieldOffset(0xAFC)]
    public float Unk_AFC;

    [FieldOffset(0xB0C)]
    public uint Unk_B0C;

    [FieldOffset(0xBB9)]
    public byte Unk_BB9;
}
