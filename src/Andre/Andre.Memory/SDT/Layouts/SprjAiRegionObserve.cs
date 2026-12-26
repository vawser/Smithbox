using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>NS_SPRJ::SprjAiRegionObserve. A map region an AI script watches.</summary>
[GameClass("NS_SPRJ::SprjAiRegionObserve", Vtable = 0x29457C0, Size = 0x20)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x20)]
public unsafe struct SprjAiRegionObserve
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>Number the script gave the area.</summary>
    [FieldOffset(0x8)]
    [Source("59BE60 and the other makers search it; AI Lua IsInsideObserve (59E390) finds the area by it")]
    public byte Slot;

    /// <summary>1 area around a target, 2 map region, 3 sphere at a dummy point, 4 area at a dummy point.</summary>
    [FieldOffset(0xC)]
    [Source("59BE60 stores 1, 59C220 stores 2, 59C930 stores 3, 59C8C0 stores 4")]
    public int Kind;

    /// <summary>A target is in the area.</summary>
    [FieldOffset(0x10)]
    [Source("AI Lua IsInsideObserve (59E390) returns it")]
    public bool IsInside;

    /// <summary>A target was in the area in the last frame.</summary>
    [FieldOffset(0x11)]
    [Source("AI Lua GetInterruptStatus (59DE20) compares it with IsInside")]
    public bool WasInside;

    /// <summary>AI target number that is looked for in the region.</summary>
    [FieldOffset(0x18)]
    [Source("59C980 stores it, 59E440 hands it to the test 6068F0; -2 for none")]
    public int ObservedTarget;

    /// <summary>Entity ID of the region.</summary>
    [FieldOffset(0x1C)]
    [Source("6068F0 hands it to 678380, which looks the region up in SprjEventRegionManImplement (6D35D0); 59E440 does nothing below 0")]
    public int RegionEntityId;
}
