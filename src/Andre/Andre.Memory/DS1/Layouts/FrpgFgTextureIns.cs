using System.Runtime.InteropServices;

namespace Andre.Memory.DS1;

/// <summary>NS_FRPG::FrpgFgTextureIns</summary>
[GameClass("NS_FRPG::FrpgFgTextureIns", Vtable = 0xDD66D0, Size = 0x50)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x50)]
public unsafe struct FrpgFgTextureIns
{
    [FieldOffset(0x0)]
    public uint Vtable;

    [FieldOffset(0x10)]
    public FrpgFgImageARGB FgImageARGB;

    [FieldOffset(0x20)]
    public uint Unk_20;
}
