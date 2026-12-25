using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::ReplayGhostIns</summary>
[GameClass("CS::ReplayGhostIns", Vtable = 0x2C1A450, Size = 0x7C0)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x7C0)]
public unsafe struct ReplayGhostIns
{
    [FieldOffset(0x0)]
    public PlayerIns Base;

    /// <summary>The recording this ghost plays.</summary>
    [FieldOffset(0x7A0)]
    [Source("constructor 4FD7B0 stores it and raises its reference count; 4FDFE0 dresses the ghost from it")]
    public ReplayData* Replay;

    /// <summary>Other than 0: the ghost fades out.</summary>
    [FieldOffset(0x7AC)]
    [Source("4FE420 lowers Opacity when it isn't 0")]
    public int FadeOutRequest;

    /// <summary>Opacity of the ghost; 0 or less is invisible.</summary>
    [FieldOffset(0x7B0)]
    [Source("same use as in ER, function 4FD7B0")]
    public float Opacity;

    /// <summary>A ghost at a Site of Grace.</summary>
    [FieldOffset(0x7B4)]
    [Source("same use as in ER, function 4FD7B0")]
    public bool IsBonfireGhost;

    /// <summary>The ghost is of a player with the same group password.</summary>
    [FieldOffset(0x7B6)]
    [Source("4FDE90 uses NetworkParam.replayBonfirePhantomParamIdForCodename when set")]
    public bool IsGroupMember;

    /// <summary>The player has already touched this ghost.</summary>
    [FieldOffset(0x7B7)]
    [Source("4FE4F0 gives NetworkParam.replayGhostTouchSpEffectId and writes the play log once, then sets it")]
    public bool HasTouchBeenHandled;
}
