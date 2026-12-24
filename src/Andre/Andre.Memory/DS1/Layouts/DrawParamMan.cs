using System.Runtime.InteropServices;

namespace Andre.Memory.DS1;

/// <summary>NS_FRPG::DrawParamManImp</summary>
[GameClass("NS_FRPG::DrawParamManImp", Vtable = 0xDAC038, Size = 0xF7C)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xF7C)]
public unsafe struct DrawParamMan
{
    [FieldOffset(0x0)]
    public uint Vtable;

    [FieldOffset(0x4)]
    public uint Unk_4;

    [FieldOffset(0x8)]
    public uint Unk_8;

    [FieldOffset(0x14)]
    public uint Unk_14;

    [FieldOffset(0xE00)]
    public uint Unk_E00;

    [FieldOffset(0xF3C)]
    public uint Unk_F3C;

    [FieldOffset(0xF6C)]
    public uint Unk_F6C;
}
