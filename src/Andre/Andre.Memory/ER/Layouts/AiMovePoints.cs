using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>What CS::CSAiThink points to at 0xF098. It has no vtable, so the game doesn't tell its name. Progress on the patrol route.</summary>
[GameClass("CS::CSAiThink+F098", Size = 0x28)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x28)]
public unsafe struct AiMovePoints
{
    [FieldOffset(0x0)]
    [Source("2C54A0 stores CSAiThink.MoveRoute")]
    public AiMoveRoute* Route;

    [FieldOffset(0x8)]
    [Source("constructor 367730")]
    public CSAiThink* AiThink;

    /// <summary>-1 when there is no route.</summary>
    [FieldOffset(0x10)]
    [Source("AI Lua GetMovePointNumber and SetCurrentMovePointIndex")]
    public int CurrentPointIndex;

    /// <summary>Point the character came from.</summary>
    [FieldOffset(0x14)]
    [Source("368650 copies CurrentPointIndex here before the next point")]
    public int LastPointIndex;

    [FieldOffset(0x1C)]
    [Source("AI Lua GetMovePointEffectRange")]
    public float EffectRange;
}
