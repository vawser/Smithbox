using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::MtdRepositoryImp</summary>
[GameClass("CS::MtdRepositoryImp", Vtable = 0x2B78868, Size = 0xB8)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xB8)]
public unsafe struct MtdRepository
{
    [FieldOffset(0x0)] public nint Vtable;
    [FieldOffset(0xA8)] public ulong Unk_A8;
}
