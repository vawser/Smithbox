using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>NS_SPRJ::SprjAiTargetingSystemOwner. What the targeting system sees of its AI and character.</summary>
[GameClass("NS_SPRJ::SprjAiTargetingSystemOwner", Vtable = 0x2961690, Size = 0x18)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x18)]
public unsafe struct SprjAiTargetingSystemOwner
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0x8)]
    [Source("constructor 60E3A0")]
    public CSAiThink* AiThink;

    /// <summary>The character the AI controls.</summary>
    [FieldOffset(0x10)]
    [Source("60E4F0 reads the modules of the character through it")]
    public ChrIns* Character;
}
