using System.Runtime.InteropServices;

namespace Andre.Memory.DS1;

/// <summary>NS_FRPG::FrpgDlcManImp</summary>
[GameClass("NS_FRPG::FrpgDlcManImp", Vtable = 0xD6C984, Size = 0x8)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x8)]
public unsafe struct FrpgDlcMan
{
    [FieldOffset(0x0)]
    public uint Vtable;

    [FieldOffset(0x4)]
    public uint Unk_4Address;
    public readonly FrpgDlcMan* Unk_4 => (FrpgDlcMan*)Unk_4Address;
}
