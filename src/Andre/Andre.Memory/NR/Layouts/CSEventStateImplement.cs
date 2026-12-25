using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::CSEventStateImplement. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("CS::CSEventStateImplement")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x8)]
public unsafe struct CSEventStateImplement
{
    /// <summary>Not named yet. Seen: compared with 0; returned by 5B61D0; set to argument rdx.</summary>
    [FieldOffset(0x0)]
    public ulong Unk_0;
}
