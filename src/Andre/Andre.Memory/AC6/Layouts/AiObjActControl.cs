using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>What CS::CSAiThink points to at 0x37D8. It has no vtable, so the game doesn't tell its name. Actions on objects the AI wants to do.</summary>
[GameClass("CS::CSAiThink+37D8")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x39)]
public unsafe struct AiObjActControl
{
    [FieldOffset(0x38)]
    [Source("AI Lua IsExistReqObjAct")]
    public bool HasObjActRequest;
}
