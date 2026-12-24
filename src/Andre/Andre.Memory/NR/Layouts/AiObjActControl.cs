using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>What CS::CSAiThink points to at 0xDBD8. It has no vtable, so the game doesn't tell its name. Actions on objects the AI wants to do.</summary>
[GameClass("CS::CSAiThink+DBD8", Size = 0x40)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x40)]
public unsafe struct AiObjActControl
{
    [FieldOffset(0x0)]
    [Source("same use as in ER, constructor 5D40D0")]
    public CSAiThink* AiThink;

    [FieldOffset(0x30)]
    [Source("274760 returns it")]
    public bool HasObjActRequest;
}
