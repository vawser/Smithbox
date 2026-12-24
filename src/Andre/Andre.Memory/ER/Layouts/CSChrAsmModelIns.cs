using System.Numerics;
using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::CSChrAsmModelIns</summary>
[GameClass("CS::CSChrAsmModelIns", Vtable = 0x2B37A70, Size = 0x370)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x370)]
public unsafe struct CSChrAsmModelIns
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0x8)]
    public ulong Unk_8;

    [FieldOffset(0x18)]
    public ulong Unk_18;

    [FieldOffset(0x20)]
    public uint Unk_20;

    [FieldOffset(0x28)]
    public ulong Unk_28;

    [FieldOffset(0x38)]
    public ulong Unk_38;

    /// <summary>Points to a CS::CSFD4LocationChrAsmMdlDmypolyProxy</summary>
    [FieldOffset(0x100)]
    public nint CSFD4LocationChrAsmMdlDmypolyProxy;

    [FieldOffset(0x1D8)]
    public ulong Unk_1D8;

    [FieldOffset(0x300)]
    public ulong Unk_300;

    [FieldOffset(0x310)]
    public ulong Unk_310;

    [FieldOffset(0x318)]
    public nint Unk_318;

    [FieldOffset(0x32C)]
    public Vector4 Unk_32C;

    [FieldOffset(0x34C)]
    public float Unk_34C;
}
