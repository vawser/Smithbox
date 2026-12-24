using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::CSWorldBlockTalk</summary>
[GameClass("CS::CSWorldBlockTalk", Vtable = 0x2CDF010, Size = 0xC0)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xC0)]
public unsafe struct CSWorldBlockTalk
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>The area this map block belongs to.</summary>
    [FieldOffset(0x10)]
    [Source("constructor FE54D0 stores the area that makes the block")]
    public CSWorldAreaTalkBase* Area;

    [FieldOffset(0x20)]
    public ulong Unk_20;

    [FieldOffset(0x80)]
    public ulong Unk_80;

    [FieldOffset(0x88)]
    public uint Unk_88;

    [FieldOffset(0x90)]
    public ulong Unk_90;

    [FieldOffset(0x98)]
    public ulong Unk_98;

    [FieldOffset(0xA0)]
    public ulong Unk_A0;

    [FieldOffset(0xA8)]
    public uint Unk_A8;

    [FieldOffset(0xB0)]
    public ulong Unk_B0;

    [FieldOffset(0xB8)]
    public ulong Unk_B8;
}
