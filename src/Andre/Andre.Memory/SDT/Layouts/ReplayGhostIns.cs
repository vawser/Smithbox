using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>NS_SPRJ::ReplayGhostIns. Ghost of a player, shown from recorded data: bloodstains, signs and phantoms of others</summary>
[GameClass("NS_SPRJ::ReplayGhostIns", Vtable = 0x2A2D190, Size = 0x22B0)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x22B0)]
public unsafe struct ReplayGhostIns
{
    [FieldOffset(0x0)]
    public PlayerIns Base;

    /// <summary>Equipment and looks of the ghost, apart from those of the player.</summary>
    [FieldOffset(0x2290)]
    [Source("constructor A39100 makes it; virtual 1B8 returns it")]
    public PlayerGameData* GhostGameData;

    /// <summary>Recorded equipment and looks; null when the ghost is made without them.</summary>
    [FieldOffset(0x2298)]
    [Source("constructor A39100 stores its argument; A398C0 fills the equipment from it")]
    public nint GhostData;

    /// <summary>Not named yet. Seen: compared with 3; compared with Fh; compared with 15h.</summary>
    [FieldOffset(0x22A0)]
    public byte Unk_22A0;

    /// <summary>The ghost fades in and out.</summary>
    [FieldOffset(0x22A1)]
    [Source("constructor sets it for ghost types 3 and 11; A39C10 leaves Opacity alone without it")]
    public bool CanFade;

    /// <summary>Other than 0: the ghost fades out.</summary>
    [FieldOffset(0x22A4)]
    [Source("A39C10 lowers Opacity when it isn't 0, raises it otherwise")]
    public int FadeOutRequest;

    /// <summary>Opacity of the ghost; 0 or less is invisible.</summary>
    [FieldOffset(0x22A8)]
    [Source("A39C10 changes it by 0.1; virtuals 7D8 and 7C8 read it")]
    public float Opacity;

    /// <summary>Not named yet. Seen: compared with 0; set to 0.</summary>
    [FieldOffset(0x22AC)]
    public byte Unk_22AC;

    /// <summary>Not named yet. Seen: compared with 0; set to 0.</summary>
    [FieldOffset(0x22AD)]
    public byte Unk_22AD;
}
