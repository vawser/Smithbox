using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>What CS::CSAiThink points to at 0xC970. It has no vtable, so the game doesn't tell its name. Speed of the current target.</summary>
[GameClass("CS::CSAiThink+C970", Size = 0xF60)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xF60)]
public unsafe struct AiTargetMotion
{
    [FieldOffset(0x0)]
    [Source("289650 reads the targets through it")]
    public CSAiThink* AiThink;

    /// <summary>Handle of the target; -1 for none.</summary>
    [FieldOffset(0x8)]
    [Source("289650 compares it with the current target's and starts again when it changes")]
    public long TargetHandle;

    /// <summary>Works out the target's speed from its positions.</summary>
    [FieldOffset(0x10)]
    [Source("289650 gives it the target's position")]
    public CSTargetVelocityRecorder VelocityRecorder;
}
