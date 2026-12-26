using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>NS_SPRJ::CSPlaygoImp. Tracks how much of the game is installed while it can already be played</summary>
[GameClass("NS_SPRJ::CSPlaygoImp", Vtable = 0x2BBF240, Size = 0x78)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x78)]
public unsafe struct CSPlaygoImp
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>
    /// The part for this platform<br/>
    /// Points to a NS_SPRJ::CSPlaygoPlatformImp_forWIN64<br/>
    /// </summary>
    [FieldOffset(0x8)]
    [Source("11746C0 constructs it with 1175C90")]
    public nint Platform;

    /// <summary>The object the update task belongs to</summary>
    [FieldOffset(0x30)]
    [Source("11746C0 stores the object itself in the update task")]
    public CSPlaygoImp* Owner;

    /// <summary>Function of this class that the update task calls</summary>
    [FieldOffset(0x38)]
    [Source("11746C0 stores the update function in the update task")]
    public nint UpdateFunction;

    /// <summary>Install state; 1 while the rest is still being installed, 2 when everything is there</summary>
    [FieldOffset(0x44)]
    [Source("inferred: 11746C0 starts it with 2, 1174BE0 returns it to the menus D261C0 and D2CF00")]
    public int InstallState;

    /// <summary>Loads files ahead while the game is being installed; null otherwise</summary>
    [FieldOffset(0x48)]
    [Source("freed in 11747D0 through its class")]
    public CSPrefetchForSlowStorageStep* PrefetchStep;

    /// <summary>Object that lists the parts of the game files that are needed; null for none</summary>
    [FieldOffset(0x50)]
    [Source("inferred: 1174F90 gets a list of part numbers from it (1175690) and returns true if the platform lacks one of them; false without it")]
    public nint RequiredChunks;

    /// <summary>True in frames where loading waits for files</summary>
    [FieldOffset(0x58)]
    [Source("1174C60 sets it for the map loading in 72C740 and A70DC0")]
    public bool IsStreamingRequested;

    /// <summary>True if this play began with a new game</summary>
    [FieldOffset(0x5A)]
    [Source("debug menu text NEWGAMEで開始したか in 11753D0; 11750B0 sets it for a new game (8333B0) and clears it for a loaded one (A6B450)")]
    public bool IsStartedFromNewGame;

    /// <summary>Which part of the game files is asked for: 0 the first part, 1 the rest as well</summary>
    [FieldOffset(0x5B)]
    [Source("11753D0 lists it in the debug menu as the requested chunk level; 11750B0 clears it with every new or loaded game, 82E3B0 and 832BE0 called with 1 by A5A390, and by A6E370 just before the map id is stored 1 with a target map; 7C95D0 writes it to the summary of the save slot")]
    public byte RequestedChunkLevel;

    /// <summary>Waits until the part installed last can be used</summary>
    [FieldOffset(0x60)]
    [Source("1174F60 asks it whether it has finished")]
    public CSPlaygoWaitStabilizeSecondChunkBackread* SecondChunkWaitStep;

    /// <summary>Its page in the debug menu</summary>
    [FieldOffset(0x68)]
    [Source("11753D0 makes the page PLAYGO with 25DD6F0")]
    public FD4DebugMenuItem* DebugMenu;
}
