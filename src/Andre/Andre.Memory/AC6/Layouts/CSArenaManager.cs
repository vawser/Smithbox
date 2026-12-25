using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>CS::CSArenaManager. Runs the arena: the match and the custom rooms</summary>
[GameClass("CS::CSArenaManager", Size = 0x1C8)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x1C8)]
public unsafe struct CSArenaManager
{
    /// <summary>Step machine of the arena match.</summary>
    [FieldOffset(0x0)]
    [Source("1134380 runs it and 1134280 asks it; its steps are named CSArenaStep")]
    public nint ArenaStep;

    /// <summary>True once all players are in step and the match may start.</summary>
    [FieldOffset(0x8)]
    [Source("114C8F0 (_STEP_WaitSync) sets it, 114C120 (_STEP_None) clears it, the map step 1271A30 tests it")]
    public bool IsMatchReady;

    /// <summary>State of the last frame.</summary>
    [FieldOffset(0x9)]
    [Source("1134380 compares it with the arena step's state and tells the platform's activity list about a change")]
    public bool WasInMatch;

    /// <summary>Custom room: its rules, members and menus.</summary>
    [FieldOffset(0x10)]
    [Source("1134380 updates it while the byte at 20 is 1 (113F7E0)")]
    public nint RoomManager;

    /// <summary>1 while the custom room runs, 0 when not.</summary>
    [FieldOffset(0x20)]
    [Source("11341D0 sets 1, 1133FF0 sets 0, 1134380 updates RoomManager only at 1")]
    public byte RoomUpdateMode;
}
