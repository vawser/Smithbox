using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::NetPackingVector&lt;CS::BehaviorStateSyncInfo,unsigned char&gt;. Animation state of a character in the form that is sent to other players</summary>
[GameClass("CS::NetPackingVector<CS::BehaviorStateSyncInfo,unsigned char>", Vtable = 0x2C19AE0, Size = 0x130)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x130)]
public unsafe struct NetPackingVector_BehaviorStateSyncInfo_unsigned_char
{
    [FieldOffset(0x0)]
    public NetPackingContainer_DLVector_BehaviorStateSyncInfo_DLConsecutiveMemory Base;

    /// <summary>Behavior names sent along with the states.</summary>
    [FieldOffset(0x28)]
    [Source("vtable of an embedded CS::NetPackingVector<CS::BehaviorStringId,unsigned char>, whose own fields aren't traced")]
    public nint BehaviorEvents;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 68; address passed as rcx to 4F6EB0.</summary>
    [FieldOffset(0x30)]
    public ulong Unk_30;

    /// <summary>Not named yet. Seen: set to the result of 4F8070; is an index into a table; compared with CS::NetPackingVector&lt;CS::BehaviorStateSyncInfo,unsigned char&gt;+40.</summary>
    [FieldOffset(0x38)]
    public ulong Unk_38;

    /// <summary>Not named yet. Seen: changed by a calculation with itself (add 2); set to the result of 4F8070; compared with CS::NetPackingVector&lt;CS::BehaviorStateSyncInfo,unsigned char&gt;+38.</summary>
    [FieldOffset(0x40)]
    public ulong Unk_40;

    /// <summary>Behavior variables sent along with the states.</summary>
    [FieldOffset(0x50)]
    [Source("409050 gives it to the behavior of the other player's character")]
    public CSHkBehAllVariable Variables;
}
