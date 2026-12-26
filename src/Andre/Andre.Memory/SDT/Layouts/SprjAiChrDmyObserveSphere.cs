using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>NS_SPRJ::SprjAiChrDmyObserveSphere. A sphere fixed to a dummy point of the AI's character, from AI Lua AddObserveChrDmySphere.</summary>
[GameClass("NS_SPRJ::SprjAiChrDmyObserveSphere", Vtable = 0x29457E0, Size = 0x28)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x28)]
public unsafe struct SprjAiChrDmyObserveSphere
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

    /// <summary>AI target number that is looked for in the sphere.</summary>
    [FieldOffset(0x18)]
    [Source("59C930 stores it; -2 for none")]
    public int ObservedTarget;

    /// <summary>Radius in metres.</summary>
    [FieldOffset(0x1C)]
    [Source("inferred: 59C930 stores the only distance of the sphere, 59D8E0 draws it with it")]
    public float Radius;

    /// <summary>Dummy point the sphere is attached to.</summary>
    [FieldOffset(0x20)]
    [Source("59E420 hands it to 606830, which asks the character for the place of that dummy point")]
    public byte DmyPolyId;
}
