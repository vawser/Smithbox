using System.Runtime.InteropServices;

namespace Andre.Memory.DS3;

/// <summary>NS_SPRJ::CSGparamRepositoryImp</summary>
[GameClass("NS_SPRJ::CSGparamRepositoryImp", Vtable = 0x294ECB0, Size = 0xA8)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xA8)]
public unsafe struct CSGparamRepository
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0x60)]
    public ulong Unk_60;

    [FieldOffset(0x70)]
    public ulong Unk_70;

    [FieldOffset(0xA0)]
    public ulong Unk_A0;
}
