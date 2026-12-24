using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>What CS::CSAiThink points to at 0xC980. It has no vtable, so the game doesn't tell its name. Speed of the current target.</summary>
[GameClass("CS::CSAiThink+C980", Size = 0xF60)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xF60)]
public unsafe struct AiTargetMotion
{
    [FieldOffset(0x0)]
    [Source("constructor 2D7E70")]
    public CSAiThink* AiThink;

    /// <summary>Handle of the target; -1 for none.</summary>
    [FieldOffset(0x8)]
    [Source("2DA7F0 compares it with the current target's and starts again when it changes")]
    public long TargetHandle;

    /// <summary>Works out the target's speed from its positions.</summary>
    [FieldOffset(0x10)]
    [Source("constructor")]
    public CSTargetVelocityRecorder VelocityRecorder;
}
