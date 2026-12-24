using System.Numerics;
using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::CSChrAsmModelIns</summary>
[GameClass("CS::CSChrAsmModelIns", Vtable = 0x2C70540, Size = 0x3F0)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x3F0)]
public unsafe struct CSChrAsmModelIns
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0x8)]
    public ulong Unk_8;

    [FieldOffset(0x18)]
    public ulong Unk_18;

    [FieldOffset(0x20)]
    public byte Unk_20;

    [FieldOffset(0x28)]
    public ulong Unk_28;

    /// <summary>Points to a CS::CSFD4LocationChrAsmMdlDmypolyProxy</summary>
    [FieldOffset(0x120)]
    public nint CSFD4LocationChrAsmMdlDmypolyProxy;

    [FieldOffset(0x218)]
    public ulong Unk_218;

    [FieldOffset(0x390)]
    public ulong Unk_390;

    [FieldOffset(0x3A0)]
    public ulong Unk_3A0;

    [FieldOffset(0x3A8)]
    public nint Unk_3A8;

    [FieldOffset(0x3BC)]
    public Vector4 Unk_3BC;

    [FieldOffset(0x3CC)]
    public float Unk_3CC;
}
