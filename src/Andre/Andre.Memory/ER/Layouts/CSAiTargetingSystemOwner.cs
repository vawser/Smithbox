using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::CSAiTargetingSystemOwner. What the targeting system sees of its AI and character.</summary>
[GameClass("CS::CSAiTargetingSystemOwner", Vtable = 0x2A20550, Size = 0x18)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x18)]
public unsafe struct CSAiTargetingSystemOwner
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0x8)]
    [Source("constructor 345550")]
    public CSAiThink* AiThink;

    /// <summary>The character the AI controls.</summary>
    [FieldOffset(0x10)]
    [Source("345F20 reads the modules of the character through it")]
    public ChrIns* Character;
}
