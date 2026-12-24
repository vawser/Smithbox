using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::AnibndRepositoryImp. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("CS::AnibndRepositoryImp", Vtable = 0x2CA4FE8)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xA8)]
public unsafe struct AnibndRepository
{
    [FieldOffset(0x0)] public nint Vtable;
    [FieldOffset(0xA4)] public uint Unk_A4;
}
