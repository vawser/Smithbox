using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>hknpAllHitsCollector. Its size isn't known: the struct ends at the last field found. Collects every hit of a ray or shape query.</summary>
[GameClass("hknpAllHitsCollector", Vtable = 0x3E1AC58)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x40)]
public unsafe struct hknpAllHitsCollector
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>The hits, one after the other.</summary>
    [FieldOffset(0x30)]
    [Source("20DD890 appends a hit of 70h bytes")]
    public nint Hits;

    /// <summary>Number of hits.</summary>
    [FieldOffset(0x38)]
    [Source("20DD890 counts it up")]
    public int HitCount;

    /// <summary>Room for hits; the top bits are Havok flags.</summary>
    [FieldOffset(0x3C)]
    [Source("20DD890 compares its low 30 bits with HitCount and makes the array larger")]
    public uint HitCapacity;
}
