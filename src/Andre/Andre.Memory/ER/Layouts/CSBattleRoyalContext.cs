using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::CSBattleRoyalContext</summary>
[GameClass("CS::CSBattleRoyalContext", Vtable = 0x2B394F8, Size = 0xF8)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xF8)]
public unsafe struct CSBattleRoyalContext
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0x8)]
    public uint Unk_8;

    [FieldOffset(0x24)]
    public uint Unk_24;

    [FieldOffset(0xB0)]
    public uint Unk_B0;

    [FieldOffset(0xBC)]
    public byte Unk_BC;

    [FieldOffset(0xC8)]
    public ulong Unk_C8;

    [FieldOffset(0xD8)]
    public ulong Unk_D8;

    [FieldOffset(0xE0)]
    public ulong Unk_E0;

    [FieldOffset(0xE8)]
    public byte Unk_E8;

    [FieldOffset(0xF0)]
    public byte Unk_F0;

    [FieldOffset(0xF1)]
    public byte Unk_F1;

    [FieldOffset(0xF4)]
    public uint Unk_F4;
}
