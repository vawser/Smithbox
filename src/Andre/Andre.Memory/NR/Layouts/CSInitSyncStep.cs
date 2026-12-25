using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::CSInitSyncStep. Steps that bring a player who enters a session in line with the host</summary>
[GameClass("CS::CSInitSyncStep", Vtable = 0x2CA0F78, Size = 0xE8)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xE8)]
public unsafe struct CSInitSyncStep
{
    [FieldOffset(0x0)]
    public CSStepLocal_CSInitSyncStep Base;

    /// <summary>Not named yet. Seen: set to the result of 6AA2B40; set to 0.</summary>
    [FieldOffset(0xC8)]
    public nint Unk_C8;

    /// <summary>How far the synchronisation has come: 0 none, 1 just joined, 2 to 5 stages of loading the world, 6 done. Starts at 2 when the host sends everyone home</summary>
    [FieldOffset(0xD8)]
    [Source("DCD260 sets 1 when a join starts (DF2A20) and 2 when a guest is sent home (DF2910); the steps DCD9B0, DCD8E0, DCF210 and DCD810 wait for 2, 3, 4 and 5; DF28B0 raises 2 to 3, DF2870 3 or 4 to 5, DCD6E0 5 to 6; DCD0E0 picks the step to go on with by it")]
    public byte SyncState;

    /// <summary>Parts dealt with, received from the host or not needed: 1 first information, 2 progress, 4 event state, 8 map owner data</summary>
    [FieldOffset(0xDC)]
    [Source("DCE620, DCF3C0, DCDA80 and DCEE80 set the bits 1, 2, 4 and 8 when their part has come or is not needed, DCEE80 right after asking; DCD260 clears it")]
    public uint ReceivedInfo;

    /// <summary>Seconds the step has waited for an answer; given up after 30</summary>
    [FieldOffset(0xE0)]
    [Source("receiving steps such as DCF3C0 add the frame time and leave the session through DF1180 after 30; cleared with every new step")]
    public float WaitTime;

    /// <summary>True once the current step has asked for its part</summary>
    [FieldOffset(0xE4)]
    [Source("DCF3C0 and its like send message 51h once, set it, then wait for the answer; cleared with every new step")]
    public bool IsRequestSent;

    /// <summary>True if progress, event state and map owner data are to be asked for</summary>
    [FieldOffset(0xE5)]
    [Source("inferred: DCF3C0, DCDA80 and DCEE80 go on without asking when it is not set; DCFA00 stores a value of GameMan")]
    public bool IsProgressNeeded;
}
