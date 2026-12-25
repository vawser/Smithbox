using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>FD4PerformanceManager. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("FD4PerformanceManager")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x1D68)]
public unsafe struct FD4PerformanceManager
{
    /// <summary>Not named yet. Seen: passed as rcx to 329F7C0; passed as rcx to 2921E60; tested for 0.</summary>
    [FieldOffset(0x8)]
    public ulong Unk_8;

    /// <summary>Not named yet. Seen: passed as rcx to 329F0E0; passed as rcx to 2921E60; tested for 0.</summary>
    [FieldOffset(0x10)]
    public ulong Unk_10;

    /// <summary>Not named yet. Seen: passed as rcx to 2921E60; tested for 0; set to 0.</summary>
    [FieldOffset(0x18)]
    public ulong Unk_18;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 68; address passed as rcx to 4C0091.</summary>
    [FieldOffset(0x1D48)]
    public ulong Unk_1D48;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); passed as r9 to 4C0091.</summary>
    [FieldOffset(0x1D50)]
    public ulong Unk_1D50;

    /// <summary>vtable of an embedded DLUT::DLNonCopyable, whose own fields aren't traced</summary>
    [FieldOffset(0x1D60)]
    public nint DLNonCopyable;
}
