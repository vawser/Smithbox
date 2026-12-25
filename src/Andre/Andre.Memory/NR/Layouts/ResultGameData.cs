using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::ResultGameData. Record of the running expedition and the last 100 finished ones, with the track walked on the map.</summary>
[GameClass("CS::ResultGameData", Vtable = 0x2BE6ED8, Size = 0x399680)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x399680)]
public unsafe struct ResultGameData
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>Record of the running expedition.</summary>
    [FieldOffset(0x8)]
    [Source("20F3F0 constructs it; 211350 starts a record")]
    public ResultSummaryData Current;

    /// <summary>Path and events of the running expedition.</summary>
    [FieldOffset(0x8A0)]
    [Source("20F3F0 creates it (BE7D90)")]
    public ResultTrackData* CurrentTrack;

    /// <summary>True while an expedition is being recorded.</summary>
    [FieldOffset(0x8E0)]
    [Source("211350 sets it, 210860 clears it; every counter checks it")]
    public bool IsRecording;

    /// <summary>Number of the running expedition, or of the next one while none is running.</summary>
    [FieldOffset(0x8E8)]
    [Source("starts at 1; 211350 gives it to the new record, 210C20 and 213380 count it up at the end")]
    public int NextRunId;

    /// <summary>Not named yet. Seen: compared with 0.</summary>
    [FieldOffset(0x908)]
    public byte Unk_908;

    /// <summary>Finished expeditions in the history.</summary>
    [FieldOffset(0x3995C0)]
    [Source("211DE0 counts the valid records on load")]
    public ushort HistoryCount;

    /// <summary>True when the player's numbers in the record changed and have to be sent.</summary>
    [FieldOffset(0x3995C8)]
    [Source("2124B0, 212580 and 212780 set it; 2135B0 sends the player's numbers to the other players when it is set, then clears it")]
    public bool HasChanged;

    /// <summary>Time until the active effects of each of the three players are written to the record, in seconds. Negative for none waiting.</summary>
    [FieldOffset(0x3995CC)]
    [Source("212970 sets 0.5 when a player gets a new effect (3CE4E0) or is hit (3DB410); 213430 counts down and copies the active effects into CurrentTrack (BEAC90) at 0")]
    public fixed float SpEffectRecordDelay[3];

    [FieldOffset(0x3995E0)]
    public MenuJobQueueRunner MenuJobQueueRunner;

    [FieldOffset(0x399628)]
    public MenuJobQueueRunner MenuJobQueueRunner_399628;
}
