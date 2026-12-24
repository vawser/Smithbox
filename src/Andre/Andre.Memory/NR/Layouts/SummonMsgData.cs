using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::SummonMsgData. Its size isn't known: the struct ends at the last field found. One summoning or multiplayer message waiting to be shown on the HUD</summary>
[GameClass("CS::SummonMsgData", Vtable = 0x2C476D0)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xB)]
public unsafe struct SummonMsgData
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>Priority of the message; -1 is empty</summary>
    [FieldOffset(0x8)]
    [Source("constructor argument (8B3240), -1 for an empty message (8B3280)")]
    public short Priority;

    /// <summary>True to come before waiting messages of the same priority that don't have it</summary>
    [FieldOffset(0xA)]
    [Source("third argument of the constructor (8B3240), false for an empty message")]
    public bool IsShownFirst;
}
