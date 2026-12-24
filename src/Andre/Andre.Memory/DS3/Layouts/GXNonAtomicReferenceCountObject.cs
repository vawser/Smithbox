using System.Runtime.InteropServices;

namespace Andre.Memory.DS3;

/// <summary>GXBS::GXNonAtomicReferenceCountObject</summary>
[GameClass("GXBS::GXNonAtomicReferenceCountObject", Vtable = 0x27A00F8, Size = 0x50)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x50)]
public unsafe struct GXNonAtomicReferenceCountObject
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0x8)]
    public uint Unk_8;

    [FieldOffset(0x10)]
    public ushort Unk_10;

    [FieldOffset(0x28)]
    public ulong Unk_28;

    /// <summary>Points to a global4929E28</summary>
    [FieldOffset(0x30)]
    public nint Global_4929E28;

    [FieldOffset(0x40)]
    public ulong Unk_40;

    [FieldOffset(0x48)]
    public ulong Unk_48;
}
