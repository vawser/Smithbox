using System.Runtime.InteropServices;

namespace Andre.Memory.DS3;

/// <summary>NS_SPRJ::RumblebndRepositoryImp</summary>
[GameClass("NS_SPRJ::RumblebndRepositoryImp", Vtable = 0x298B230, Size = 0x90)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x90)]
public unsafe struct RumblebndRepository
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0x88)]
    public ulong Unk_88;
}
