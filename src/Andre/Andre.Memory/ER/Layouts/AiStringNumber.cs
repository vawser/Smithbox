using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>What CS::CSAiThink points to at 0x7CC. It has no vtable, so the game doesn't tell its name. A script value that has a string as its name.</summary>
[GameClass("CS::CSAiThink+7CC", Size = 0x88)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x88)]
public unsafe struct AiStringNumber
{
    [FieldOffset(0x0)]
    [Source("303700 compares it before the name")]
    public int NameHash;

    [FieldOffset(0x4)]
    [Source("303700 stores the number of AI Lua SetStringIndexedNumber")]
    public float Value;
}
