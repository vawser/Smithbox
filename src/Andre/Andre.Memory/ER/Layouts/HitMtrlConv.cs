using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>HitMtrlConv. Gives physics the replaced ground material</summary>
[GameClass("HitMtrlConv", Vtable = 0x2A5E010, Size = 0x10)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x10)]
public unsafe struct HitMtrlConv
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>The manager with the table</summary>
    [FieldOffset(0x8)]
    [Source("constructor argument; its table is read")]
    public CSHitMtrlMan* HitMtrlMan;
}
