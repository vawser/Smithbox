using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::CSCharacterProxyHitsCollector. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("CS::CSCharacterProxyHitsCollector", Vtable = 0x2B96558)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x50C)]
public unsafe struct CSCharacterProxyHitsCollector
{
    [FieldOffset(0x0)]
    public CSLimitedHitsCollector Base;

    /// <summary>Not named yet. Seen: set to 7F7FFFEEh.</summary>
    [FieldOffset(0x4E0)]
    public float Unk_4E0;

    /// <summary>Not named yet. Seen: and FFFFFFh; set to FFFFFFh.</summary>
    [FieldOffset(0x508)]
    public uint Unk_508;
}
