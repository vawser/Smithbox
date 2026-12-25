using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>CS::CSChrProxyListener. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("CS::CSChrProxyListener")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x38)]
public unsafe struct CSChrProxyListener
{
    /// <summary>Not named yet. Seen: points to an object: reads its +E0 (UInt64); returned by 8CA190; returned by 8C7980.</summary>
    [FieldOffset(0x0)]
    public ulong Unk_0;

    /// <summary>First node of the list of touched objects: the object and the next node.</summary>
    [FieldOffset(0x28)]
    [Source("8C3A10 stores the new node when the list is empty")]
    public nint FirstTouched;

    /// <summary>Last node of the list of touched objects.</summary>
    [FieldOffset(0x30)]
    [Source("8C3A10 hangs the new node behind it")]
    public nint LastTouched;
}
