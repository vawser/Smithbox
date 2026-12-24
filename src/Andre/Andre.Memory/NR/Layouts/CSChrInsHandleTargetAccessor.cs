using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::CSChrInsHandleTargetAccessor</summary>
[GameClass("CS::CSChrInsHandleTargetAccessor", Vtable = 0x2C040F8, Size = 0x60)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x60)]
public unsafe struct CSChrInsHandleTargetAccessor
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0x8)]
    public ulong Unk_8;

    [FieldOffset(0x10)]
    public byte Unk_10;

    [FieldOffset(0x40)]
    public byte Unk_40;

    [FieldOffset(0x44)]
    public uint Unk_44;

    [FieldOffset(0x48)]
    public float Unk_48;

    [FieldOffset(0x50)]
    public float Unk_50;

    [FieldOffset(0x54)]
    public float Unk_54;

    [FieldOffset(0x58)]
    public float Unk_58;

    [FieldOffset(0x5C)]
    public float Unk_5C;
}
