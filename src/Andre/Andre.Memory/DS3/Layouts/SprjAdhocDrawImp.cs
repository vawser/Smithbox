using System.Runtime.InteropServices;

namespace Andre.Memory.DS3;

/// <summary>NS_SPRJ::SprjAdhocDrawImp</summary>
[GameClass("NS_SPRJ::SprjAdhocDrawImp", Vtable = 0x29598D0, Size = 0x10)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x10)]
public unsafe struct SprjAdhocDrawImp
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0x8)]
    public AdhocTextScreen* AdhocTextScreen;
}
