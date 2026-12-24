using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>FromNet::FNTicketSteam. Requests encrypted app tickets from Steam, one at a time</summary>
[GameClass("FromNet::FNTicketSteam", Vtable = 0x3155EB0, Size = 0xB8)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xB8)]
public unsafe struct FNTicketSteam
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>Table of the blocks that hold the waiting requests.</summary>
    [FieldOffset(0x18)]
    [Source("1FC7230 finds a request through it")]
    public nint QueueBlocks;

    /// <summary>Size of the block table of the queue of waiting requests.</summary>
    [FieldOffset(0x20)]
    [Source("member 10 of the queue at 10, read by 1FC4560")]
    public ulong QueueBlockCount;

    /// <summary>Position of the first waiting request in the queue.</summary>
    [FieldOffset(0x28)]
    [Source("member 18 of the queue at 10, read by 1FC4560")]
    public ulong QueueStart;

    /// <summary>Number of requests that wait for their turn.</summary>
    [FieldOffset(0x30)]
    [Source("member 20 of the queue at 10; 1FC6850 adds a request there while another one runs")]
    public ulong QueueCount;

    /// <summary>
    /// Request that runs now, or null.<br/>
    /// Points to a FromNet::FNTicketSteam::RequestInfo<br/>
    /// </summary>
    [FieldOffset(0x38)]
    [Source("1FC6A30 stores the request and starts it, 1FC6840 tests it for null")]
    public nint CurrentRequest;
}
