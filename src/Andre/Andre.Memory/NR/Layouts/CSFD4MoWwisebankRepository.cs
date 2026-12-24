using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::CSFD4MoWwisebankRepositoryImp. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("CS::CSFD4MoWwisebankRepositoryImp", Vtable = 0x2CB93D0)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x208)]
public unsafe struct CSFD4MoWwisebankRepository
{
    [FieldOffset(0x0)] public nint Vtable;
    [FieldOffset(0xA0)] public ulong Unk_A0;
    [FieldOffset(0xA8)] public ulong Unk_A8;
    [FieldOffset(0xB8)] public ulong Unk_B8;
    [FieldOffset(0xC0)] public ulong Unk_C0;
    [FieldOffset(0xD0)] public DLNonCopyable DLNonCopyable;
}
