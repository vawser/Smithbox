using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>NS_SPRJ::SprjBulletExplosionState</summary>
[GameClass("NS_SPRJ::SprjBulletExplosionState", Vtable = 0x2A6DF88, Size = 0x30)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x30)]
public unsafe struct SprjBulletExplosionState
{
    [FieldOffset(0x0)]
    public CSBulletState Base;
}
