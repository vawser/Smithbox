using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>CS::CSAiTargetingSystemOwner. What the targeting system sees of its AI and character.</summary>
[GameClass("CS::CSAiTargetingSystemOwner", Size = 0x18)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x18)]
public unsafe struct CSAiTargetingSystemOwner
{
    [FieldOffset(0x8)]
    [Source("constructor 60A000 stores its argument")]
    public CSAiThink* AiThink;

    /// <summary>The character the AI controls.</summary>
    [FieldOffset(0x10)]
    [Source("60AA30 stores it, 60A0D0 clears it")]
    public ChrIns* Character;
}
