using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::CSHkAiCharacterListener. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("CS::CSHkAiCharacterListener", Vtable = 0x2C98FF8)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x20)]
public unsafe struct CSHkAiCharacterListener
{
    [FieldOffset(0x0)]
    public hkReferencedObject Base;

    /// <summary>vtable of an embedded hkaiCharacter::BehaviorListener, whose own fields aren't traced</summary>
    [FieldOffset(0x18)]
    public nint BehaviorListener;
}
