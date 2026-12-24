using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::WorldMapPinDataList&lt;CS::WorldMapPointPinData *&gt;. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("CS::WorldMapPinDataList<CS::WorldMapPointPinData *>", Vtable = 0x2C4A510)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x48)]
public unsafe struct WorldMapPinDataList_WorldMapPointPinData
{
    [FieldOffset(0x0)]
    public WorldMapPinDataListBase Base;
}
