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

    [FieldOffset(0xC0)]
    public ulong Unk_C0;

    [FieldOffset(0xC8)]
    public ulong Unk_C8;

    [FieldOffset(0xD8)]
    public ulong Unk_D8;

    [FieldOffset(0xE0)]
    public ulong Unk_E0;
}
