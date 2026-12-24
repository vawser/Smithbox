using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::CSWeatherLotRegionManImp. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("CS::CSWeatherLotRegionManImp")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x78)]
public unsafe struct CSWeatherLotRegionMan
{
    [FieldOffset(0x0)] public ulong Unk_0;
    [FieldOffset(0x8)] public ulong Unk_8;
    [FieldOffset(0x10)] public ulong Unk_10;
    [FieldOffset(0x18)] public ulong Unk_18;
    [FieldOffset(0x20)] public ulong Unk_20;
    [FieldOffset(0x50)] public CSEzVoidTask_CSEzTask EzVoidTask_CSEzTask;
}
