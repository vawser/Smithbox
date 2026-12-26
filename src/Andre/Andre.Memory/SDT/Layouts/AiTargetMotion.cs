using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>What NS_SPRJ::SprjAiThink points to at 0x7D60. It has no vtable, so the game doesn't tell its name. Speed of the current target.</summary>
[GameClass("NS_SPRJ::SprjAiThink+7D60", Size = 0xF50)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xF50)]
public unsafe struct AiTargetMotion
{
    [FieldOffset(0x0)]
    [Source("constructor 5B1F20")]
    public CSAiThink* AiThink;

    /// <summary>Handle of the target; -1 for none.</summary>
    [FieldOffset(0x8)]
    [Source("5B4C80 compares it with the current target's and starts again when it changes")]
    public int TargetHandle;

    /// <summary>Works out the target's speed from its positions.</summary>
    [FieldOffset(0x10)]
    [Source("constructor 5B1F20")]
    public CSTargetVelocityRecorder VelocityRecorder;
}
