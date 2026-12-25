using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>CS::CSNetworkUserManagerImp. The signed-in user of the platform's network</summary>
[GameClass("CS::CSNetworkUserManagerImp", Vtable = 0x3AD6980, Size = 0x140)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x140)]
public unsafe struct CSNetworkUserManager
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>First half of the user's online ID.</summary>
    [FieldOffset(0x8)]
    [Source("sign and message requests copy these 16 bytes as the player's own ID")]
    public ulong UserId;

    /// <summary>Second half of the user's online ID.</summary>
    [FieldOffset(0x10)]
    [Source("constructor 14EC0F0 fills 16 bytes from 8 on together, virtual 14ED5C0 copies them together")]
    public ulong UserIdHigh;

    [FieldOffset(0x38)]
    public ulong Unk_38;

    [FieldOffset(0x40)]
    public ulong Unk_40;

    [FieldOffset(0x68)]
    public ulong Unk_68;

    /// <summary>1 starting, 2 ready, 3 and up failed.</summary>
    [FieldOffset(0x70)]
    [Source("online check 14F0F70 needs 2 here, 14F0CB0 waits while it is 0 or 1, 14F0B00 turns 3 and up into an error code")]
    public int UserServiceState;

    [FieldOffset(0xA8)]
    [Source("constructor stores this object with the task's function")]
    public CSNetworkUserManager* TaskOwner;

    [FieldOffset(0xB0)]
    [Source("constructor stores the member function the task calls")]
    public nint TaskFunction;

    [FieldOffset(0xB8)]
    [Source("first member of the list 14EDBC0 adds to")]
    public nint TextChecksAllocator;

    /// <summary>List of requests the platform answers.</summary>
    [FieldOffset(0xC0)]
    [Source("14EDBC0 adds a request here, called by the text check 1508A90")]
    public nint TextChecksHead;

    [FieldOffset(0xC8)]
    [Source("14EDBC0 raises it")]
    public long TextCheckCount;

    [FieldOffset(0xD0)]
    [Source("first member of the list 14EE440 adds to")]
    public nint WideTextChecksAllocator;

    /// <summary>List of requests the platform answers.</summary>
    [FieldOffset(0xD8)]
    [Source("14EE440 adds a request here, called by the text check 1508A90")]
    public nint WideTextChecksHead;

    [FieldOffset(0xE0)]
    [Source("14EE440 raises it")]
    public long WideTextCheckCount;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 68; address passed as rcx to 14EF7B0.</summary>
    [FieldOffset(0xF0)]
    public ulong Unk_F0;

    /// <summary>Not named yet. Seen: set to the result of 14EE5A0; points to an object: reads its +0 (UInt64); passed as r9 to 14EF7B0.</summary>
    [FieldOffset(0xF8)]
    public ulong Unk_F8;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 68.</summary>
    [FieldOffset(0x108)]
    public ulong Unk_108;

    /// <summary>Not named yet. Seen: tested for 0.</summary>
    [FieldOffset(0x110)]
    public ulong Unk_110;
}
