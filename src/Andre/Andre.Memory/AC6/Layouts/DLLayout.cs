using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>DLLG::DLLayout</summary>
[GameClass("DLLG::DLLayout", Vtable = 0x404F4D0, Size = 0x48)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x48)]
public unsafe struct DLLayout
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 68; address passed as rcx to 2479D0.</summary>
    [FieldOffset(0x8)]
    public ulong Unk_8;

    /// <summary>Not named yet. Seen: returned by 299EAF0 sets up or destroys DLLG::DLLayout; returned by 29D1980 sets up or destroys DLLG::DLLayout; asked for through 299EAF0 by 36AE61D.</summary>
    [FieldOffset(0x10)]
    public ulong Unk_10;

    /// <summary>Not named yet. Seen: compared with 8; set to 7.</summary>
    [FieldOffset(0x28)]
    public ulong Unk_28;

    [FieldOffset(0x38)]
    public byte Unk_38;
}
