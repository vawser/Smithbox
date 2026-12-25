using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::CSBulletExplosionState</summary>
[GameClass("CS::CSBulletExplosionState", Vtable = 0x2C074C8, Size = 0x28)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x28)]
public unsafe struct CSBulletExplosionState
{
    [FieldOffset(0x0)]
    public CSBulletState Base;

    /// <summary>Not named yet. Seen: compared with 0; set to 0; set to 1.</summary>
    [FieldOffset(0x20)]
    public byte Unk_20;
}
