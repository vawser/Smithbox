using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>NS_SPRJ::CSEventLayerManagerImp. Its size isn't known: the struct ends at the last field found. Event layer of each loaded map, set by the ceremony of the map (Ceremony.eventLayerId).</summary>
[GameClass("NS_SPRJ::CSEventLayerManagerImp")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x18)]
public unsafe struct CSEventLayerManager
{
    [FieldOffset(0x0)]
    [Source("map allocator")]
    public nint Allocator;

    /// <summary>Head of the map from map ID to event layer.</summary>
    [FieldOffset(0x8)]
    [Source("820870 stores Ceremony.eventLayerId under the map ID through C42BE0, 65FD80 looks it up for the events of the map")]
    public nint LayersHead;

    [FieldOffset(0x10)]
    [Source("map size beside its head")]
    public long LayerCount;
}
