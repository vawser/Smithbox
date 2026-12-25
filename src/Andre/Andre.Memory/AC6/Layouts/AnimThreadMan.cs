using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>AnimThreadMan. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("AnimThreadMan")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x9)]
public unsafe struct AnimThreadMan
{
    /// <summary>Not named yet. Seen: passed as r8 to virtual 0 of AnimThreadMan.</summary>
    [FieldOffset(0x0)]
    public ulong Unk_0;

    /// <summary>Not named yet. Seen: compared with 0; set to 0.</summary>
    [FieldOffset(0x8)]
    public byte Unk_8;
}
