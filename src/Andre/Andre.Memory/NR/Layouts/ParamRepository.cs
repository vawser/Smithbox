using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::ParamRepositoryImp. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("CS::ParamRepositoryImp", Vtable = 0x2CADC50)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xB0)]
public unsafe struct ParamRepository
{
    [FieldOffset(0x0)] public nint Vtable;
    [FieldOffset(0xA0)] public ulong Unk_A0;
    [FieldOffset(0xA8)] public ulong Unk_A8;
}
