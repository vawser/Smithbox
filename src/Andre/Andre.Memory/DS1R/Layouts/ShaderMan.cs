using System.Runtime.InteropServices;

namespace Andre.Memory.DS1R;

/// <summary>NS_FRPG::ShaderMan</summary>
[GameClass("NS_FRPG::ShaderMan", Vtable = 0x12E05F0, Size = 0x8340)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x8340)]
public unsafe struct ShaderMan
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0x8)]
    public uint Unk_8;

    [FieldOffset(0x10)]
    public ulong Unk_10;

    [FieldOffset(0x1660)]
    public ulong Unk_1660;

    [FieldOffset(0x3640)]
    public ulong Unk_3640;

    [FieldOffset(0x3750)]
    public uint Unk_3750;

    [FieldOffset(0x3754)]
    public uint Unk_3754;
}
