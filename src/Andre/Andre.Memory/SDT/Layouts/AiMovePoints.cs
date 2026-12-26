using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>What NS_SPRJ::SprjAiThink points to at 0x9060. It has no vtable, so the game doesn't tell its name. The patrol route of a character and its progress on it.</summary>
[GameClass("NS_SPRJ::SprjAiThink+9060", Size = 0x90)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x90)]
public unsafe struct AiMovePoints
{
    [FieldOffset(0x0)]
    [Source("constructor 5AE100")]
    public CSAiThink* AiThink;

    /// <summary>-1 when there is no route.</summary>
    [FieldOffset(0x18)]
    [Source("AI Lua GetMovePointNumber")]
    public int CurrentPointIndex;

    /// <summary>Point the character came from.</summary>
    [FieldOffset(0x1C)]
    [Source("AI Lua GetPrevMovePointNumber")]
    public int LastPointIndex;

    [FieldOffset(0x24)]
    [Source("AI Lua GetMovePointEffectRange, 5AFE80 stores it")]
    public float EffectRange;

    /// <summary>The point as a target.</summary>
    [FieldOffset(0x30)]
    [Source("constructor 5AE100, 6045E0 returns it as a target")]
    public SprjFixedPosTarget PointTarget;
}
