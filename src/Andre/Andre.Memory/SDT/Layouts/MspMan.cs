using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>NS_SPRJ::MspManImp</summary>
[GameClass("NS_SPRJ::MspManImp", Vtable = 0x2B92520, Size = 0x90)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x90)]
public unsafe struct MspMan
{
    [FieldOffset(0x0)]
    public FD4ResCap Base;
}
