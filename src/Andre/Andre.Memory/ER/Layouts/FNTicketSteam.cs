using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>FromNet::FNTicketSteam. Its size isn't known: the struct ends at the last field found. Requests login tickets from Steam, one at a time.</summary>
[GameClass("FromNet::FNTicketSteam", Vtable = 0x3080860)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x98)]
public unsafe struct FNTicketSteam
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0x10)]
    public ulong Unk_10;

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

    [FieldOffset(0x90)]
    public ulong Unk_90;
}
