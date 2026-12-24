using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>What CSLuaEventMan points to at 0x8. It has no vtable, so the game doesn't tell its name.</summary>
[GameClass("CSLuaEventMan+8")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x8C)]
public unsafe struct CSLuaEventMan_8
{
    [FieldOffset(0x0)]
    public ulong Unk_0;

    [FieldOffset(0x8)]
    public ulong Unk_8;

    [FieldOffset(0x70)]
    public byte Unk_70;

    [FieldOffset(0x71)]
    public byte Unk_71;

    [FieldOffset(0x72)]
    public byte Unk_72;

    [FieldOffset(0x73)]
    public byte Unk_73;

    [FieldOffset(0x88)]
    public uint Unk_88;
}
