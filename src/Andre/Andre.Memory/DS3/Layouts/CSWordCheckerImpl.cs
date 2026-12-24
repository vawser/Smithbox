using System.Runtime.InteropServices;

namespace Andre.Memory.DS3;

/// <summary>NS_SPRJ::CSWordCheckerImpl</summary>
[GameClass("NS_SPRJ::CSWordCheckerImpl", Vtable = 0x29750D8, Size = 0x18)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x18)]
public unsafe struct CSWordCheckerImpl
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0x8)]
    public CSWordCheckerImpl_8* Unk_8;

    [FieldOffset(0x10)]
    public ulong Unk_10;
}
