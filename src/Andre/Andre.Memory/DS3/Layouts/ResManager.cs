using System.Runtime.InteropServices;

namespace Andre.Memory.DS3;

/// <summary>NS_SPRJ::ResManagerImp</summary>
[GameClass("NS_SPRJ::ResManagerImp", Vtable = 0x298B000, Size = 0x130)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x130)]
public unsafe struct ResManager
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0x128)]
    public ulong Unk_128;
}
