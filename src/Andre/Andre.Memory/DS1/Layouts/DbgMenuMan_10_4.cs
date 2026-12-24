using System.Runtime.InteropServices;

namespace Andre.Memory.DS1;

/// <summary>What NS_FRPG::DbgMenuMan+10 points to at 0x4. It has no vtable, so the game doesn't tell its name.</summary>
[GameClass("NS_FRPG::DbgMenuMan+10+4")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x14)]
public unsafe struct DbgMenuMan_10_4
{
    [FieldOffset(0x4)]
    public uint Unk_4;

    [FieldOffset(0x8)]
    public uint Unk_8;

    [FieldOffset(0xC)]
    public uint Unk_C;

    [FieldOffset(0x10)]
    public uint Unk_10;
}
