using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>DLCR2::RSResourceFileLoadEventQueue</summary>
[GameClass("DLCR2::RSResourceFileLoadEventQueue", Vtable = 0x32A3688, Size = 0xC8)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xC8)]
public unsafe struct RSResourceFileLoadEventQueue
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0x8)]
    public ulong Unk_8;

    [FieldOffset(0x10)]
    public ulong Unk_10;

    /// <summary>Not named yet. Seen: compared with 0; set to 0.</summary>
    [FieldOffset(0x3F)]
    public byte Unk_3F;

    /// <summary>vtable of an embedded DLUT::DLNonCopyable, whose own fields aren't traced</summary>
    [FieldOffset(0x40)]
    public nint DLNonCopyable;

    /// <summary>Not named yet. Seen: set to the result of 1F206F0; points to an object: reads its +0 (UInt64); points to an object: calls its virtual 68.</summary>
    [FieldOffset(0x70)]
    public ulong Unk_70;

    /// <summary>Not named yet. Seen: copied to DLCR2::RSResourceFileLoadEventQueue+80; compared with DLCR2::RSResourceFileLoadEventQueue+80; points to a table of 8-byte steps (UInt64).</summary>
    [FieldOffset(0x78)]
    public ulong Unk_78;

    /// <summary>Not named yet. Seen: compared with a calculation with DLCR2::RSResourceFileLoadEventQueue+78; compared with DLCR2::RSResourceFileLoadEventQueue+78; sub DLCR2::RSResourceFileLoadEventQueue+78.</summary>
    [FieldOffset(0x80)]
    public ulong Unk_80;

    /// <summary>vtable of an embedded DLUT::DLNonCopyable, whose own fields aren't traced</summary>
    [FieldOffset(0x90)]
    public nint DLNonCopyable_90;
}
