using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::CSBulletWaitState. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("CS::CSBulletWaitState", Vtable = 0x2C07B20)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x2C)]
public unsafe struct CSBulletWaitState
{
    [FieldOffset(0x0)]
    public CSBulletState Base;

    [FieldOffset(0x28)]
    public float Unk_28;
}
