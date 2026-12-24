using System.Runtime.InteropServices;

namespace Andre.Memory.DS3;

/// <summary>NS_SPRJ::OnavRepositoryImp</summary>
[GameClass("NS_SPRJ::OnavRepositoryImp", Vtable = 0x2986860, Size = 0x90)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x90)]
public unsafe struct OnavRepository
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0x88)]
    public ulong Unk_88;
}
