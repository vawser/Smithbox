using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::CSNetPenaltyManager. Keeps the penalty for leaving multiplayer sessions early: adds points and runs down the penalty time. The values are in GameDataMan.</summary>
[GameClass("CS::CSNetPenaltyManager", Vtable = 0x29D0178, Size = 0x10)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x10)]
public unsafe struct CSNetPenaltyManager
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>The player was in a session with other players at the last update.</summary>
    [FieldOffset(0x8)]
    [Source("update 1CF330 stores the result of CB11A0 for the next update")]
    public bool WasInMultiplay;

    /// <summary>Play is running, so the penalty time counts down.</summary>
    [FieldOffset(0x9)]
    [Source("set by the MoveMapStep constructor AF40A0, cleared by its destructor AF5260")]
    public bool IsInGame;
}
