using System.Numerics;
using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>What NS_SPRJ::SprjWorldAiManagerImp+2A00 points to at 0x800. It has no vtable, so the game doesn't tell its name. A region that tells watching AIs when their character enters or leaves it.</summary>
[GameClass("NS_SPRJ::SprjWorldAiManagerImp+2A00+800", Size = 0x40)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x40)]
public unsafe struct AiTriggerRegion
{
    [FieldOffset(0x0)]
    [Source("5E7280 stores the handle of the character whose script registers the region")]
    public int OwnerHandle;

    [FieldOffset(0x4)]
    [Source("6427F0 searches the category with it")]
    public int Category;

    /// <summary>Number of the region within its category.</summary>
    [FieldOffset(0x8)]
    [Source("third part of the key made by 5E7280 from the script's second number; AI Lua GetInvadeTriggerRegionUnitID")]
    public int UnitId;

    /// <summary>Seconds until the region is removed.</summary>
    [FieldOffset(0xC)]
    [Source("6424C0 counts it down, 643250 removes the region when it reaches 0")]
    public float RemainingTime;

    /// <summary>0 sphere, 1 cylinder.</summary>
    [FieldOffset(0x10)]
    [Source("6424F0 tests a sphere for 0 and a cylinder for 1")]
    public int Shape;

    /// <summary>Middle of the region, for a cylinder the middle of its bottom.</summary>
    [FieldOffset(0x20)]
    [Source("6424F0 measures the distance from it; the bottom of a cylinder")]
    public Vector4 Center;

    /// <summary>In metres.</summary>
    [FieldOffset(0x30)]
    [Source("6424F0 compares the distance with it")]
    public float Radius;

    /// <summary>Height of a cylinder in metres, 0 for a sphere.</summary>
    [FieldOffset(0x34)]
    [Source("6424F0 adds it to the height of the centre for a cylinder")]
    public float Height;
}
