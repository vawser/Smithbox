using System.Runtime.InteropServices;

namespace Andre.Memory.DS1;

/// <summary>What NS_FRPG::FrpgLoggerManImp points to at 0x4. It has no vtable, so the game doesn't tell its name.</summary>
[GameClass("NS_FRPG::FrpgLoggerManImp+4")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x10)]
public unsafe struct FrpgLoggerMan_4
{
    [FieldOffset(0x4)]
    public uint Unk_4;

    [FieldOffset(0x8)]
    public uint Unk_8;

    [FieldOffset(0xC)]
    public uint Unk_C;
}
