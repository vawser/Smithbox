using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>SaveLoad2::SLSessionRunnable</summary>
[GameClass("SaveLoad2::SLSessionRunnable", Vtable = 0x419B120, Size = 0x28)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x28)]
public unsafe struct SLSessionRunnable
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>Not named yet. Seen: passed as rcx to 2EFC710; set through 2F05950 to argument rcx, by 2EFC900; set to argument rdx.</summary>
    [FieldOffset(0x8)]
    public ulong Unk_8;

    /// <summary>Not named yet. Seen: points to a table of 1-byte steps (UInt16); is an index into a table; returned by 2F05A20 virtual SaveLoad2::SLSessionRunnable[0].</summary>
    [FieldOffset(0x10)]
    public byte Unk_10;

    /// <summary>vtable of an embedded DLUT::DLNonCopyable, whose own fields aren't traced</summary>
    [FieldOffset(0x18)]
    public nint DLNonCopyable;
}
