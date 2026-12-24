using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::CSBulletExplosionState. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("CS::CSBulletExplosionState", Vtable = 0x2C074C8)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x21)]
public unsafe struct CSBulletExplosionState
{
    [FieldOffset(0x0)]
    public CSBulletState Base;

    [FieldOffset(0x20)]
    public byte Unk_20;
}
