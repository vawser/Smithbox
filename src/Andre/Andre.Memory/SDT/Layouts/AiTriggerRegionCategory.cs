using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>What NS_SPRJ::SprjWorldAiManagerImp+2A00 points to at 0x0. It has no vtable, so the game doesn't tell its name. The trigger regions of one category.</summary>
[GameClass("NS_SPRJ::SprjWorldAiManagerImp+2A00+0", Size = 0x4820)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x4820)]
public unsafe struct AiTriggerRegionCategory
{
    /// <summary>Slots of the regions in use.</summary>
    [FieldOffset(0x0)]
    [Source("643250 walks the first UsedCount entries")]
    public fixed int UsedSlots[256];

    /// <summary>Free slots.</summary>
    [FieldOffset(0x400)]
    [Source("643380 takes the last of them for a new region")]
    public fixed int FreeSlots[256];

    /// <summary>First of the 256 regions.</summary>
    [FieldOffset(0x800)]
    [Source("6431C0 builds 256 entries of 0x40 bytes from here")]
    public AiTriggerRegion FirstRegion;

    [FieldOffset(0x4800)]
    [Source("643380 counts it up, 643250 down when the time of a region is over")]
    public int UsedCount;

    [FieldOffset(0x4804)]
    [Source("643380 counts it down, 643250 up")]
    public int FreeCount;

    /// <summary>Category number the script registered the regions with.</summary>
    [FieldOffset(0x4810)]
    [Source("6427A0 and 6427F0 search the categories by it")]
    public int Category;
}
