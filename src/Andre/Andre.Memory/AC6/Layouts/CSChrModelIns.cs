using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>CS::CSChrModelIns. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("CS::CSChrModelIns")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x20)]
public unsafe struct CSChrModelIns
{
    /// <summary>Not named yet. Seen: passed as rcx to 10F4ECD; add 18h.</summary>
    [FieldOffset(0x10)]
    public ulong Unk_10;

    /// <summary>Not named yet. Seen: returned by 10F5B00; passed as xmm0 to 292A3B0; passed as xmm0 to 10F61E0.</summary>
    [FieldOffset(0x18)]
    public ulong Unk_18;
}
