using System.Runtime.InteropServices;

namespace Andre.Memory.DS1R;

/// <summary>What NS_FRPG::GameDataMan points to at 0x8. It has no vtable, so the game doesn't tell its name.</summary>
[GameClass("NS_FRPG::GameDataMan+8")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x2C)]
public unsafe struct GameDataMan_8
{
    [FieldOffset(0x0)]
    public ulong Unk_0;

    [FieldOffset(0x10)]
    public byte Unk_10;

    [FieldOffset(0x14)]
    public int Unk_14;

    [FieldOffset(0x1C)]
    public uint Unk_1C;

    [FieldOffset(0x20)]
    public uint Unk_20;

    [FieldOffset(0x28)]
    public uint Unk_28;
}
