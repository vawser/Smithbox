using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>What NS_SPRJ::CSLuaConsoleServerImpl points to at 0x158. It has no vtable, so the game doesn't tell its name.</summary>
[GameClass("NS_SPRJ::CSLuaConsoleServerImpl+158")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x78)]
public unsafe struct CSLuaConsoleServerImpl_158
{
    [FieldOffset(0x0)]
    public ulong Unk_0;

    [FieldOffset(0x10)]
    public float Unk_10;

    [FieldOffset(0x20)]
    public float Unk_20;

    [FieldOffset(0x38)]
    public float Unk_38;

    [FieldOffset(0x3C)]
    public uint Unk_3C;

    [FieldOffset(0x40)]
    public float Unk_40;

    [FieldOffset(0x44)]
    public float Unk_44;

    [FieldOffset(0x58)]
    public ulong Unk_58;

    [FieldOffset(0x60)]
    public ulong Unk_60;

    [FieldOffset(0x68)]
    public ulong Unk_68;

    [FieldOffset(0x70)]
    public ulong Unk_70;
}
