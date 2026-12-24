using System.Runtime.InteropServices;

namespace Andre.Memory.DS3;

/// <summary>NS_SPRJ::FrpgMenuDlgEquip</summary>
[GameClass("NS_SPRJ::FrpgMenuDlgEquip", Vtable = 0x27F2EC8, Size = 0x1A8)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x1A8)]
public unsafe struct FrpgMenuDlgEquip
{
    [FieldOffset(0x0)]
    public FrpgMenuDlgButtonGroup Base;

    [FieldOffset(0x198)]
    public byte Unk_198;

    [FieldOffset(0x1A0)]
    public ulong Unk_1A0;
}
