using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::MtdRepositoryImp. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("CS::MtdRepositoryImp", Vtable = 0x2C935A8)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xA8)]
public unsafe struct MtdRepository
{
    [FieldOffset(0x0)] public nint Vtable;
    [FieldOffset(0xA0)] public ulong Unk_A0;
}
