using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>GXSR::GXSLODResourceMetaData. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("GXSR::GXSLODResourceMetaData", Vtable = 0x305C1A0)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x100)]
public unsafe struct GXSLODResourceMetaData
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0x58)]
    public ulong Unk_58;

    [FieldOffset(0x60)]
    public ulong Unk_60;

    [FieldOffset(0x78)]
    public ulong Unk_78;

    [FieldOffset(0x80)]
    public ulong Unk_80;

    [FieldOffset(0x98)]
    public ulong Unk_98;

    [FieldOffset(0xA0)]
    public ulong Unk_A0;

    [FieldOffset(0xB8)]
    public ulong Unk_B8;

    [FieldOffset(0xC0)]
    public ulong Unk_C0;

    [FieldOffset(0xF0)]
    public ulong Unk_F0;

    [FieldOffset(0xF8)]
    public ulong Unk_F8;
}
