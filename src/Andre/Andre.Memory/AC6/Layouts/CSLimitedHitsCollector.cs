using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>CS::CSLimitedHitsCollector</summary>
[GameClass("CS::CSLimitedHitsCollector", Vtable = 0x3AC5DF8, Size = 0x4C0)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x4C0)]
public unsafe struct CSLimitedHitsCollector
{
    [FieldOffset(0x0)]
    public hknpAllHitsCollector Base;

    /// <summary>Not named yet. Seen: set to 40h.</summary>
    [FieldOffset(0x4B0)]
    public uint Unk_4B0;
}
