using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>FD4::FD4ResCap. A loaded resource, shared by reference count</summary>
[GameClass("FD4::FD4ResCap", Size = 0x78)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x78)]
public unsafe struct FD4ResCap
{
    /// <summary>Number of users of the resource</summary>
    [FieldOffset(0x58)]
    [Source("raised on look-up, lowered on release; the resource is freed at 0")]
    public int RefCount;
}
