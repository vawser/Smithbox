using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::CSBulletWaitState</summary>
[GameClass("CS::CSBulletWaitState", Vtable = 0x2A2C4C0, Size = 0x30)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x30)]
public unsafe struct CSBulletWaitState
{
    [FieldOffset(0x0)]
    public CSBulletState Base;

    /// <summary>Not named yet. Seen: set to 0.</summary>
    [FieldOffset(0x28)]
    public float Unk_28;
}
