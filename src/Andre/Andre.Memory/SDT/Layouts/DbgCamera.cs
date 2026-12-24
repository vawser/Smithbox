using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>NS_SPRJ::DbgCamera</summary>
[GameClass("NS_SPRJ::DbgCamera", Vtable = 0x29A9090, Size = 0x60)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x60)]
public unsafe struct DbgCamera
{
    [FieldOffset(0x0)]
    public SprjPersCam Base;
}
