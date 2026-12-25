using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>CS::CSPlaygoImp. Tracks how much of the game is installed while it can already be played</summary>
[GameClass("CS::CSPlaygoImp", Vtable = 0x3B50A78, Size = 0x80)]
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
    [Source("made here; asked for the install state each frame; seen in 1709B80 and 1709CA0")]
    public nint Platform;

    /// <summary>The object the update task belongs to</summary>
    [FieldOffset(0x30)]
    [Source("written with the constructor's own object in the update task; seen in 1709B80")]
    public CSPlaygoImp* Owner;

    /// <summary>Install state; inferred: 1 while the rest is still being installed, 2 when everything is there</summary>
    [FieldOffset(0x44)]
    [Source("170A180 takes it from ForcedState or the platform each frame, makes PrefetchStep at 1 and SecondChunkWaitStep at 2; constructor 1709B80 sets 2")]
    public int InstallState;

    /// <summary>Loads files ahead while the game is being installed; null otherwise</summary>
    [FieldOffset(0x48)]
    [Source("made while InstallState is 1, freed otherwise; seen in 170A180 and destructor 1709CA0")]
    public CSPrefetchForSlowStorageStep* PrefetchStep;

    /// <summary>Not named yet. Seen: compared with 0; points to an object: reads its +0 (UInt64); points to an object: calls its virtual 0.</summary>
    [FieldOffset(0x50)]
    public ulong Unk_50;

    /// <summary>True in frames where loading waits for files</summary>
    [FieldOffset(0x58)]
    [Source("set by map loading when files are missing, cleared each frame; decides what the platform is told; set by 170A160, which map loading 126BBE0 and file loading 3D9B50 call; read and cleared in 170A180")]
    public bool IsStreamingRequested;

    /// <summary>Not named yet. Seen: compared with 0; set to 0.</summary>
    [FieldOffset(0x5A)]
    public byte Unk_5A;

    /// <summary>Not named yet. Seen: passed as rcx to B90180 virtual std::_Func_impl&lt;&lt;lambda_47b1d32a9141cecec23d766a99c31a33&gt;,std::allocator&lt;int&gt;,void&gt;[10]; copied to another object; set to 1.</summary>
    [FieldOffset(0x5B)]
    public byte Unk_5B;

    /// <summary>Waits until the part installed last can be used</summary>
    [FieldOffset(0x60)]
    [Source("made while InstallState is 2; seen in 170A180 and destructor 1709CA0")]
    public CSPlaygoWaitStabilizeSecondChunkBackread* SecondChunkWaitStep;

    /// <summary>Install state to use in place of the one of the platform; -1 for none</summary>
    [FieldOffset(0x74)]
    [Source("170A180 takes it as InstallState unless it is -1; constructor 1709B80 sets -1")]
    public int ForcedState;
}
