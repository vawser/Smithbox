using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::IvInfoRepositoryImp</summary>
[GameClass("CS::IvInfoRepositoryImp", Vtable = 0x2B763C8, Size = 0xB8)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xB8)]
public unsafe struct IvInfoRepository
{
    [FieldOffset(0x0)] public nint Vtable;
    [FieldOffset(0xA8)] public ulong Unk_A8;
}
