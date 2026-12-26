using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>NS_SPRJ::SprjHkAiCharacterListener. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("NS_SPRJ::SprjHkAiCharacterListener", Vtable = 0x2B6CE50)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x20)]
public unsafe struct SprjHkAiCharacterListener
{
    [FieldOffset(0x0)]
    public hkReferencedObject Base;

    /// <summary>vtable of an embedded hkaiCharacter::BehaviorListener, whose own fields aren't traced</summary>
    [FieldOffset(0x18)]
    public nint BehaviorListener;
}
