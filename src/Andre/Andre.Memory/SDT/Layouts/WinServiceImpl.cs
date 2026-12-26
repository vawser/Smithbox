using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>DLNW2D::WinServiceImpl</summary>
[GameClass("DLNW2D::WinServiceImpl", Vtable = 0x2EB3EA0, Size = 0x18)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x18)]
public unsafe struct WinServiceImpl
{
    [FieldOffset(0x0)]
    public ServiceImpl Base;
}
