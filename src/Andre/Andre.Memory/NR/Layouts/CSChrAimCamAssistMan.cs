using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::CSChrAimCamAssistManImpl. Its size isn't known: the struct ends at the last field found. Finds enemies near the line of sight of the aiming camera.</summary>
[GameClass("CS::CSChrAimCamAssistManImpl")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x128)]
public unsafe struct CSChrAimCamAssistMan
{
    [FieldOffset(0x0)]
    public ulong Unk_0;

    [FieldOffset(0x58)]
    [Source("allocator word of the vector that 37BC60 fills")]
    public nint CandidateAllocator;

    /// <summary>Handles of the enemies that are checked this frame.</summary>
    [FieldOffset(0x60)]
    [Source("37BE20 empties the list after the calculation")]
    public nint CandidatesBegin;

    /// <summary>End of the handles in CandidatesBegin.</summary>
    [FieldOffset(0x68)]
    [Source("37BC60 adds hostile characters at this place")]
    public nint CandidatesEnd;

    [FieldOffset(0x70)]
    [Source("37BC60 grows the list when CandidatesEnd reaches it")]
    public nint CandidatesCapacityEnd;

    [FieldOffset(0x78)]
    public ulong Unk_78;

    [FieldOffset(0x80)]
    public ulong Unk_80;

    [FieldOffset(0x98)]
    public ulong Unk_98;

    [FieldOffset(0xA0)]
    public byte Unk_A0;

    [FieldOffset(0xC0)]
    public float Unk_C0;

    /// <summary>Starts the calculation.</summary>
    [FieldOffset(0xD0)]
    [Source("37B6C0 registers it with 37BB90, which starts the calculation on a work thread")]
    public CSEzVoidTask_CSEzTask StartTask;

    /// <summary>Waits for the calculation and empties the list.</summary>
    [FieldOffset(0xF8)]
    [Source("37B6C0 registers it with 37BE20, which waits for the calculation")]
    public CSEzVoidTask_CSEzTask FinishTask;

    /// <summary>vtable of an embedded DLUT::DLNonCopyable, whose own fields aren't traced</summary>
    [FieldOffset(0x120)]
    public nint DLNonCopyable;
}
