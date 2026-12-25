using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::NetPackingVector&lt;CS::BehaviorStateSyncInfo,unsigned char&gt;. Animation state of a character in the form that is sent to other players</summary>
[GameClass("CS::NetPackingVector<CS::BehaviorStateSyncInfo,unsigned char>", Vtable = 0x2A4D350, Size = 0x1A0)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x1A0)]
public unsafe struct NetPackingVector_BehaviorStateSyncInfo_unsigned_char
{
    [FieldOffset(0x0)]
    public NetPackingContainer_DLVector_BehaviorStateSyncInfo_DLConsecutiveMemory Base;

    /// <summary>Behavior names sent along with the states.</summary>
    [FieldOffset(0x28)]
    [Source("vtable of an embedded CS::NetPackingVector<CS::BehaviorStringId,unsigned char>, whose own fields aren't traced")]
    public nint BehaviorEvents;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 68; points to an object: calls its virtual 8.</summary>
    [FieldOffset(0x30)]
    public ulong Unk_30;

    /// <summary>Not named yet. Seen: copied to CS::NetPackingVector&lt;CS::BehaviorStateSyncInfo,unsigned char&gt;+40; set to the result of 4EC330; passed as r8 to 4EAE40.</summary>
    [FieldOffset(0x38)]
    public ulong Unk_38;

    /// <summary>Behavior variables sent along with the states.</summary>
    [FieldOffset(0x50)]
    [Source("4231B0 gives it to the behavior of the other player's character, constructor 4EAFC0 makes it with the maps of all variable types")]
    public CSHkBehAllVariable Variables;

    [FieldOffset(0x130)]
    public CSPackInheritList8 PackInheritList8;

    [FieldOffset(0x188)]
    public CSPackAdapter_unsigned_int PackAdapter_unsigned_int;
}
