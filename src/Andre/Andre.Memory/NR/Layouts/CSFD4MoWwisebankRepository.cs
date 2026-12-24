using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::CSFD4MoWwisebankRepositoryImp. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("CS::CSFD4MoWwisebankRepositoryImp", Vtable = 0x2CB93D0)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x108)]
public unsafe struct CSFD4MoWwisebankRepository
{
    [FieldOffset(0x0)]
    public FD4ResCap Base;

    [FieldOffset(0xA0)]
    public ulong Unk_A0;

    [FieldOffset(0xA8)]
    public ulong Unk_A8;

    [FieldOffset(0xB8)]
    public ulong Unk_B8;

    [FieldOffset(0xC0)]
    public ulong Unk_C0;

    /// <summary>vtable of an embedded DLUT::DLNonCopyable, whose own fields aren't traced</summary>
    [FieldOffset(0xD0)]
    public nint DLNonCopyable;

    [FieldOffset(0x100)]
    public ulong Unk_100;
}
