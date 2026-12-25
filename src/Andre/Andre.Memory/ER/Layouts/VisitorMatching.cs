using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>What CS::CSNetManImp points to at 0xB8. It has no vtable, so the game doesn't tell its name. Being called to another world by a cipher ring and calling helpers: two matching controls, 0xC0 bytes each, one after the other</summary>
[GameClass("CS::CSNetManImp+B8")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x188)]
public unsafe struct VisitorMatching
{
    [FieldOffset(0x0)]
    [Source("constructor A5E320 passes 7 for this control and 8 for the second one, the job of this half uses the YellowMonk limits of NetworkParam")]
    public byte HelperMultiplayType;

    /// <summary>Function that makes the regular job of the first control.</summary>
    [FieldOffset(0x40)]
    [Source("A5E3C0 stores it with the timer, A5CD00 lets it make the next job when the time is up")]
    public nint HelperTimerCallback;

    /// <summary>Seconds between the regular jobs of the first control.</summary>
    [FieldOffset(0x48)]
    [Source("A5E3C0 sets 60 through A5CC50")]
    public float HelperTimerInterval;

    /// <summary>Seconds until the next regular job.</summary>
    [FieldOffset(0x4C)]
    [Source("A5CD00 counts it down and queues a job at 0")]
    public float HelperTimerRemaining;

    /// <summary>Job that runs now in the first control, or null.</summary>
    [FieldOffset(0x50)]
    [Source("constructor A5E3C0 clears it, A5EE00 starts the next job of the queue at 58 in it, 1CBF90 cancels it")]
    public nint HelperJob;

    [FieldOffset(0x58)]
    [Source("first member of the job queue counted at 80")]
    public nint HelperQueueAllocator;

    [FieldOffset(0x60)]
    [Source("second member of the same queue (7A9A00)")]
    public nint HelperQueueProxy;

    /// <summary>Table of the blocks that hold the waiting jobs.</summary>
    [FieldOffset(0x68)]
    [Source("7A9AB0 finds the first job through it")]
    public nint HelperQueueBlocks;

    /// <summary>Size of the block table.</summary>
    [FieldOffset(0x70)]
    [Source("7A9AB0 wraps the position with it")]
    public ulong HelperQueueBlockCount;

    /// <summary>Position of the first waiting job.</summary>
    [FieldOffset(0x78)]
    [Source("7A9AB0 reads the first job at it")]
    public ulong HelperQueueStart;

    /// <summary>Jobs waiting in the first control.</summary>
    [FieldOffset(0x80)]
    [Source("1CBF90 empties the queue until this is 0")]
    public long HelperQueuedJobs;

    /// <summary>vtable of an embedded FD4::FD4TimeTemplate&lt;float&gt;, whose own fields aren't traced</summary>
    [FieldOffset(0xA8)]
    public nint FD4TimeTemplate_float;

    /// <summary>Seconds until the running call for helpers is given up.</summary>
    [FieldOffset(0xB0)]
    [Source("update A5EE00 takes the frame time off (E78BD0) while IsHelperCallRunning is set and ends the call when none is left, A5F2F0 sets it when a call starts anew")]
    public float HelperCallRemaining;

    /// <summary>A call for helpers is running.</summary>
    [FieldOffset(0xB8)]
    [Source("A5F2F0 sets it when a call for helpers is sent, update A5EE00 clears it when the time is over")]
    public bool IsHelperCallRunning;

    /// <summary>The next call for helpers starts its time from the beginning.</summary>
    [FieldOffset(0xB9)]
    [Source("A5E840 sets it when the player enters a map, the next call A5F2F0 then starts the time anew and clears it")]
    public bool IsHelperCallRestart;

    [FieldOffset(0x100)]
    [Source("second control, same as 40")]
    public nint RingTimerCallback;

    /// <summary>Seconds between the regular jobs of the second control.</summary>
    [FieldOffset(0x108)]
    [Source("A5E3C0 sets 60 for both controls")]
    public float RingTimerInterval;

    /// <summary>Seconds until the next regular job of the second control.</summary>
    [FieldOffset(0x10C)]
    [Source("A5EB50 sets it to 0 when a cipher ring is put on, so that the next update asks at once")]
    public float RingTimerRemaining;

    /// <summary>White cipher ring is on while in someone else's world. In the own world PlayerGameData holds it.</summary>
    [FieldOffset(0x180)]
    [Source("A5EB50 sets it for a player in another world and puts SpEffect 511 on the player or removes it")]
    public bool IsWhiteCipherRingActive;

    /// <summary>Blue cipher ring is on while in someone else's world. In the own world PlayerGameData holds it.</summary>
    [FieldOffset(0x181)]
    [Source("A5E9E0 sets it for a player in another world and puts SpEffect 512 on the player or removes it")]
    public bool IsBlueCipherRingActive;

    /// <summary>Visits are possible. Off while the player respawns.</summary>
    [FieldOffset(0x182)]
    [Source("A5FA10 answers \"can't visit\" (9) while it is 0; constructor sets 1, 59A690 (respawn) clears it, 597F40 (end of the revive) sets it")]
    public bool IsVisitAllowed;

    /// <summary>Not named yet. Seen: compared with 0; set to 0.</summary>
    [FieldOffset(0x183)]
    public byte Unk_183;

    /// <summary>Seconds a visitor may take to join before the visit is given up.</summary>
    [FieldOffset(0x184)]
    [Source("CSVisitorWaitingVisitJob gives up after this long, constructor sets 10")]
    public float VisitWaitTime;
}
