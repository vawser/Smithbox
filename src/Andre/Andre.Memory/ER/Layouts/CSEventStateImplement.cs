using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::CSEventStateImplement. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("CS::CSEventStateImplement")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xB0)]
public unsafe struct CSEventStateImplement
{
    /// <summary>Not named yet. Seen: returned by 58D9C0.</summary>
    [FieldOffset(0x0)]
    public byte Unk_0;

    /// <summary>Not named yet. Seen: returned by 58D9F0.</summary>
    [FieldOffset(0x2)]
    public byte Unk_2;

    /// <summary>Not named yet. Seen: passed as r8 to A1A750; tested for 0.</summary>
    [FieldOffset(0xA8)]
    public ulong Unk_A8;
}
