using System.Runtime.InteropServices;

namespace Andre.Memory.DS1;

/// <summary>What NS_FRPG::MenuMan points to at 0x1000. It has no vtable, so the game doesn't tell its name.</summary>
[GameClass("NS_FRPG::MenuMan+1000")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xC)]
public unsafe struct MenuMan_1000
{
    [FieldOffset(0x0)]
    public uint Unk_0;

    [FieldOffset(0x4)]
    public byte Unk_4;

    [FieldOffset(0x5)]
    public byte Unk_5;

    [FieldOffset(0x8)]
    public uint Unk_8;
}
