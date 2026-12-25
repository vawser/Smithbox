using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::CSLimitedHitsCollector. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("CS::CSLimitedHitsCollector", Vtable = 0x2B968C8)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x4B4)]
public unsafe struct CSLimitedHitsCollector
{
    [FieldOffset(0x0)]
    public hknpAllHitsCollector Base;

    /// <summary>Not named yet. Seen: compared with hknpCollisionQueryCollector+38; set through C5B8C0 to CS::CsChrProxy+B8, by C5BFD0; set to argument rdx.</summary>
    [FieldOffset(0x4B0)]
    public uint Unk_4B0;
}
