using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::CSNetworkUserManagerImp. The signed-in user of the platform's network</summary>
[GameClass("CS::CSNetworkUserManagerImp", Vtable = 0x2B9E5C0, Size = 0xE8)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xE8)]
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
    [Source("copied together with the first half")]
    public ulong UserIdHigh;

    /// <summary>1 starting, 2 ready, 3 and up failed.</summary>
    [FieldOffset(0x70)]
    [Source("online check CADF80 needs 2 here, CADC40 waits while it is 0 or 1, CADA70 turns 3 and up into an error code")]
    public int UserServiceState;

    [FieldOffset(0xA8)]
    [Source("constructor stores this object with the task's function")]
    public CSNetworkUserManager* TaskOwner;

    [FieldOffset(0xB0)]
    [Source("constructor stores the member function the task calls")]
    public nint TaskFunction;

    [FieldOffset(0xB8)]
    [Source("first member of the list CAC640 adds to")]
    public nint TextChecksAllocator;

    /// <summary>List of requests the platform answers.</summary>
    [FieldOffset(0xC0)]
    [Source("CAC640 adds a request with a UTF-8 text once the platform library has taken it, CBDCF0 calls it as a step of the text check")]
    public nint TextChecksHead;

    [FieldOffset(0xC8)]
    [Source("CAC640 raises it")]
    public long TextCheckCount;

    [FieldOffset(0xD0)]
    [Source("first member of the list CAC9C0 adds to")]
    public nint WideTextChecksAllocator;

    /// <summary>List of requests the platform answers.</summary>
    [FieldOffset(0xD8)]
    [Source("CAC9C0 adds a request with a UTF-16 text once the platform library has taken it, CBDCF0 calls it as a step of the text check")]
    public nint WideTextChecksHead;

    [FieldOffset(0xE0)]
    [Source("CAC9C0 raises it")]
    public long WideTextCheckCount;
}
