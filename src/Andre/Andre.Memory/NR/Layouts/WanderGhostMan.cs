using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::WanderGhostManImp. Its size isn't known: the struct ends at the last field found. Other players' wandering ghosts: sending the own recording and showing those of others.</summary>
[GameClass("CS::WanderGhostManImp")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x112)]
public unsafe struct WanderGhostMan
{
    [FieldOffset(0x0)]
    public ulong Unk_0;

    [FieldOffset(0x8)]
    public ulong Unk_8;

    [FieldOffset(0x10)]
    public ulong Unk_10;

    /// <summary>Seconds until the own ghost recording is handled again.</summary>
    [FieldOffset(0x38)]
    [Source("7452A0 sets it from NetworkParam.updateWanderGhostIntervalTime, counts it down and calls 745ED0, which prepares the own recording")]
    public float UploadTimer;

    [FieldOffset(0x3C)]
    public uint Unk_3C;

    [FieldOffset(0x40)]
    public FD4StepBase_WanderGhostDrawSwitcher FD4StepBase_WanderGhostDrawSwitcher;

    [FieldOffset(0x108)]
    public ulong Unk_108;

    [FieldOffset(0x110)]
    public byte Unk_110;

    [FieldOffset(0x111)]
    public byte Unk_111;
}
