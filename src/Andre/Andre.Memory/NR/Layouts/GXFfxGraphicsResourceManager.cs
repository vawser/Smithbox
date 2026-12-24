using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>GXFFX::GXFfxGraphicsResourceManager. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("GXFFX::GXFfxGraphicsResourceManager")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x168)]
public unsafe struct GXFfxGraphicsResourceManager
{
    [FieldOffset(0x0)]
    public ulong Unk_0;

    [FieldOffset(0x20)]
    public ulong Unk_20;

    [FieldOffset(0x28)]
    public ulong Unk_28;

    [FieldOffset(0x50)]
    public ulong Unk_50;

    [FieldOffset(0x58)]
    public ulong Unk_58;

    [FieldOffset(0x78)]
    public ulong Unk_78;

    [FieldOffset(0x90)]
    public ulong Unk_90;

    [FieldOffset(0x98)]
    public ulong Unk_98;

    [FieldOffset(0xB0)]
    public ulong Unk_B0;

    [FieldOffset(0xB8)]
    public ulong Unk_B8;

    /// <summary>vtable of an embedded DLUT::DLNonCopyable, whose own fields aren't traced</summary>
    [FieldOffset(0xD0)]
    public nint DLNonCopyable;

    [FieldOffset(0x130)]
    public ulong Unk_130;

    [FieldOffset(0x138)]
    public ulong Unk_138;

    [FieldOffset(0x160)]
    public ulong Unk_160;
}
