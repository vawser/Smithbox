using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>NS_SPRJ::DbgRemoteImp. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("NS_SPRJ::DbgRemoteImp")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x20)]
public unsafe struct DbgRemoteImp
{
    /// <summary>Not named yet. Seen: passed as rcx to 26225D0; tested for 0.</summary>
    [FieldOffset(0x8)]
    public ulong Unk_8;

    /// <summary>Not named yet. Seen: passed as rcx to 1147B60; tested for 0.</summary>
    [FieldOffset(0x10)]
    public ulong Unk_10;

    /// <summary>Not named yet. Seen: passed as rcx to 1145660; tested for 0.</summary>
    [FieldOffset(0x18)]
    public ulong Unk_18;
}
