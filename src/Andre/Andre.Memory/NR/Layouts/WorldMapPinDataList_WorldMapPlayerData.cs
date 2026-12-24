using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::WorldMapPinDataList&lt;CS::WorldMapPlayerData *&gt;. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("CS::WorldMapPinDataList<CS::WorldMapPlayerData *>", Vtable = 0x2C4A4D8)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x48)]
public unsafe struct WorldMapPinDataList_WorldMapPlayerData
{
    [FieldOffset(0x0)]
    public WorldMapPinDataListBase Base;
}
