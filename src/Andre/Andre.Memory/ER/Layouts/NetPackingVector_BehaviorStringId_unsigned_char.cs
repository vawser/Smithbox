using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::NetPackingVector&lt;CS::BehaviorStringId,unsigned char&gt;. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("CS::NetPackingVector<CS::BehaviorStringId,unsigned char>", Vtable = 0x2A4D3A0)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x20)]
public unsafe struct NetPackingVector_BehaviorStringId_unsigned_char
{
    [FieldOffset(0x0)]
    public NetPackingContainer_DLVector_BehaviorStringId_DLConsecutiveMemoryConta Base;
}
