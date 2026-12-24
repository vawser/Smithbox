using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::HkxRepositoryImp. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("CS::HkxRepositoryImp", Vtable = 0x2C9FB48)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xB0)]
public unsafe struct HkxRepository
{
    [FieldOffset(0x0)] public nint Vtable;
    [FieldOffset(0xA8)] public ulong Unk_A8;
}
