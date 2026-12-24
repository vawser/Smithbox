using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::ReplayGhostIns</summary>
[GameClass("CS::ReplayGhostIns", Vtable = 0x2A4E558, Size = 0x760)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x760)]
public unsafe struct ReplayGhostIns
{
    [FieldOffset(0x0)]
    public PlayerIns Base;

    [FieldOffset(0x740)]
    public ulong Unk_740;

    [FieldOffset(0x748)]
    public byte Unk_748;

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

    [FieldOffset(0x755)]
    public ushort Unk_755;
}
