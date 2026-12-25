using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>FromNet::FNTicketSteam. Requests login tickets from Steam, one at a time.</summary>
[GameClass("FromNet::FNTicketSteam", Vtable = 0x3080860, Size = 0xB8)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xB8)]
public unsafe struct FNTicketSteam
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>Bookkeeping of the queue behind it.</summary>
    [FieldOffset(0x10)]
    [Source("constructor 1DC0FD0 makes it and stores a pointer back to the queue in it")]
    public nint QueueProxy;

    /// <summary>Table of the blocks that hold the waiting requests.</summary>
    [FieldOffset(0x18)]
    [Source("1DC2720 finds the first request through it")]
    public nint QueueBlocks;

    /// <summary>Size of the block table.</summary>
    [FieldOffset(0x20)]
    [Source("1DC2720 wraps the position with it")]
    public ulong QueueBlockCount;

    /// <summary>Position of the first waiting request.</summary>
    [FieldOffset(0x28)]
    [Source("1DC2720 reads the first request at it")]
    public ulong QueueStart;

    /// <summary>Number of waiting requests.</summary>
    [FieldOffset(0x30)]
    [Source("1DC1910 starts the next request when it isn't 0")]
    public ulong QueueCount;

    /// <summary>The request that Steam is working on, 0 if none.</summary>
    [FieldOffset(0x38)]
    [Source("1DC1B60 starts at once when it is 0, 1DC1910 clears it")]
    public nint CurrentRequest;

    /// <summary>Not named yet. Seen: address passed as rcx to 1DC2680; address passed as rcx to 1DC2370; set to 0.</summary>
    [FieldOffset(0x90)]
    public ulong Unk_90;
}
