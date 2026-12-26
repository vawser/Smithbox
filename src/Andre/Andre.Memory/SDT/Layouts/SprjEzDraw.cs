using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>NS_SPRJ::SprjEzDraw</summary>
[GameClass("NS_SPRJ::SprjEzDraw", Vtable = 0x2B69998, Size = 0x58)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x58)]
public unsafe struct SprjEzDraw
{
    [FieldOffset(0x0)]
    public FD4HkEzDraw Base;
}
