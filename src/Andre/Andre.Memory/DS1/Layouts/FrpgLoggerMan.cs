using System.Runtime.InteropServices;

namespace Andre.Memory.DS1;

/// <summary>NS_FRPG::FrpgLoggerManImp</summary>
[GameClass("NS_FRPG::FrpgLoggerManImp", Vtable = 0xD6661C, Size = 0x10)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x10)]
public unsafe struct FrpgLoggerMan
{
    [FieldOffset(0x0)]
    public uint Vtable;

    [FieldOffset(0x4)]
    public uint Unk_4Address;
    public readonly FrpgLoggerMan_4* Unk_4 => (FrpgLoggerMan_4*)Unk_4Address;

    [FieldOffset(0x8)]
    public uint Unk_8;

    [FieldOffset(0xC)]
    public uint Unk_C;
}
