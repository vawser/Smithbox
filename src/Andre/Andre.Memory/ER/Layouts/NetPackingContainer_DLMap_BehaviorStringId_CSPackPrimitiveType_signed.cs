using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::NetPackingContainer&lt;DLUT::DLMap&lt;CS::BehaviorStringId,CS::CSPackPrimitiveType&lt;signed char&gt;,std::less&lt;CS::BehaviorStringId&gt;,DLUT::DLDistinctMemoryTraits&gt;,unsigned char,CS::ValueInsertAdapter,CS::CSMapCallablePackTraits&gt;. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("CS::NetPackingContainer<DLUT::DLMap<CS::BehaviorStringId,CS::CSPackPrimitiveType<signed char>,std::less<CS::BehaviorStringId>,DLUT::DLDistinctMemoryTraits>,unsigned char,CS::ValueInsertAdapter,CS::CSMapCallablePackTraits>", Vtable = 0x2A38CF8)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x20)]
public unsafe struct NetPackingContainer_DLMap_BehaviorStringId_CSPackPrimitiveType_signed
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0x10)]
    public ulong Unk_10;

    [FieldOffset(0x18)]
    public ulong Unk_18;
}
