using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>What CS::CSAiThink points to at 0xF008. It has no vtable, so the game doesn't tell its name. Progress on the patrol route.</summary>
[GameClass("CS::CSAiThink+F008", Size = 0x28)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x28)]
public unsafe struct AiMovePoints
{
    [FieldOffset(0x0)]
    [Source("275280 stores CSAiThink.MoveRoute through 31FE30")]
    public AiMoveRoute* Route;

    [FieldOffset(0x8)]
    [Source("constructor 31EC90")]
    public CSAiThink* AiThink;

    /// <summary>-1 when there is no route.</summary>
    [FieldOffset(0x10)]
    [Source("276A30 reads it after the step to the next point")]
    public int CurrentPointIndex;

    /// <summary>Point the character came from.</summary>
    [FieldOffset(0x14)]
    [Source("AI Lua GetPrevMovePointNumber 2BCF80")]
    public int LastPointIndex;

    [FieldOffset(0x1C)]
    [Source("AI Lua GetMovePointEffectRange 2BCB10, 31FEF0 stores it")]
    public float EffectRange;
}
