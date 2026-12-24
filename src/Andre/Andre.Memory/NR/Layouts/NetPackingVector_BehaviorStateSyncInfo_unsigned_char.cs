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

    [FieldOffset(0x30)]
    public ulong Unk_30;

    [FieldOffset(0x38)]
    public ulong Unk_38;

    [FieldOffset(0x40)]
    public ulong Unk_40;

    /// <summary>Behavior variables sent along with the states.</summary>
    [FieldOffset(0x50)]
    [Source("409050 gives it to the behavior of the other player's character")]
    public CSHkBehAllVariable Variables;
}
