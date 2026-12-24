using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::FontRepositoryImp</summary>
[GameClass("CS::FontRepositoryImp", Vtable = 0x2B75348, Size = 0xA0)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xA0)]
public unsafe struct FontRepository
{
    [FieldOffset(0x0)]
    public FD4ResCap Base;
}
