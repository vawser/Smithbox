using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>NS_SPRJ::SprjEventCorpseInfo. Items on corpses that an event waits for.</summary>
[GameClass("NS_SPRJ::SprjEventCorpseInfo", Vtable = 0x29918D8, Size = 0xA8)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xA8)]
public unsafe struct SprjEventCorpseInfo
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>Event ID in the lower half and the ID of the item on the ground in the upper half.</summary>
    [FieldOffset(0x8)]
    [Source("6D8650 runs the Lua event when the item was taken")]
    public fixed long Corpses[20];
}
