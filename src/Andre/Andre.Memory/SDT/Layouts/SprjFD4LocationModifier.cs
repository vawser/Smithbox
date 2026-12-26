using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>NS_SPRJ::SprjFD4LocationModifier</summary>
[GameClass("NS_SPRJ::SprjFD4LocationModifier", Vtable = 0x2B50A80, Size = 0x48)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x48)]
public unsafe struct SprjFD4LocationModifier
{
    [FieldOffset(0x0)]
    public SprjFD4LocationPose Base;
}
