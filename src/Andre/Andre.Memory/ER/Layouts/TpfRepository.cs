using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::TpfRepositoryImp</summary>
[GameClass("CS::TpfRepositoryImp", Vtable = 0x2B7C6B0, Size = 0xA8)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xA8)]
public unsafe struct TpfRepository
{
    [FieldOffset(0x0)] public nint Vtable;
    [FieldOffset(0xA0)] public ulong Unk_A0;
}
