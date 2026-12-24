using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>NS_SPRJ::CSGparamRepositoryImp</summary>
[GameClass("NS_SPRJ::CSGparamRepositoryImp", Vtable = 0x2B54118, Size = 0xB0)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xB0)]
public unsafe struct CSGparamRepository
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0x68)]
    public ulong Unk_68;

    [FieldOffset(0x70)]
    public ulong Unk_70;
}
