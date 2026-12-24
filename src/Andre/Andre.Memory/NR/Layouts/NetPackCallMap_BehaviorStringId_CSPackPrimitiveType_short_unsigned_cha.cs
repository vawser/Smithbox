using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::NetPackCallMap&lt;CS::BehaviorStringId,CS::CSPackPrimitiveType&lt;short&gt;,unsigned char&gt;. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("CS::NetPackCallMap<CS::BehaviorStringId,CS::CSPackPrimitiveType<short>,unsigned char>", Vtable = 0x2C10200)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x20)]
public unsafe struct NetPackCallMap_BehaviorStringId_CSPackPrimitiveType_short_unsigned_cha
{
    [FieldOffset(0x0)]
    public NetPackingContainer_DLMap_BehaviorStringId_CSPackPrimitiveType_short_l Base;
}
