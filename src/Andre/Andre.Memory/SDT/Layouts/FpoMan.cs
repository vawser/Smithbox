using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>NS_SPRJ::FpoManImp</summary>
[GameClass("NS_SPRJ::FpoManImp", Vtable = 0x2B8F928, Size = 0x90)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x90)]
public unsafe struct FpoMan
{
    [FieldOffset(0x0)]
    public FD4ResCap Base;
}
