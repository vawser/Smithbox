using System.Runtime.InteropServices;

namespace Andre.Memory.DS1R;

/// <summary>What NS_FRPG::GameMan points to at 0xCC8. It has no vtable, so the game doesn't tell its name.</summary>
[GameClass("NS_FRPG::GameMan+CC8")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xBC)]
public unsafe struct GameMan_CC8
{
    [FieldOffset(0x0)]
    public ulong Unk_0;

    [FieldOffset(0x1C)]
    public uint Unk_1C;

    [FieldOffset(0x20)]
    public uint Unk_20;

    [FieldOffset(0x24)]
    public uint Unk_24;

    [FieldOffset(0x28)]
    public uint Unk_28;

    [FieldOffset(0x30)]
    public uint Unk_30;

    [FieldOffset(0x94)]
    public uint Unk_94;

    [FieldOffset(0xA8)]
    public uint Unk_A8;

    [FieldOffset(0xAC)]
    public uint Unk_AC;

    [FieldOffset(0xB0)]
    public uint Unk_B0;

    [FieldOffset(0xB8)]
    public uint Unk_B8;
}
