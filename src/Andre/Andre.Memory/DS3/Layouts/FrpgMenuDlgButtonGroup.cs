using System.Runtime.InteropServices;

namespace Andre.Memory.DS3;

/// <summary>NS_SPRJ::FrpgMenuDlgButtonGroup</summary>
[GameClass("NS_SPRJ::FrpgMenuDlgButtonGroup", Vtable = 0x27F5B18, Size = 0x198)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x198)]
public unsafe struct FrpgMenuDlgButtonGroup
{
    [FieldOffset(0x0)]
    public FrpgMenuDialog Base;

    [FieldOffset(0x180)]
    public uint Unk_180;

    [FieldOffset(0x184)]
    public byte Unk_184;
}
