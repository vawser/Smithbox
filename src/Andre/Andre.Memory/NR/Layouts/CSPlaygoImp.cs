using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::CSPlaygoImp. Tracks how much of the game is installed while it can already be played</summary>
[GameClass("CS::CSPlaygoImp", Vtable = 0x2CCB640, Size = 0x80)]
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
    [Source("constructor F7AFE0 makes it; the update F7B470 asks it for the install state")]
    public nint Platform;

    /// <summary>vtable of an embedded CS::CSEzUpdateTask&lt;CS::CSEzRabbitTask,CS::CSPlaygoImp&gt;, whose own fields aren't traced</summary>
    [FieldOffset(0x10)]
    public nint EzUpdateTask_CSEzRabbitTask_CSPlaygoImp;

    /// <summary>The object the update task belongs to</summary>
    [FieldOffset(0x30)]
    [Source("constructor F7AFE0 writes its own object into the update task")]
    public CSPlaygoImp* Owner;

    /// <summary>Install state; 2 when everything is there</summary>
    [FieldOffset(0x44)]
    [Source("inferred: constructor F7AFE0 sets 2; the update F7B470 only makes SecondChunkWaitStep at 2; F7B680 reports anything else as incomplete")]
    public int InstallState;

    /// <summary>Loads files ahead while the game is being installed; null otherwise</summary>
    [FieldOffset(0x48)]
    [Source("the update F7B470 makes, runs and frees it")]
    public CSPrefetchForSlowStorageStep* PrefetchStep;

    [FieldOffset(0x50)]
    public ulong Unk_50;

    /// <summary>True in frames where loading waits for files</summary>
    [FieldOffset(0x58)]
    [Source("F7B460 sets it, the update F7B470 clears it and picks what the platform is told by it")]
    public bool IsStreamingRequested;

    /// <summary>True once the game has reacted to the end of the installation</summary>
    [FieldOffset(0x5B)]
    [Source("F7B690 stores it; the event flag update 61E9A0 reads it")]
    public bool IsFullInstallHandled;

    /// <summary>Waits until the part installed last can be used</summary>
    [FieldOffset(0x60)]
    [Source("the update F7B470 makes it while InstallState is 2 and frees it otherwise")]
    public CSPlaygoWaitStabilizeSecondChunkBackread* SecondChunkWaitStep;

    /// <summary>Install state to use instead of the real one; -1 for none</summary>
    [FieldOffset(0x74)]
    [Source("the update F7B470 uses it in place of the state of the platform when it is not -1; constructor F7AFE0 sets -1")]
    public int ForcedState;
}
