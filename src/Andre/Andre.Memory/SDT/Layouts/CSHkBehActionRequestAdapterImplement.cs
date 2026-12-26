using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>NS_SPRJ::CSHkBehActionRequestAdapterImplement. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("NS_SPRJ::CSHkBehActionRequestAdapterImplement")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x8)]
public unsafe struct CSHkBehActionRequestAdapterImplement
{
    /// <summary>Passes an action request from the behavior to the character</summary>
    [FieldOffset(0x0)]
    [Source("1042480 sets it to B2BBD0, which stores the request in the action request module; FE70D0 calls it")]
    public nint RequestCallback;
}
