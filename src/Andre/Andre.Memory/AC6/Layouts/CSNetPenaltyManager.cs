using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>CS::CSNetPenaltyManager. Keeps the penalty for leaving multiplayer sessions early. The values are in the player's game data.</summary>
[GameClass("CS::CSNetPenaltyManager", Size = 0x10)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x10)]
public unsafe struct CSNetPenaltyManager
{
    /// <summary>The player was in a multiplayer session at the last update.</summary>
    [FieldOffset(0x8)]
    [Source("update 3C43A0 stores the session test 14F6570 for the next update and compares them")]
    public bool WasInMultiplay;

    /// <summary>Play is running, so the penalty time counts down.</summary>
    [FieldOffset(0x9)]
    [Source("update 3C43A0 only runs the penalty time down while it is set")]
    public bool IsCountingTime;
}
