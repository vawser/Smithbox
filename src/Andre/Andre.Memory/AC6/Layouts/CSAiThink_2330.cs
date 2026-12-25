using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>What CS::CSAiThink points to at 0x2330. It has no vtable, so the game doesn't tell its name. A character as a target, by its handle.</summary>
[GameClass("CS::CSAiThink+2330")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x10)]
public unsafe struct CSAiThink_2330
{
    /// <summary>Handle of the character.</summary>
    [FieldOffset(0x8)]
    [Source("523A10 stores ChrIns+10 of the character, 525670 that of the main player")]
    public long TargetCharacter;
}
