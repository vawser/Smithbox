using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>NS_SPRJ::FfxRepositoryImp</summary>
[GameClass("NS_SPRJ::FfxRepositoryImp", Vtable = 0x2B8F580, Size = 0x98)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x98)]
public unsafe struct FfxRepository
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0x90)]
    public ulong Unk_90;
}
