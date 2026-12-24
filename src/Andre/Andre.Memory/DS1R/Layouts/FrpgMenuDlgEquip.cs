using System.Runtime.InteropServices;

namespace Andre.Memory.DS1R;

/// <summary>NS_FRPG::FrpgMenuDlgEquip</summary>
[GameClass("NS_FRPG::FrpgMenuDlgEquip", Vtable = 0x13A10E8, Size = 0x268)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x268)]
public unsafe struct FrpgMenuDlgEquip
{
    [FieldOffset(0x0)]
    public FrpgMenuDlgButtonGroup Base;

    [FieldOffset(0x230)]
    public byte Unk_230;

    [FieldOffset(0x232)]
    public byte Unk_232;

    [FieldOffset(0x233)]
    public byte Unk_233;

    [FieldOffset(0x238)]
    public ulong Unk_238;

    [FieldOffset(0x240)]
    public ulong Unk_240;

    [FieldOffset(0x248)]
    public ulong Unk_248;

    [FieldOffset(0x250)]
    public ulong Unk_250;

    [FieldOffset(0x258)]
    public uint Unk_258;

    [FieldOffset(0x260)]
    public ulong Unk_260;
}
