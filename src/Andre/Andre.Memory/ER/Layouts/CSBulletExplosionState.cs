using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::CSBulletExplosionState</summary>
[GameClass("CS::CSBulletExplosionState", Vtable = 0x2A2A480, Size = 0x28)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x28)]
public unsafe struct CSBulletExplosionState
{
    [FieldOffset(0x0)]
    public CSBulletState Base;
}
