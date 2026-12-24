using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::CSChrJamaisVuModule. Replay of the recorded damage on one character (Restage, the Duchess's skill).</summary>
[GameClass("CS::CSChrJamaisVuModule", Vtable = 0x2C124C0, Size = 0x40)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x40)]
public unsafe struct CSChrJamaisVuModule
{
    [FieldOffset(0x0)]
    public CSChrModuleBase Base;

    /// <summary>Copy of the record that is replayed, 0 when nothing is replayed.</summary>
    [FieldOffset(0x10)]
    [Source("449860 reads the recorded damage and effects from it, 449690 frees it")]
    public nint Record;

    /// <summary>Length of the replay in seconds, -1 for none.</summary>
    [FieldOffset(0x18)]
    [Source("44A440 ends the replay when ReplayTime is past it")]
    public float ReplayDuration;

    /// <summary>A replay runs on this character.</summary>
    [FieldOffset(0x1C)]
    [Source("449860 does nothing without it; 449690 clears it")]
    public bool IsReplaying;

    /// <summary>Seconds into the replay.</summary>
    [FieldOffset(0x20)]
    [Source("449860 adds the frame time times PlayerCommonParam.jamaisVuReplaySpeed")]
    public float ReplayTime;

    /// <summary>Number of the last damage entry that was applied, -1 for none.</summary>
    [FieldOffset(0x24)]
    [Source("449860 applies the damage entries after it up to ReplayTime")]
    public int LastDamageIndex;

    /// <summary>Number of the last effect entry that was applied, -1 for none.</summary>
    [FieldOffset(0x28)]
    [Source("449860 applies the entries of the second list after it, scaled by PlayerCommonParam.jamaisVuEffectRate")]
    public int LastEffectIndex;

    /// <summary>Seconds until the replay starts.</summary>
    [FieldOffset(0x30)]
    [Source("449860 counts it down before it replays anything")]
    public float StartDelay;

    /// <summary>Seconds the module stays active after the replay.</summary>
    [FieldOffset(0x34)]
    [Source("44A440 counts it down after the last entry, then frees the record")]
    public float EndDelay;

    /// <summary>Seconds until the position is recorded again.</summary>
    [FieldOffset(0x38)]
    [Source("44A440 counts it down, records the position at 0 and sets it to 1/6")]
    public float PositionRecordTimer;

    /// <summary>Share of the recorded HP damage that is dealt again.</summary>
    [FieldOffset(0x3C)]
    [Source("44A340 sets it from its argument or PlayerCommonParam.jamaisVuDamageRate; 449860 multiplies the recorded damage by it")]
    public float DamageRate;
}
