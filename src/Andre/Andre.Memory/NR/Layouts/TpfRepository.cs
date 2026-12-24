using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::TpfRepositoryImp. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("CS::TpfRepositoryImp", Vtable = 0x2C95850)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xA8)]
public unsafe struct TpfRepository
{
    [FieldOffset(0x0)] public nint Vtable;
    [FieldOffset(0xA0)] public ulong Unk_A0;
}
