using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>CSFlipper. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("CSFlipper")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x2DC)]
public unsafe struct CSFlipper
{
    [FieldOffset(0x0)]
    public ulong Unk_0;

    [FieldOffset(0x10)]
    public uint Unk_10;

    [FieldOffset(0x14)]
    public byte Unk_14;

    [FieldOffset(0x268)]
    public float Unk_268;

    [FieldOffset(0x270)]
    public float Unk_270;

    [FieldOffset(0x274)]
    public float Unk_274;

    [FieldOffset(0x288)]
    public float Unk_288;

    [FieldOffset(0x294)]
    public byte Unk_294;

    [FieldOffset(0x296)]
    public byte Unk_296;

    [FieldOffset(0x297)]
    public byte Unk_297;

    [FieldOffset(0x2D8)]
    public float Unk_2D8;
}
