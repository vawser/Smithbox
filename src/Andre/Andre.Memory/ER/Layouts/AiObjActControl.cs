using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>What CS::CSAiThink points to at 0xDC58. It has no vtable, so the game doesn't tell its name. Actions on objects the AI wants to do.</summary>
[GameClass("CS::CSAiThink+DC58", Size = 0x40)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x40)]
public unsafe struct AiObjActControl
{
    [FieldOffset(0x0)]
    [Source("constructor 5B8A20")]
    public CSAiThink* AiThink;

    [FieldOffset(0x30)]
    [Source("AI Lua IsExistReqObjAct")]
    public bool HasObjActRequest;
}
