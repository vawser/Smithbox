using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>CS::CSHkAiCharacterListener. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("CS::CSHkAiCharacterListener", Vtable = 0x3AAD0D0)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x30)]
public unsafe struct CSHkAiCharacterListener
{
    [FieldOffset(0x0)]
    public hkReferencedObject Base;
}
