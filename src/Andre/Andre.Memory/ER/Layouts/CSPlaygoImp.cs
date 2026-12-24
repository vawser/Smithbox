using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::CSPlaygoImp. Tracks how much of the game is installed while it can already be played</summary>
[GameClass("CS::CSPlaygoImp", Vtable = 0x2BE86A0, Size = 0x80)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x80)]
public unsafe struct CSPlaygoImp
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>
    /// The part for this platform<br/>
    /// Points to a CS::CSPlaygoPlatformImp_forWIN64<br/>
    /// </summary>
    [FieldOffset(0x8)]
    [Source("made here; asked for the install state each frame")]
    public nint Platform;

    /// <summary>vtable of an embedded CS::CSEzUpdateTask&lt;CS::CSEzRabbitTask,CS::CSPlaygoImp&gt;, whose own fields aren't traced</summary>
    [FieldOffset(0x10)]
    public nint EzUpdateTask_CSEzRabbitTask_CSPlaygoImp;

    /// <summary>The object the update task belongs to</summary>
    [FieldOffset(0x30)]
    [Source("written with the constructor's own object in the update task")]
    public CSPlaygoImp* Owner;

    /// <summary>Install state; 1 while the rest is still being installed, 2 when everything is there</summary>
    [FieldOffset(0x44)]
    [Source("inferred: menus treat anything but 2 as incomplete; taken from the platform or ForcedState; 2 is what the PC part always gives")]
    public int InstallState;

    /// <summary>Loads files ahead while the game is being installed; null otherwise</summary>
    [FieldOffset(0x48)]
    [Source("made while InstallState is 1, freed otherwise")]
    public CSPrefetchForSlowStorageStep* PrefetchStep;

    [FieldOffset(0x50)]
    public ulong Unk_50;

    /// <summary>True in frames where loading waits for files</summary>
    [FieldOffset(0x58)]
    [Source("set by map loading when files are missing, cleared each frame; decides what the platform is told")]
    public bool IsStreamingRequested;

    /// <summary>True once the game has reacted to the end of the installation</summary>
    [FieldOffset(0x5B)]
    [Source("set by the event flag update once the wait for the rest of the game has ended")]
    public bool IsFullInstallHandled;

    /// <summary>Waits until the part installed last can be used</summary>
    [FieldOffset(0x60)]
    [Source("made while InstallState is 2")]
    public CSPlaygoWaitStabilizeSecondChunkBackread* SecondChunkWaitStep;

    /// <summary>Install state to use instead of the real one; -1 for none</summary>
    [FieldOffset(0x74)]
    [Source("replaces the state of the platform when it is not -1")]
    public int ForcedState;
}
