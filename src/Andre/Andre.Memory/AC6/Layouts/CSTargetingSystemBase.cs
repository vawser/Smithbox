using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>CS::CSTargetingSystemBase. How one AI finds its targets by sight, sound and memory</summary>
[GameClass("CS::CSTargetingSystemBase", Vtable = 0x37ADCE0, Size = 0x128)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x128)]
public unsafe struct CSTargetingSystemBase
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>
    /// What the targets are searched for: an AI or a bullet<br/>
    /// Points to a CS::CSTargetingSystemOwner<br/>
    /// </summary>
    [FieldOffset(0x8)]
    [Source("constructor 5FA950 stores it; 5FCFD0 and 5FE4B0 ask it for the character and its settings through virtual functions")]
    public nint Owner;

    /// <summary>Not named yet. Seen: address passed as rcx to 2975970; address passed as rcx to 601180; address passed as rcx to 6030B0.</summary>
    [FieldOffset(0x10)]
    public ulong Unk_10;

    /// <summary>Not named yet. Seen: returned by 5FC970 virtual CS::CSTargetingSystemBase[70].</summary>
    [FieldOffset(0x38)]
    public ulong Unk_38;

    /// <summary>Not named yet. Seen: returned by 5FCBC0 virtual CS::CSTargetingSystemBase[78].</summary>
    [FieldOffset(0x40)]
    public ulong Unk_40;

    /// <summary>Seconds until the next target search</summary>
    [FieldOffset(0xE0)]
    [Source("5FCFD0 counts it down and searches again at 0, then sets a new time")]
    public float SearchTimer;

    [FieldOffset(0xE4)]
    public byte Unk_E4;

    /// <summary>Search for targets at the next update without waiting for SearchTimer</summary>
    [FieldOffset(0xE8)]
    [Source("5FCFD0 searches although SearchTimer still runs when it is set, then clears it")]
    public bool SearchNow;

    /// <summary>Forget every target at the next update</summary>
    [FieldOffset(0xE9)]
    [Source("5FCFD0 calls the reset virtual 5FBA70 when it is set, then clears it")]
    public bool ResetRequest;

    /// <summary>The next update is left out, timers and requests included</summary>
    [FieldOffset(0xEA)]
    [Source("5FCFD0 returns at once when it is set and clears it")]
    public bool SkipNextUpdate;

    /// <summary>Not named yet. Seen: compared with 0.</summary>
    [FieldOffset(0xEB)]
    public byte Unk_EB;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 68; address passed as rcx to 59FAB70.</summary>
    [FieldOffset(0xF0)]
    public ulong Unk_F0;

    /// <summary>Not named yet. Seen: compared with ; points to an object: reads its +0 (UInt64).</summary>
    [FieldOffset(0xF8)]
    public ulong Unk_F8;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 68; address passed as rcx to 59FAB70.</summary>
    [FieldOffset(0x108)]
    public ulong Unk_108;

    /// <summary>Not named yet. Seen: compared with ; points to an object: reads its +0 (UInt64).</summary>
    [FieldOffset(0x110)]
    public ulong Unk_110;

    /// <summary>What the debug drawing shows for this AI</summary>
    [FieldOffset(0x120)]
    [Source("the debug drawing 5FBBB0 tests its bits to choose what it draws")]
    public uint DebugFlags;
}
