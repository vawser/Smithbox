using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>GXSR::GXSLODBillboardTexProjectionOperator</summary>
[GameClass("GXSR::GXSLODBillboardTexProjectionOperator", Vtable = 0x305C778, Size = 0x1E0)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x1E0)]
public unsafe struct GXSLODBillboardTexProjectionOperator
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>vtable of an embedded GXSR::GXSLODItem, whose own fields aren't traced</summary>
    [FieldOffset(0x10)]
    public nint GXSLODItem;

    [FieldOffset(0x68)]
    public ulong Unk_68;

    [FieldOffset(0x70)]
    public ulong Unk_70;

    [FieldOffset(0x88)]
    public ulong Unk_88;

    [FieldOffset(0x90)]
    public ulong Unk_90;

    [FieldOffset(0x98)]
    public ulong Unk_98;

    [FieldOffset(0xA0)]
    public ulong Unk_A0;

    [FieldOffset(0x100)]
    public ulong Unk_100;

    [FieldOffset(0x108)]
    public ulong Unk_108;

    [FieldOffset(0x160)]
    public ulong Unk_160;

    [FieldOffset(0x168)]
    public ulong Unk_168;

    [FieldOffset(0x190)]
    public ulong Unk_190;

    [FieldOffset(0x1C0)]
    public ulong Unk_1C0;

    [FieldOffset(0x1C8)]
    public ulong Unk_1C8;
}
