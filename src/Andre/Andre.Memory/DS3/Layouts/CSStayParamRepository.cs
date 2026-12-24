using System.Runtime.InteropServices;

namespace Andre.Memory.DS3;

/// <summary>NS_SPRJ::CSStayParamRepositoryImp</summary>
[GameClass("NS_SPRJ::CSStayParamRepositoryImp", Vtable = 0x2986E98, Size = 0xB8)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xB8)]
public unsafe struct CSStayParamRepository
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0x60)]
    public ulong Unk_60;

    [FieldOffset(0x68)]
    public ulong Unk_68;
}
