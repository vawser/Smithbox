using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>What CS::PadManipulator points to at 0x1F0. It has no vtable, so the game doesn't tell its name. Message that tells other players which player is targeted and where</summary>
[GameClass("CS::PadManipulator+1F0", Size = 0x18)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x18)]
public unsafe struct PositionSyncData
{
    /// <summary>Not named yet. Seen: points to an object: reads its +18 (UInt64).</summary>
    [FieldOffset(0x0)]
    public ulong Unk_0;

    /// <summary>Position of the target as three short floating point numbers: X in the low 10 bits, Y in the next 12, Z in the top 10</summary>
    [FieldOffset(0x8)]
    [Source("7205F0 passes the target position from PlayerIns; 954D40 packs its three numbers into 10, 12 and 10 bits; 9542C0 sends it")]
    public uint PackedTargetPosition;

    /// <summary>PlayerId of the target, FFFFh if none is targeted</summary>
    [FieldOffset(0xC)]
    [Source("7205F0 passes PlayerId of the targeted player; 954D40 stores its low half and 9542C0 sends it")]
    public ushort TargetPlayerId;

    /// <summary>PlayerId of the target at the last update</summary>
    [FieldOffset(0xE)]
    [Source("954D40 compares the new number with it before it stores it, and sets IsWaiting when they differ")]
    public ushort LastTargetPlayerId;

    /// <summary>True when the message is to be sent</summary>
    [FieldOffset(0x10)]
    [Source("954D30 sets it, 954D40 too when the target has changed; 9542C0 only sends while it is set, then clears it")]
    public bool IsWaiting;
}
