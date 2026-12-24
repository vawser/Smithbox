using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::CSTargetingSystemBase. Its size isn't known: the struct ends at the last field found. How one AI finds its targets by sight, sound and memory</summary>
[GameClass("CS::CSTargetingSystemBase", Vtable = 0x2A20008)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xCE)]
public unsafe struct CSTargetingSystemBase
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0x8)]
    public ulong Unk_8;

    [FieldOffset(0x10)]
    public CSTargetSearchSys TargetSearchSys;

    /// <summary>Seconds until the next target search</summary>
    [FieldOffset(0xB0)]
    [Source("function 33EE40 counts it down and searches again at 0, then sets a slightly random time")]
    public float SearchTimer;

    [FieldOffset(0xB4)]
    public uint Unk_B4;

    /// <summary>Search for targets at the next update without waiting for SearchTimer; the search clears it</summary>
    [FieldOffset(0xB8)]
    [Source("function 340220 allows a search before SearchTimer runs out when it is set")]
    public bool SearchNow;

    /// <summary>Forget every target at the next update</summary>
    [FieldOffset(0xB9)]
    [Source("function 33EE40 calls the reset virtual 33DE50 when it is set, then clears it")]
    public bool ResetRequest;

    /// <summary>The next update is left out, timers and requests included</summary>
    [FieldOffset(0xBA)]
    [Source("function 33EE40 returns at once when it is set, then clears it")]
    public bool SkipNextUpdate;

    [FieldOffset(0xC4)]
    public uint Unk_C4;

    [FieldOffset(0xC8)]
    public ushort Unk_C8;

    [FieldOffset(0xCA)]
    public byte Unk_CA;

    [FieldOffset(0xCB)]
    public byte Unk_CB;

    [FieldOffset(0xCC)]
    public ushort Unk_CC;
}
