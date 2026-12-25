using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>GXFFX::GXFfxGraphicsResourceManager. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("GXFFX::GXFfxGraphicsResourceManager")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x168)]
public unsafe struct GXFfxGraphicsResourceManager
{
    [FieldOffset(0x0)]
    public ulong Unk_0;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 68.</summary>
    [FieldOffset(0x20)]
    public ulong Unk_20;

    /// <summary>Not named yet. Seen: compared with 0.</summary>
    [FieldOffset(0x28)]
    public ulong Unk_28;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 68; passed as rcx to 1F41E50.</summary>
    [FieldOffset(0x50)]
    public ulong Unk_50;

    /// <summary>Not named yet. Seen: set to the result of 1F41E50; passed as rcx to 1F41E40; passed as rcx to 1F41EB0.</summary>
    [FieldOffset(0x58)]
    public ulong Unk_58;

    /// <summary>Not named yet. Seen: passed as r8 to 1F41EB0.</summary>
    [FieldOffset(0x78)]
    public ulong Unk_78;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 68; points to an object: calls its virtual 18.</summary>
    [FieldOffset(0x90)]
    public ulong Unk_90;

    /// <summary>Not named yet. Seen: copied to GXFFX::GXFfxGraphicsResourceManager+A0; tested for 0; set to 0.</summary>
    [FieldOffset(0x98)]
    public ulong Unk_98;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 68; points to an object: calls its virtual 18.</summary>
    [FieldOffset(0xB0)]
    public ulong Unk_B0;

    /// <summary>Not named yet. Seen: copied to GXFFX::GXFfxGraphicsResourceManager+C0; tested for 0; set to 0.</summary>
    [FieldOffset(0xB8)]
    public ulong Unk_B8;

    /// <summary>vtable of an embedded DLUT::DLNonCopyable, whose own fields aren't traced</summary>
    [FieldOffset(0xD0)]
    public nint DLNonCopyable;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 68; tested for 0.</summary>
    [FieldOffset(0x130)]
    public ulong Unk_130;

    /// <summary>Not named yet. Seen: tested for 0; set to 0.</summary>
    [FieldOffset(0x138)]
    public ulong Unk_138;

    /// <summary>Not named yet. Seen: tested for 0; set to 0.</summary>
    [FieldOffset(0x160)]
    public ulong Unk_160;
}
