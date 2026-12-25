using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>GXSR::GXDecalManager. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("GXSR::GXDecalManager")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x478)]
public unsafe struct GXDecalManager
{
    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 68; points to an object: calls its virtual 48.</summary>
    [FieldOffset(0x20)]
    public ulong Unk_20;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); add 8.</summary>
    [FieldOffset(0x80)]
    public ulong Unk_80;

    /// <summary>Not named yet. Seen: compared with a calculation with GXSR::GXDecalManager+80; compared with GXSR::GXDecalManager+80.</summary>
    [FieldOffset(0x88)]
    public ulong Unk_88;

    /// <summary>Not named yet. Seen: set to a new object of 8h bytes; points to an object: reads its +0 (UInt64); points to an object: calls its virtual 10.</summary>
    [FieldOffset(0x98)]
    public ulong Unk_98;

    /// <summary>Not named yet. Seen: address passed as rdx to 1B8E420; passed as rcx to 1C46DA0; tested for 0.</summary>
    [FieldOffset(0x370)]
    public ulong Unk_370;

    /// <summary>Not named yet. Seen: passed as rcx to 2695B00; tested for 0; set to 0.</summary>
    [FieldOffset(0x390)]
    public ulong Unk_390;

    /// <summary>Not named yet. Seen: passed as rcx to 2695B00; tested for 0; set to 0.</summary>
    [FieldOffset(0x398)]
    public ulong Unk_398;

    /// <summary>Not named yet. Seen: used in add with GXSR::GXDecalManager+3A0; add GXSR::GXDecalManager+3A0; shl 3.</summary>
    [FieldOffset(0x3A0)]
    public uint Unk_3A0;

    /// <summary>vtable of an embedded DLUT::DLNonCopyable, whose own fields aren't traced</summary>
    [FieldOffset(0x3E0)]
    public nint DLNonCopyable;

    /// <summary>vtable of an embedded DLUT::DLNonCopyable, whose own fields aren't traced</summary>
    [FieldOffset(0x410)]
    public nint DLNonCopyable_410;

    /// <summary>vtable of an embedded DLUT::DLNonCopyable, whose own fields aren't traced</summary>
    [FieldOffset(0x440)]
    public nint DLNonCopyable_440;

    /// <summary>Not named yet. Seen: points to an object: calls its virtual 10; points to an object: reads its +0 (UInt64); passed as rcx to 11D620.</summary>
    [FieldOffset(0x470)]
    public ulong Unk_470;
}
