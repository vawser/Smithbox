using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>What NS_SPRJ::SprjAiThink points to at 0xAC18. It has no vtable, so the game doesn't tell its name. Actions on objects the AI wants to do.</summary>
[GameClass("NS_SPRJ::SprjAiThink+AC18", Size = 0x40)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x40)]
public unsafe struct AiObjActControl
{
    [FieldOffset(0x0)]
    [Source("constructor 6AEA60")]
    public CSAiThink* AiThink;

    [FieldOffset(0x30)]
    [Source("AI Lua IsExistReqObjAct")]
    public bool HasObjActRequest;

    [FieldOffset(0x31)]
    [Source("AI Lua IsFinishObjAct")]
    public bool HasFinishedObjAct;
}
