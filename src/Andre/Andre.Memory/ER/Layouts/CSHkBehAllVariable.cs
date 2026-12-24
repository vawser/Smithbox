using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::CSHkBehAllVariable. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("CS::CSHkBehAllVariable", Vtable = 0x2A38E38)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xC0)]
public unsafe struct CSHkBehAllVariable
{
    [FieldOffset(0x0)]
    public CSPackInheritList8 Base;

    /// <summary>vtable of an embedded CS::NetPackCallMap&lt;CS::BehaviorStringId,CS::CSPackPrimitiveType&lt;signed char&gt;,unsigned char&gt;, whose own fields aren't traced</summary>
    [FieldOffset(0x58)]
    public nint NetPackCallMap_BehaviorStringId_CSPackPrimitiveType_signed_char_unsign;

    /// <summary>vtable of an embedded CS::NetPackCallMap&lt;CS::BehaviorStringId,CS::CSPackPrimitiveType&lt;short&gt;,unsigned char&gt;, whose own fields aren't traced</summary>
    [FieldOffset(0x78)]
    public nint NetPackCallMap_BehaviorStringId_CSPackPrimitiveType_short_unsigned_cha;

    /// <summary>vtable of an embedded CS::NetPackCallMap&lt;CS::BehaviorStringId,CS::CSPackPrimitiveType&lt;int&gt;,unsigned char&gt;, whose own fields aren't traced</summary>
    [FieldOffset(0x98)]
    public nint NetPackCallMap_BehaviorStringId_CSPackPrimitiveType_int_unsigned_char;

    /// <summary>vtable of an embedded CS::NetPackCallMap&lt;CS::BehaviorStringId,CS::CSPackPrimitiveType&lt;float&gt;,unsigned char&gt;, whose own fields aren't traced</summary>
    [FieldOffset(0xB8)]
    public nint NetPackCallMap_BehaviorStringId_CSPackPrimitiveType_float_unsigned_cha;
}
