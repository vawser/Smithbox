using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>GXBS::GXYebisFilterBase. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("GXBS::GXYebisFilterBase")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x8)]
public unsafe struct GXYebisFilterBase
{
    /// <summary>Not named yet. Seen: passed as r8 to virtual 0 of GXBS::GXYebisFilterBase.</summary>
    [FieldOffset(0x0)]
    public ulong Unk_0;
}
