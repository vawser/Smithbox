using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>What CS::CSAiThink points to at 0x7CC. It has no vtable, so the game doesn't tell its name. A script value that has a string as its name.</summary>
[GameClass("CS::CSAiThink+7CC", Size = 0x88)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x88)]
public unsafe struct AiStringNumber
{
    [FieldOffset(0x0)]
    [Source("2C1620 compares it before the name")]
    public int NameHash;

    [FieldOffset(0x4)]
    [Source("2C1620 stores the number, 2BD520 returns it")]
    public float Value;
}
