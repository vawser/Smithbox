using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>What NS_SPRJ::CSLuaConsoleServerImpl points to at 0x50. It has no vtable, so the game doesn't tell its name.</summary>
[GameClass("NS_SPRJ::CSLuaConsoleServerImpl+50")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xC8)]
public unsafe struct CSLuaConsoleServerImpl_50
{
    [FieldOffset(0x0)]
    public byte Unk_0;

    [FieldOffset(0x8)]
    public ulong Unk_8;

    [FieldOffset(0x10)]
    public ulong Unk_10;

    [FieldOffset(0x18)]
    public ulong Unk_18;

    [FieldOffset(0x20)]
    public ulong Unk_20;

    [FieldOffset(0x28)]
    public ulong Unk_28;

    [FieldOffset(0x30)]
    public ulong Unk_30;

    [FieldOffset(0x40)]
    public ulong Unk_40;

    [FieldOffset(0x48)]
    public ulong Unk_48;

    [FieldOffset(0x68)]
    public ulong Unk_68;

    [FieldOffset(0x70)]
    public float Unk_70;

    [FieldOffset(0x74)]
    public float Unk_74;

    [FieldOffset(0x78)]
    public float Unk_78;

    [FieldOffset(0x7C)]
    public float Unk_7C;

    [FieldOffset(0x80)]
    public float Unk_80;

    [FieldOffset(0x84)]
    public float Unk_84;

    [FieldOffset(0xB0)]
    public ulong Unk_B0;

    [FieldOffset(0xC0)]
    public ulong Unk_C0;
}
