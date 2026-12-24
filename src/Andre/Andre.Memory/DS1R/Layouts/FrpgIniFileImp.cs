using System.Runtime.InteropServices;

namespace Andre.Memory.DS1R;

/// <summary>NS_FRPG::FrpgIniFileImp</summary>
[GameClass("NS_FRPG::FrpgIniFileImp", Vtable = 0x12DF8F0, Size = 0xA58)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xA58)]
public unsafe struct FrpgIniFileImp
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0x8)]
    public ulong Unk_8;

    [FieldOffset(0x10)]
    public ulong Unk_10;

    [FieldOffset(0x28)]
    public ulong Unk_28;

    [FieldOffset(0x48)]
    public uint Unk_48;

    [FieldOffset(0x548)]
    public int Unk_548;

    [FieldOffset(0x550)]
    public ulong Unk_550;

    [FieldOffset(0x558)]
    public uint Unk_558;

    [FieldOffset(0x6C0)]
    public uint Unk_6C0;
}
