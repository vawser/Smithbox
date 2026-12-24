using System.Runtime.InteropServices;

namespace Andre.Memory.DS1R;

/// <summary>NS_FRPG::FrpgFgTextureIns</summary>
[GameClass("NS_FRPG::FrpgFgTextureIns", Vtable = 0x13E0988, Size = 0x70)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x70)]
public unsafe struct FrpgFgTextureIns
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0x10)]
    public FrpgFgImageARGB FgImageARGB;

    [FieldOffset(0x28)]
    public uint Unk_28;

    [FieldOffset(0x30)]
    public ulong Unk_30;

    [FieldOffset(0x60)]
    public ushort Unk_60;
}
