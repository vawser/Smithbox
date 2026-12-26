using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>NS_SPRJ::SprjFD4LocationEntity</summary>
[GameClass("NS_SPRJ::SprjFD4LocationEntity", Vtable = 0x2B4F308, Size = 0x68)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x68)]
public unsafe struct SprjFD4LocationEntity
{
    [FieldOffset(0x0)]
    public SprjFD4LocationPose Base;
}
