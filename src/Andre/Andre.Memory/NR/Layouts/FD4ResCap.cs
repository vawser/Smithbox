using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>FD4::FD4ResCap. Its size isn't known: the struct ends at the last field found. A loaded resource, shared by reference count</summary>
[GameClass("FD4::FD4ResCap")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x5C)]
public unsafe struct FD4ResCap
{
    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); passed as r8 to virtual 10 of FD4::FD4ResCap; passed as r8 to virtual 8 of FD4::FD4ResCap.</summary>
    [FieldOffset(0x0)]
    public ulong Unk_0;

    /// <summary>Number of users of the resource</summary>
    [FieldOffset(0x58)]
    [Source("constructor 27F1DC0 clears it; the release in CC4C50 looks at it after the resource was given back")]
    public int RefCount;
}
