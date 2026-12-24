using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>GXBS::GXYebisFilterBase. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("GXBS::GXYebisFilterBase")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x8)]
public unsafe struct GXYebisFilterBase
{
    [FieldOffset(0x0)]
    public ulong Unk_0;
}
