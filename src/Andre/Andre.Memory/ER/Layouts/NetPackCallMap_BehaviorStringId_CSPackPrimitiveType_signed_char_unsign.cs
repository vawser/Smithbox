using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::NetPackCallMap&lt;CS::BehaviorStringId,CS::CSPackPrimitiveType&lt;signed char&gt;,unsigned char&gt;. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("CS::NetPackCallMap<CS::BehaviorStringId,CS::CSPackPrimitiveType<signed char>,unsigned char>", Vtable = 0x2A38D20)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x20)]
public unsafe struct NetPackCallMap_BehaviorStringId_CSPackPrimitiveType_signed_char_unsign
{
    [FieldOffset(0x0)]
    public NetPackingContainer_DLMap_BehaviorStringId_CSPackPrimitiveType_signed Base;
}
