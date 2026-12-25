using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::CSChrAimCamAssistManImpl. Its size isn't known: the struct ends at the last field found. Finds enemies near the line of sight of the aiming camera.</summary>
[GameClass("CS::CSChrAimCamAssistManImpl")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x128)]
public unsafe struct CSChrAimCamAssistMan
{
    /// <summary>Not named yet. Seen: set to 0; set to 1.</summary>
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

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 68.</summary>
    [FieldOffset(0x78)]
    public ulong Unk_78;

    /// <summary>Not named yet. Seen: tested for 0; set to 0.</summary>
    [FieldOffset(0x80)]
    public ulong Unk_80;

    /// <summary>Not named yet. Seen: tested for 0; set to 0.</summary>
    [FieldOffset(0x98)]
    public ulong Unk_98;

    /// <summary>The last calculation found something to aim at.</summary>
    [FieldOffset(0xA0)]
    [Source("inferred: 368540 and 3DC060 use the value at C0 only while it is set")]
    public bool HasAssistResult;

    /// <summary>Not named yet. Seen: compared with PlayerCommonParam.unknown_47; passed as xmm0 to E81650; passed as xmm0 to 2153380.</summary>
    [FieldOffset(0xC0)]
    public float Unk_C0;

    /// <summary>Tells whether the calculation still runs.</summary>
    [FieldOffset(0xC8)]
    [Source("37BB90 renews it with FB17C0 and starts the calculation; the destructor uses FB1750 on it")]
    public nint CalculationWork;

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
