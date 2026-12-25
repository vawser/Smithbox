using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::CSFileRepository. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("CS::CSFileRepository", Vtable = 0x2BDC7E8)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x230)]
public unsafe struct CSFileRepository
{
    [FieldOffset(0x0)]
    public FD4FileRepository Base;

    /// <summary>Not named yet. Seen: set to 0.</summary>
    [FieldOffset(0x218)]
    public ulong Unk_218;

    /// <summary>Not named yet. Seen: set to 0.</summary>
    [FieldOffset(0x220)]
    public ulong Unk_220;

    /// <summary>Not named yet. Seen: set to 0.</summary>
    [FieldOffset(0x228)]
    public ulong Unk_228;
}
