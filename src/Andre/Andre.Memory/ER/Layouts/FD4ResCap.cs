using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>FD4::FD4ResCap. A loaded resource, shared by reference count</summary>
[GameClass("FD4::FD4ResCap", Size = 0x78)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x78)]
public unsafe struct FD4ResCap
{
    /// <summary>Not named yet. Seen: points to a table of 2-byte steps (UInt16); compared with the result of 25206C4; points to an object: reads its +0 (UInt64).</summary>
    [FieldOffset(0x18)]
    public ulong Unk_18;

    /// <summary>Not named yet. Seen: compared with 8.</summary>
    [FieldOffset(0x30)]
    public ulong Unk_30;

    /// <summary>Number of users of the resource</summary>
    [FieldOffset(0x58)]
    [Source("raised on look-up, lowered on release; the resource is freed at 0")]
    public int RefCount;
}
