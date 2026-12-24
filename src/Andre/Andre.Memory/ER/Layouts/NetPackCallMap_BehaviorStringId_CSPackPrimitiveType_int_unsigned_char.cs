using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::NetPackCallMap&lt;CS::BehaviorStringId,CS::CSPackPrimitiveType&lt;int&gt;,unsigned char&gt;. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("CS::NetPackCallMap<CS::BehaviorStringId,CS::CSPackPrimitiveType<int>,unsigned char>", Vtable = 0x2A38DC0)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x20)]
public unsafe struct NetPackCallMap_BehaviorStringId_CSPackPrimitiveType_int_unsigned_char
{
    [FieldOffset(0x0)]
    public NetPackingContainer_DLMap_BehaviorStringId_CSPackPrimitiveType_int_les Base;
}
