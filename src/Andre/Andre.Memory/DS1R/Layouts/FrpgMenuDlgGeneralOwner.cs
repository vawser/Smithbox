using System.Runtime.InteropServices;

namespace Andre.Memory.DS1R;

/// <summary>NS_FRPG::FrpgMenuDlgGeneralOwner</summary>
[GameClass("NS_FRPG::FrpgMenuDlgGeneralOwner", Vtable = 0x13B1F88, Size = 0x210)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x210)]
public unsafe struct FrpgMenuDlgGeneralOwner
{
    [FieldOffset(0x0)]
    public EzMenuDialog Base;

    [FieldOffset(0x208)]
    public ulong Unk_208;
}
