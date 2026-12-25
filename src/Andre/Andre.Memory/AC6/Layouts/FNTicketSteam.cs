using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>FromNet::FNTicketSteam. Requests login tickets from Steam, one at a time.</summary>
[GameClass("FromNet::FNTicketSteam", Vtable = 0x3FFA518, Size = 0xB8)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xB8)]
public unsafe struct FNTicketSteam
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>Bookkeeping of the queue behind it.</summary>
    [FieldOffset(0x10)]
    [Source("constructor 27F1220 makes it and stores a pointer back to the queue in it")]
    public nint QueueProxy;

    /// <summary>Table of the blocks that hold the waiting requests.</summary>
    [FieldOffset(0x18)]
    [Source("27F2960 finds the first request through it")]
    public nint QueueBlocks;

    /// <summary>Size of the block table.</summary>
    [FieldOffset(0x20)]
    [Source("27F2960 wraps the position with it")]
    public ulong QueueBlockCount;

    /// <summary>Position of the first waiting request.</summary>
    [FieldOffset(0x28)]
    [Source("27F2960 reads the first request at it")]
    public ulong QueueStart;

    /// <summary>Number of waiting requests.</summary>
    [FieldOffset(0x30)]
    [Source("27F1B50 starts the next request when it isn't 0")]
    public ulong QueueCount;

    /// <summary>The request that Steam is working on, null if none.</summary>
    [FieldOffset(0x38)]
    [Source("27F1FF0 stores a started request here, 27F1B50 clears it")]
    public nint CurrentRequest;

    /// <summary>Not named yet. Seen: address passed as rcx to 27F28C0; address passed as rcx to 27F25B0; copied to another object.</summary>
    [FieldOffset(0x90)]
    public ulong Unk_90;
}
