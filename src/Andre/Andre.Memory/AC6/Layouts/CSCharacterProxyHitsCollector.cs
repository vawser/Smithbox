using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>CS::CSCharacterProxyHitsCollector</summary>
[GameClass("CS::CSCharacterProxyHitsCollector", Vtable = 0x3AC4EE0, Size = 0x620)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x620)]
public unsafe struct CSCharacterProxyHitsCollector
{
    [FieldOffset(0x0)]
    public CSLimitedHitsCollector Base;

    /// <summary>Not named yet. Seen: passed as xmm0 to ED215; set to 7F7FFFEEh.</summary>
    [FieldOffset(0x4E0)]
    public float Unk_4E0;

    /// <summary>Not named yet. Seen: compared with 3; tested for 0; set to 0.</summary>
    [FieldOffset(0x610)]
    public uint Unk_610;
}
