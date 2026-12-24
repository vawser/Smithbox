using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::CSGparamRepositoryImp</summary>
[GameClass("CS::CSGparamRepositoryImp", Vtable = 0x2B75878, Size = 0xB8)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xB8)]
public unsafe struct CSGparamRepository
{
    [FieldOffset(0x0)] public nint Vtable;
    [FieldOffset(0x78)] public ulong Unk_78;
    [FieldOffset(0x80)] public ulong Unk_80;
}
