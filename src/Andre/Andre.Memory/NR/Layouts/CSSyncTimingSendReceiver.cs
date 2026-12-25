using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::CSSyncTimingSendReceiver. Lets all players of a session start and end a cutscene together</summary>
[GameClass("CS::CSSyncTimingSendReceiver", Vtable = 0x2CA4AA8, Size = 0x38)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x38)]
public unsafe struct CSSyncTimingSendReceiver
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 68; address passed as rcx to DD8CC0.</summary>
    [FieldOffset(0x8)]
    public ulong Unk_8;

    /// <summary>Players that reported ready, 8 bytes each</summary>
    [FieldOffset(0x10)]
    [Source("E11960 adds each player that sent ReadyMessageId, once")]
    public nint ReadyPlayersBegin;

    /// <summary>End of the entries in ReadyPlayersBegin</summary>
    [FieldOffset(0x18)]
    [Source("E11960 raises it for each new entry")]
    public nint ReadyPlayersEnd;

    /// <summary>End of the memory of ReadyPlayersBegin</summary>
    [FieldOffset(0x20)]
    [Source("E11960 makes the array larger when ReadyPlayersEnd reaches it")]
    public nint ReadyPlayersCapacityEnd;

    /// <summary>Number of the session message that says a player is ready</summary>
    [FieldOffset(0x28)]
    [Source("E11BF0 sends a message with it, E11960 receives it")]
    public int ReadyMessageId;

    /// <summary>Number of the session message that ends the waiting</summary>
    [FieldOffset(0x2C)]
    [Source("E11B20 sends a message with it, E11430 receives it")]
    public int FinishMessageId;

    /// <summary>Seconds until the wait is given up; negative for no limit</summary>
    [FieldOffset(0x30)]
    [Source("the update E11430 lowers it while it is not negative and sets IsFinished at 0")]
    public float TimeLeft;

    /// <summary>True once this player is ready</summary>
    [FieldOffset(0x34)]
    [Source("E11400 sets it; E11430 only reports ready while it is set")]
    public bool IsReady;

    /// <summary>True once the waiting is over</summary>
    [FieldOffset(0x35)]
    [Source("E11430 sets it when the finish message comes, when the time is up, or in the hosting player's game once every player has reported ready; later ready messages are thrown away")]
    public bool IsFinished;

    /// <summary>True once the other players were told that this one is ready</summary>
    [FieldOffset(0x36)]
    [Source("E11430 sets it after it sent the ready message, so it is sent once")]
    public bool IsReadySent;
}
