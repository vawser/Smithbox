using System.Runtime.InteropServices;

namespace Andre.Memory.DS3;

/// <summary>NS_SPRJ::SprjEventMultiWallCtrl</summary>
[GameClass("NS_SPRJ::SprjEventMultiWallCtrl", Vtable = 0x278DD58, Size = 0x10)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x10)]
public unsafe struct SprjEventMultiWallCtrl
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0x8)]
    public uint Unk_8;
}
