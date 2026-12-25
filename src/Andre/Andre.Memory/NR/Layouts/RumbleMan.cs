using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::RumbleManImp</summary>
[GameClass("CS::RumbleManImp", Vtable = 0x2C23840, Size = 0x5270)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x5270)]
public unsafe struct RumbleMan
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>Number of rumbles that are playing</summary>
    [FieldOffset(0x5010)]
    [Source("586850 raises it, 586760 lowers it; count of the used part of +5014")]
    public int ActiveCount;

    /// <summary>Slot numbers of the rumble table at +10, playing ones first</summary>
    [FieldOffset(0x5014)]
    [Source("the first ActiveCount entries are playing, the others are free")]
    public fixed ushort SlotIndices[256];

    /// <summary>Rumble file with the vibration data</summary>
    [FieldOffset(0x5218)]
    [Source("requested by the name \"default\" from CS::RumblebndRepositoryImp")]
    public nint DefaultRumbleBank;

    /// <summary>Sound file for controllers that vibrate by audio</summary>
    [FieldOffset(0x5220)]
    [Source("requested by the name \"rumble\" from CS::WavbndRepositoryImp")]
    public nint RumbleSoundBank;

    /// <summary>Start of the queue of audio vibration ports in use</summary>
    [FieldOffset(0x5228)]
    [Source("start of the deque used by 586220")]
    public nint UsedPortsAllocator;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); tested for 0.</summary>
    [FieldOffset(0x5230)]
    public ulong Unk_5230;

    /// <summary>Block table of the queue</summary>
    [FieldOffset(0x5238)]
    [Source("block table of the deque (6C36839)")]
    public nint UsedPortsMap;

    /// <summary>Number of blocks in the queue</summary>
    [FieldOffset(0x5240)]
    [Source("block count of the deque, used as a mask in 6C36839")]
    public long UsedPortsMapSize;

    /// <summary>Position of the first port in the queue</summary>
    [FieldOffset(0x5248)]
    [Source("start offset of the deque in 586220 and 6C36839")]
    public long UsedPortsOffset;

    /// <summary>Number of audio vibration ports in use</summary>
    [FieldOffset(0x5250)]
    [Source("element count of the deque in 586220 and 6C36839")]
    public long UsedPortCount;

    /// <summary>Number of ports for vibration by audio</summary>
    [FieldOffset(0x5258)]
    [Source("setting \"PS5.Ext.UserInput.AudioVibration.PortNum\"")]
    public byte AudioVibrationPortCount;

    [FieldOffset(0x5260)]
    public ulong Unk_5260;
}
