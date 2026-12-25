using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>CSEventState. Counters of the running mission for events and results: retries, deaths, checkpoint.</summary>
[GameClass("CSEventState", Size = 0x38)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x38)]
public unsafe struct CSEventState
{
    /// <summary>Mission that the counters belong to.</summary>
    [FieldOffset(0x24)]
    [Source("AB6190 starts the counters anew when the mission is another one; B00660 stores MissionParam's mission ID")]
    public int MissionId;

    /// <summary>How often the player retried the mission.</summary>
    [FieldOffset(0x28)]
    [Source("debug text \"retry count[%u]\"; both retry entries of the menu, B003E0 and B00660, add 1")]
    public int RetryCount;

    /// <summary>How often the player died in the mission.</summary>
    [FieldOffset(0x2C)]
    [Source("debug text \"PC death count[%d]\" through AFA000; AFABB0 adds 1 only while CountsDeaths is set")]
    public int DeathCount;

    /// <summary>Deaths of the player are counted now.</summary>
    [FieldOffset(0x30)]
    [Source("debug text \"count allowed[%d]\" through AFCFE0; AFABB0 tests it")]
    public bool CountsDeaths;

    /// <summary>Not named yet. Seen: returned by AA2D70; set to argument rdx.</summary>
    [FieldOffset(0x33)]
    public byte Unk_33;

    /// <summary>The mission was started again by a retry.</summary>
    [FieldOffset(0x34)]
    [Source("B00660 sets it when the player retries from the start of the mission; the event condition A8ECA0 tests it")]
    public bool IsRetryFromStart;

    /// <summary>The player went on from a checkpoint.</summary>
    [FieldOffset(0x35)]
    [Source("debug text \"used checkpoint[%d]\" through AFD7B0; B003E0 sets it, B00660 clears it")]
    public bool IsCheckpointUsed;
}
