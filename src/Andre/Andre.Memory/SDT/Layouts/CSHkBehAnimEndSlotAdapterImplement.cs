using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>NS_SPRJ::CSHkBehAnimEndSlotAdapterImplement. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("NS_SPRJ::CSHkBehAnimEndSlotAdapterImplement")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x8)]
public unsafe struct CSHkBehAnimEndSlotAdapterImplement
{
    /// <summary>Tells the character that the animation in a slot has ended</summary>
    [FieldOffset(0x0)]
    [Source("1042480 sets it to B42230, which marks the slot in the character's data; FE8DB0 calls it")]
    public nint AnimEndCallback;
}
