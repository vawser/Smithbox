using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>What CS::CSAiThink points to at 0x2340. It has no vtable, so the game doesn't tell its name. Speed of the current target.</summary>
[GameClass("CS::CSAiThink+2340", Size = 0xF50)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xF50)]
public unsafe struct AiTargetMotion
{
    [FieldOffset(0x0)]
    [Source("constructor 55DCC0")]
    public CSAiThink* AiThink;

    /// <summary>Handle of the target; -1 for none.</summary>
    [FieldOffset(0x8)]
    [Source("561480 compares it with the current target's and starts again when it changes")]
    public long TargetHandle;

    /// <summary>Works out the target's speed from its positions.</summary>
    [FieldOffset(0x10)]
    [Source("561480 adds the position of each frame")]
    public CSTargetVelocityRecorder VelocityRecorder;
}
