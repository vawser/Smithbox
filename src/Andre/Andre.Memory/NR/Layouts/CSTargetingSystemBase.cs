using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::CSTargetingSystemBase. Its size isn't known: the struct ends at the last field found. How one AI finds its targets by sight, sound and memory</summary>
[GameClass("CS::CSTargetingSystemBase", Vtable = 0x2C04E58)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x109)]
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

    [FieldOffset(0x18)]
    public ulong Unk_18;

    /// <summary>Seconds until the next target search</summary>
    [FieldOffset(0xC8)]
    [Source("function 2F5CD0 counts it down and searches again at 0, then sets a slightly random time")]
    public float SearchTimer;

    [FieldOffset(0xCC)]
    public uint Unk_CC;

    /// <summary>Search for targets at the next update without waiting for SearchTimer; the search clears it</summary>
    [FieldOffset(0xD0)]
    [Source("function 2F5CD0 allows a search before SearchTimer runs out when it is set, then clears it")]
    public bool SearchNow;

    /// <summary>Forget every target at the next update</summary>
    [FieldOffset(0xD1)]
    [Source("function 2F5CD0 calls the reset virtual 2F4990 when it is set, then clears it")]
    public bool ResetRequest;

    [FieldOffset(0xD2)]
    public byte Unk_D2;

    [FieldOffset(0xD3)]
    public byte Unk_D3;

    /// <summary>The next update is left out, timers and requests included</summary>
    [FieldOffset(0xD4)]
    [Source("function 2F5CD0 returns at once when it is set, then clears it")]
    public bool SkipNextUpdate;

    [FieldOffset(0xDC)]
    public uint Unk_DC;

    [FieldOffset(0xE0)]
    public uint Unk_E0;

    [FieldOffset(0xF0)]
    public float Unk_F0;

    [FieldOffset(0xF4)]
    public float Unk_F4;

    [FieldOffset(0xF8)]
    public float Unk_F8;

    [FieldOffset(0xFC)]
    public float Unk_FC;

    [FieldOffset(0x100)]
    public float Unk_100;

    [FieldOffset(0x104)]
    public ushort Unk_104;

    [FieldOffset(0x106)]
    public byte Unk_106;

    [FieldOffset(0x107)]
    public byte Unk_107;

    [FieldOffset(0x108)]
    public byte Unk_108;
}
