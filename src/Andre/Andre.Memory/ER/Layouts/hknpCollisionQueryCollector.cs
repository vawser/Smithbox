using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>hknpCollisionQueryCollector. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("hknpCollisionQueryCollector", Vtable = 0x2A3BF88)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x40)]
public unsafe struct hknpCollisionQueryCollector
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>Not named yet. Seen: set to a pointer to hknpCharacterProxyInternals::QueryCollector+40; set to a pointer to CS::CSExtraShapeHitsCollector+50; set to a pointer to CS::CSAllHitsCollectorForMapHitEvent+50.</summary>
    [FieldOffset(0x30)]
    public ulong Unk_30;

    /// <summary>Not named yet. Seen: and 2f; tested for 0; set to 80000000h.</summary>
    [FieldOffset(0x3C)]
    public uint Unk_3C;
}
