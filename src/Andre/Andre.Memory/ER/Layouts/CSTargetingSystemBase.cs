using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::CSTargetingSystemBase. How one AI finds its targets by sight, sound and memory</summary>
[GameClass("CS::CSTargetingSystemBase", Vtable = 0x2A20008, Size = 0x1D0)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x1D0)]
public unsafe struct CSTargetingSystemBase
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>
    /// What the targets are searched for: an AI or a bullet<br/>
    /// Points to a CS::CSTargetingSystemOwner<br/>
    /// </summary>
    [FieldOffset(0x8)]
    [Source("33EE40 and 33F940 ask it for the character and its settings through virtual functions")]
    public nint Owner;

    [FieldOffset(0x10)]
    public CSTargetSearchSys TargetSearchSys;

    /// <summary>Seconds until the next target search</summary>
    [FieldOffset(0xB0)]
    [Source("function 33EE40 counts it down and searches again at 0, then sets a slightly random time")]
    public float SearchTimer;

    /// <summary>Light the sight range is drawn for: 1 the time of day, 2 light, 3 dark, 4 very dark, other values full sight</summary>
    [FieldOffset(0xB4)]
    [Source("the debug drawing 33DF80 hands it to 334610, which picks a GameSystemCommonParam.aiSightRate value by it")]
    public int DebugLightType;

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

    /// <summary>How this AI knows of the main player; 0 when it doesn't</summary>
    [FieldOffset(0xC4)]
    [Source("3405E0 stores the type of the known target that is the main player, or the player's mount")]
    public int PlayerTargetType;

    /// <summary>What the debug drawing shows for this AI; bit 200h belongs to the target search instead</summary>
    [FieldOffset(0xC8)]
    [Source("33DF80 tests its bits to choose what it draws, 33F940 keeps bit 200h for a target search")]
    public ushort DebugFlags;

    [FieldOffset(0xCA)]
    public byte Unk_CA;

    /// <summary>Not named yet. Seen: compared with 0.</summary>
    [FieldOffset(0xCB)]
    public byte Unk_CB;

    /// <summary>Not named yet. Seen: passed as r8 to 5CAC48C; set to 1.</summary>
    [FieldOffset(0xCC)]
    public byte Unk_CC;
}
