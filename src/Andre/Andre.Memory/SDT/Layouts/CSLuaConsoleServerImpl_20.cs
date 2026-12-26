using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>What NS_SPRJ::CSLuaConsoleServerImpl points to at 0x20. It has no vtable, so the game doesn't tell its name.</summary>
[GameClass("NS_SPRJ::CSLuaConsoleServerImpl+20")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x78)]
public unsafe struct CSLuaConsoleServerImpl_20
{
    [FieldOffset(0x0)]
    public ulong Unk_0;

    [FieldOffset(0x18)]
    public uint Unk_18;

    [FieldOffset(0x1C)]
    public uint Unk_1C;

    [FieldOffset(0x20)]
    public byte Unk_20;

    [FieldOffset(0x21)]
    public byte Unk_21;

    [FieldOffset(0x24)]
    public uint Unk_24;

    [FieldOffset(0x70)]
    public ulong Unk_70;
}
