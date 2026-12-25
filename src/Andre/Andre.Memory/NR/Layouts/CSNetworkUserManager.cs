using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::CSNetworkUserManagerImp. The signed-in user of the platform's network</summary>
[GameClass("CS::CSNetworkUserManagerImp", Vtable = 0x2CA1C60, Size = 0x130)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x130)]
public unsafe struct CSNetworkUserManager
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>First half of the user's online ID.</summary>
    [FieldOffset(0x8)]
    [Source("88AC30 copies these 16 bytes as the player's own ID")]
    public ulong UserId;

    /// <summary>1 starting, 2 ready, 3 and up failed.</summary>
    [FieldOffset(0x70)]
    [Source("index into the table of result codes in DEC690: 0 and 1 are 2001 and 2000, 2 is 1000, the rest are errors of 3000 and up")]
    public int UserServiceState;

    /// <summary>Not named yet. Seen: address passed as rcx to virtual 28 of CS::CSNetworkUserManagerImp.</summary>
    [FieldOffset(0x90)]
    public ulong Unk_90;

    [FieldOffset(0xB8)]
    [Source("first member of the list DEA740 adds to")]
    public nint TextChecksAllocator;

    /// <summary>List of requests the platform answers.</summary>
    [FieldOffset(0xC0)]
    [Source("DEA740, called for the text check E01F60, adds a request here once the platform library 257DBF0 has taken it")]
    public nint TextChecksHead;

    [FieldOffset(0xC8)]
    [Source("DEA740 raises it")]
    public long TextCheckCount;

    [FieldOffset(0xD0)]
    [Source("first member of the list DEA960 adds to")]
    public nint WideTextChecksAllocator;

    /// <summary>List of requests the platform answers.</summary>
    [FieldOffset(0xD8)]
    [Source("DEA960, called for the text check E01F60, adds a request here once the platform library 257DC00 has taken it")]
    public nint WideTextChecksHead;

    [FieldOffset(0xE0)]
    [Source("count of the list DEA960 adds to; it is tested there against the largest number")]
    public long WideTextCheckCount;

    /// <summary>Not named yet. Seen: compared with 0.</summary>
    [FieldOffset(0xE8)]
    public uint Unk_E8;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 68.</summary>
    [FieldOffset(0x108)]
    public ulong Unk_108;

    /// <summary>Not named yet. Seen: compared with CS::CSNetworkUserManagerImp+118; tested for 0; set to 0.</summary>
    [FieldOffset(0x110)]
    public ulong Unk_110;

    /// <summary>Not named yet. Seen: set to 0.</summary>
    [FieldOffset(0x118)]
    public ulong Unk_118;
}
