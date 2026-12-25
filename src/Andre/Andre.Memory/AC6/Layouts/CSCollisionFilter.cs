using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>CS::CSCollisionFilter</summary>
[GameClass("CS::CSCollisionFilter", Vtable = 0x3AC9100, Size = 0x828)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x828)]
public unsafe struct CSCollisionFilter
{
    [FieldOffset(0x0)]
    public hkReferencedObject Base;
}
