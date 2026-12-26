using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>What NS_SPRJ::CSLuaConsoleServerImpl points to at 0x18. It has no vtable, so the game doesn't tell its name.</summary>
[GameClass("NS_SPRJ::CSLuaConsoleServerImpl+18")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x30)]
public unsafe struct CSLuaConsoleServerImpl_18
{
    [FieldOffset(0x8)]
    public ulong Unk_8;

    [FieldOffset(0x10)]
    public ulong Unk_10;

    [FieldOffset(0x20)]
    public ulong Unk_20;

    [FieldOffset(0x28)]
    public ulong Unk_28;
}
