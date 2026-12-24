using System.Runtime.InteropServices;

namespace Andre.Memory.DS1;

/// <summary>NS_FRPG::TexMan</summary>
[GameClass("NS_FRPG::TexMan", Vtable = 0xDAD1D8, Size = 0x3C)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x3C)]
public unsafe struct TexMan
{
    [FieldOffset(0x0)]
    public uint Vtable;

    [FieldOffset(0x4)]
    public uint Unk_4;

    [FieldOffset(0x10)]
    public uint Unk_10;
}
