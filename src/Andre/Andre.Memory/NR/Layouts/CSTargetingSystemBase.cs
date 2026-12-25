using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::CSTargetingSystemBase. How one AI finds its targets by sight, sound and memory</summary>
[GameClass("CS::CSTargetingSystemBase", Vtable = 0x2C04E58, Size = 0x210)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x210)]
public unsafe struct CSTargetingSystemBase
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>
    /// What the targets are searched for: an AI or a bullet<br/>
    /// Points to a CS::CSTargetingSystemOwner<br/>
    /// </summary>
    [FieldOffset(0x10)]
    [Source("2F5CD0 asks it for the character and its settings through virtual functions; bullets put a CS::CSBulletTargetingSystemOwner here")]
    public nint Owner;

    /// <summary>Not named yet. Seen: address passed as rcx to 2FB760; address passed as rcx to 2F9E30; address passed as rcx to 2FBDA0.</summary>
    [FieldOffset(0x18)]
    public ulong Unk_18;

    /// <summary>Seconds until the next target search</summary>
    [FieldOffset(0xC8)]
    [Source("function 2F5CD0 counts it down and searches again at 0, then sets a slightly random time")]
    public float SearchTimer;

    /// <summary>Light the sight range is drawn for: 1 the time of day, 2 light, 3 dark, 4 very dark, other values full sight</summary>
    [FieldOffset(0xCC)]
    [Source("the debug drawing 2F4A90 hands it to 2E9550, which picks a GameSystemCommonParam.aiSightRate value by it")]
    public int DebugLightType;

    /// <summary>Search for targets at the next update without waiting for SearchTimer; the search clears it</summary>
    [FieldOffset(0xD0)]
    [Source("function 2F5CD0 allows a search before SearchTimer runs out when it is set, then clears it")]
    public bool SearchNow;

    /// <summary>Forget every target at the next update</summary>
    [FieldOffset(0xD1)]
    [Source("function 2F5CD0 calls the reset virtual 2F4990 when it is set, then clears it")]
    public bool ResetRequest;

    /// <summary>Not named yet. Seen: compared with 0; set to 0.</summary>
    [FieldOffset(0xD2)]
    public byte Unk_D2;

    /// <summary>Not named yet. Seen: compared with 0; set to 0.</summary>
    [FieldOffset(0xD3)]
    public byte Unk_D3;

    /// <summary>The next update is left out, timers and requests included</summary>
    [FieldOffset(0xD4)]
    [Source("function 2F5CD0 returns at once when it is set, then clears it")]
    public bool SkipNextUpdate;

    /// <summary>How this AI knows of the main player; 0 when it doesn't</summary>
    [FieldOffset(0xDC)]
    [Source("2F7250 stores the type of the known target that is the main player, or the player's mount")]
    public int PlayerTargetType;

    /// <summary>Not named yet. Seen: compared with -1; address passed as rdx to 518F30; set to -1.</summary>
    [FieldOffset(0xE0)]
    public uint Unk_E0;

    /// <summary>Not named yet. Seen: address passed as rdx to CE6136; address passed as rdx to 2F9660; address passed as rdx to 2EF090.</summary>
    [FieldOffset(0xF0)]
    public float Unk_F0;

    /// <summary>Not named yet. Seen: changed by a calculation with itself (addss CSTargetingSystemBase&lt;CS::CSTargetingSystemBase&gt;+F4).</summary>
    [FieldOffset(0xF4)]
    public float Unk_F4;

    /// <summary>Not named yet. Seen: changed by a calculation with itself (addss CSTargetingSystemBase&lt;CS::CSTargetingSystemBase&gt;+F8).</summary>
    [FieldOffset(0xF8)]
    public float Unk_F8;

    /// <summary>Not named yet. Seen: changed by a calculation with itself (addss CSTargetingSystemBase&lt;CS::CSTargetingSystemBase&gt;+FC).</summary>
    [FieldOffset(0xFC)]
    public float Unk_FC;

    /// <summary>Not named yet. Seen: set to the result of E95970; set to BF800000h.</summary>
    [FieldOffset(0x100)]
    public float Unk_100;

    /// <summary>What the debug drawing shows for this AI</summary>
    [FieldOffset(0x104)]
    [Source("2F4A90 tests its bits to choose what it draws")]
    public ushort DebugFlags;

    /// <summary>Not named yet. Seen: compared with 0.</summary>
    [FieldOffset(0x106)]
    public byte Unk_106;

    /// <summary>Not named yet. Seen: compared with 0.</summary>
    [FieldOffset(0x107)]
    public byte Unk_107;

    /// <summary>Not named yet. Seen: passed as r8 to 6E269A9; set to 1.</summary>
    [FieldOffset(0x108)]
    public byte Unk_108;
}
