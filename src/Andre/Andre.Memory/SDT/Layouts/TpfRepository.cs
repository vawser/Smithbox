using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>NS_SPRJ::TpfRepositoryImp</summary>
[GameClass("NS_SPRJ::TpfRepositoryImp", Vtable = 0x2B5DBD8, Size = 0x98)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x98)]
public unsafe struct TpfRepository
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0x90)]
    public ulong Unk_90;
}
