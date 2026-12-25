using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>GXBS::GXOutlineFilter. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("GXBS::GXOutlineFilter")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x10)]
public unsafe struct GXOutlineFilter
{
    [FieldOffset(0x0)]
    public ulong Unk_0;

    /// <summary>Not named yet. Seen: passed as rcx to 25E0840.</summary>
    [FieldOffset(0x8)]
    public ulong Unk_8;
}
