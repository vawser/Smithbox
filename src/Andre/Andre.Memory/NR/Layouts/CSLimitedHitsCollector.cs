using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::CSLimitedHitsCollector. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("CS::CSLimitedHitsCollector", Vtable = 0x2C9E660)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x4B4)]
public unsafe struct CSLimitedHitsCollector
{
    [FieldOffset(0x0)]
    public hknpAllHitsCollector Base;

    /// <summary>Not named yet. Seen: compared with hknpCollisionQueryCollector+38; set through D94F00 to CS::CsChrProxy+B8, by D954A0; set through D94F00 to 64h, by 4456F0.</summary>
    [FieldOffset(0x4B0)]
    public uint Unk_4B0;
}
