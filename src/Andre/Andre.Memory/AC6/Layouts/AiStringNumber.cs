using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>What CS::CSAiThink points to at 0xB78. It has no vtable, so the game doesn't tell its name. A script value that has a string as its name.</summary>
[GameClass("CS::CSAiThink+B78", Size = 0x48)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x48)]
public unsafe struct AiStringNumber
{
    [FieldOffset(0x0)]
    [Source("5AB170 compares it before the name")]
    public int NameHash;

    /// <summary>The number stored under the name.</summary>
    [FieldOffset(0x4)]
    [Source("5AB170 returns it when the name matches")]
    public float Value;
}
