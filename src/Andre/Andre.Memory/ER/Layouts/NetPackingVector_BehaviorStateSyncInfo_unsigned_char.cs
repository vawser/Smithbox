using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::NetPackingVector&lt;CS::BehaviorStateSyncInfo,unsigned char&gt;</summary>
[GameClass("CS::NetPackingVector<CS::BehaviorStateSyncInfo,unsigned char>", Vtable = 0x2A4D350, Size = 0x1A0)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x1A0)]
public unsafe struct NetPackingVector_BehaviorStateSyncInfo_unsigned_char
{
    [FieldOffset(0x0)]
    public NetPackingContainer_DLVector_BehaviorStateSyncInfo_DLConsecutiveMemory Base;

    /// <summary>vtable of an embedded CS::NetPackingVector&lt;CS::BehaviorStringId,unsigned char&gt;, whose own fields aren't traced</summary>
    [FieldOffset(0x28)]
    public nint NetPackingVector_BehaviorStringId_unsigned_char;

    [FieldOffset(0x30)]
    public ulong Unk_30;

    [FieldOffset(0x38)]
    public ulong Unk_38;

    [FieldOffset(0x50)]
    public CSHkBehAllVariable HkBehAllVariable;

    [FieldOffset(0x130)]
    public CSPackInheritList8 PackInheritList8;

    [FieldOffset(0x188)]
    public CSPackAdapter_unsigned_int PackAdapter_unsigned_int;
}
