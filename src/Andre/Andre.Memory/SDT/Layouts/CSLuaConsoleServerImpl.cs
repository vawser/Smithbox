using System.Numerics;
using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>NS_SPRJ::CSLuaConsoleServerImpl. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("NS_SPRJ::CSLuaConsoleServerImpl")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x1A8)]
public unsafe struct CSLuaConsoleServerImpl
{
    [FieldOffset(0x0)]
    public uint Unk_0;

    [FieldOffset(0x4)]
    public uint Unk_4;

    [FieldOffset(0x8)]
    public ulong Unk_8;

    [FieldOffset(0x10)]
    public ulong Unk_10;

    [FieldOffset(0x18)]
    public CSLuaConsoleServerImpl_18* Unk_18;

    [FieldOffset(0x20)]
    public CSLuaConsoleServerImpl_20* Unk_20;

    [FieldOffset(0x28)]
    public CSLuaConsoleServerImpl_28* Unk_28;

    [FieldOffset(0x30)]
    public uint Unk_30;

    [FieldOffset(0x38)]
    public ulong Unk_38;

    [FieldOffset(0x40)]
    public ulong Unk_40;

    [FieldOffset(0x48)]
    public ulong Unk_48;

    [FieldOffset(0x50)]
    public CSLuaConsoleServerImpl_50* Unk_50;

    [FieldOffset(0x58)]
    public ulong Unk_58;

    [FieldOffset(0x60)]
    public ulong Unk_60;

    [FieldOffset(0x78)]
    public ulong Unk_78;

    [FieldOffset(0x88)]
    public ulong Unk_88;

    [FieldOffset(0x90)]
    public ulong Unk_90;

    [FieldOffset(0xA8)]
    public ulong Unk_A8;

    [FieldOffset(0xB8)]
    public ulong Unk_B8;

    [FieldOffset(0xC0)]
    public ulong Unk_C0;

    [FieldOffset(0xE8)]
    public ulong Unk_E8;

    [FieldOffset(0xF8)]
    public CSLuaConsoleServerImpl_F8* Unk_F8;

    [FieldOffset(0x100)]
    public CSLuaConsoleServerImpl_100* Unk_100;

    [FieldOffset(0x108)]
    public byte Unk_108;

    [FieldOffset(0x10C)]
    public ulong Unk_10C;

    [FieldOffset(0x114)]
    public ulong Unk_114;

    [FieldOffset(0x11C)]
    public ulong Unk_11C;

    [FieldOffset(0x124)]
    public ulong Unk_124;

    [FieldOffset(0x130)]
    public Vector4 Unk_130;

    [FieldOffset(0x140)]
    public Vector4 Unk_140;

    [FieldOffset(0x150)]
    public float Unk_150;

    [FieldOffset(0x154)]
    public float Unk_154;

    [FieldOffset(0x158)]
    public CSLuaConsoleServerImpl_158* Unk_158;

    [FieldOffset(0x1A0)]
    public ulong Unk_1A0;
}
