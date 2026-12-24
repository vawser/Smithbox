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

    /// <summary>Job that runs now in the first control, or null.</summary>
    [FieldOffset(0x50)]
    [Source("constructor A5E3C0 clears it, A5EE00 starts the next job of the queue at 58 in it, 1CBF90 cancels it")]
    public nint HelperJob;

    /// <summary>Jobs waiting in the first control.</summary>
    [FieldOffset(0x80)]
    [Source("1CBF90 empties the queue until this is 0")]
    public long HelperQueuedJobs;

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

    [FieldOffset(0x183)]
    public byte Unk_183;

    /// <summary>Seconds a visitor may take to join before the visit is given up.</summary>
    [FieldOffset(0x184)]
    [Source("CSVisitorWaitingVisitJob gives up after this long, constructor sets 10")]
    public float VisitWaitTime;
}
