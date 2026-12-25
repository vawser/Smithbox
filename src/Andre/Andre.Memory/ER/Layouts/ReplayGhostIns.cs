using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::ReplayGhostIns</summary>
[GameClass("CS::ReplayGhostIns", Vtable = 0x2A4E558, Size = 0x760)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x760)]
public unsafe struct ReplayGhostIns
{
    [FieldOffset(0x0)]
    public PlayerIns Base;

    /// <summary>The recording this ghost plays.</summary>
    [FieldOffset(0x740)]
    [Source("constructor 4F1920 stores it and raises its reference count; 4F2220 reads the place and playing time from it")]
    public ReplayData* Replay;

    /// <summary>Role of the player shown by the sign or ghost; 31 none.</summary>
    [FieldOffset(0x748)]
    [Source("inferred: 4F2050 turns it into a character type (1DAFE0) to look up RoleParam; 31 when not set")]
    public int RoleType;

    /// <summary>Other than 0: the ghost fades out.</summary>
    [FieldOffset(0x74C)]
    [Source("4F25E0 lowers Opacity when it isn't 0, raises it otherwise")]
    public int FadeOutRequest;

    /// <summary>Opacity of the ghost; 0 or less is invisible.</summary>
    [FieldOffset(0x750)]
    [Source("4F25E0 changes it by 0.1; 4F1EC0 and 4F1F70 read it")]
    public float Opacity;

    /// <summary>A ghost at a Site of Grace.</summary>
    [FieldOffset(0x754)]
    [Source("4F2050 uses NetworkParam.replayBonfirePhantomParamId when set")]
    public bool IsBonfireGhost;

    /// <summary>The ghost is of a player with the same group password.</summary>
    [FieldOffset(0x756)]
    [Source("4F2050 uses NetworkParam.replayBonfirePhantomParamIdForCodename when set; 6F2CA0 copies it from the recording (+21C)")]
    public bool IsGroupMember;
}
