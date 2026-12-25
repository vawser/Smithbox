using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::CSCharacterProxyHitsCollector. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("CS::CSCharacterProxyHitsCollector", Vtable = 0x2C9E538)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x531)]
public unsafe struct CSCharacterProxyHitsCollector
{
    [FieldOffset(0x0)]
    public CSLimitedHitsCollector Base;

    [FieldOffset(0x4E0)]
    public float Unk_4E0;

    /// <summary>Not named yet. Seen: and FFFFFFh.</summary>
    [FieldOffset(0x508)]
    public uint Unk_508;

    /// <summary>Not named yet. Seen: compared with 0.</summary>
    [FieldOffset(0x530)]
    public byte Unk_530;
}
