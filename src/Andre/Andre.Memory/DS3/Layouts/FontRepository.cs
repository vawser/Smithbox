using System.Runtime.InteropServices;

namespace Andre.Memory.DS3;

/// <summary>NS_SPRJ::FontRepositoryImp</summary>
[GameClass("NS_SPRJ::FontRepositoryImp", Vtable = 0x294E828, Size = 0x318)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x318)]
public unsafe struct FontRepository
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0x88)]
    public DLDummySyncObject DLDummySyncObject;
}
