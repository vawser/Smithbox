using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>FD4EzDrawManager. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("FD4EzDrawManager")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x20)]
public unsafe struct FD4EzDrawManager
{
    /// <summary>Not named yet. Seen: passed as r9 to 329BEE0; copied to another object; tested for 0.</summary>
    [FieldOffset(0x8)]
    public ulong Unk_8;

    /// <summary>Not named yet. Seen: points to a table of 8-byte steps (UInt64); tested for 0.</summary>
    [FieldOffset(0x10)]
    public ulong Unk_10;

    /// <summary>Not named yet. Seen: points to an object: reads its +8 (UInt64).</summary>
    [FieldOffset(0x18)]
    public ulong Unk_18;
}
