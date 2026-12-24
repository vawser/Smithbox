using System.Runtime.InteropServices;

namespace Andre.Memory.DS3;

/// <summary>NS_SPRJ::CSHkThreadLocalProcess</summary>
[GameClass("NS_SPRJ::CSHkThreadLocalProcess", Vtable = 0x2971930, Size = 0x3C0)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x3C0)]
public unsafe struct CSHkThreadLocalProcess
{
    [FieldOffset(0x0)]
    public FD4TaskThreadLocalProcess Base;
}
