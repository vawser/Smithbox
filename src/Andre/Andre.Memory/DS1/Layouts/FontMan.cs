using System.Runtime.InteropServices;

namespace Andre.Memory.DS1;

/// <summary>NS_FRPG::FontMan</summary>
[GameClass("NS_FRPG::FontMan", Vtable = 0xDA5F1C, Size = 0x20C)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x20C)]
public unsafe struct FontMan
{
    [FieldOffset(0x0)]
    public uint Vtable;

    [FieldOffset(0xC)]
    public uint Unk_C;

    [FieldOffset(0x18)]
    public DLNonCopyable DLNonCopyable;

    [FieldOffset(0xC0)]
    public uint Unk_C0;

    [FieldOffset(0xDC)]
    public uint Unk_DC;

    [FieldOffset(0x204)]
    public uint Unk_204;

    [FieldOffset(0x208)]
    public uint Unk_208;
}
