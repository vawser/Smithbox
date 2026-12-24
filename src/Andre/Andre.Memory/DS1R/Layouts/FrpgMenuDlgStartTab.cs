using System.Runtime.InteropServices;

namespace Andre.Memory.DS1R;

/// <summary>NS_FRPG::FrpgMenuDlgStartTab</summary>
[GameClass("NS_FRPG::FrpgMenuDlgStartTab", Vtable = 0x13ADE30, Size = 0x268)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x268)]
public unsafe struct FrpgMenuDlgStartTab
{
    [FieldOffset(0x0)]
    public FrpgMenuDialog Base;

    [FieldOffset(0x218)]
    public ulong Unk_218;

    [FieldOffset(0x220)]
    public ulong Unk_220;

    [FieldOffset(0x228)]
    public ulong Unk_228;

    [FieldOffset(0x248)]
    public ushort Unk_248;

    [FieldOffset(0x24C)]
    public uint Unk_24C;

    [FieldOffset(0x250)]
    public ushort Unk_250;

    [FieldOffset(0x258)]
    public ulong Unk_258;

    [FieldOffset(0x260)]
    public byte Unk_260;
}
