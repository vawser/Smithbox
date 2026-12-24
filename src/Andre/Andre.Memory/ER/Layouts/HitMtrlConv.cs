using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>HitMtrlConv</summary>
[GameClass("HitMtrlConv", Vtable = 0x2A5E010, Size = 0x10)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x10)]
public unsafe struct HitMtrlConv
{
    [FieldOffset(0x0)] public nint Vtable;
    [FieldOffset(0x8)] public CSHitMtrlMan* HitMtrlMan;
}
