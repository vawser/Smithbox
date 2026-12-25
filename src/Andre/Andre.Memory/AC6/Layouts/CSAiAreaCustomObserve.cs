using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>CS::CSAiAreaCustomObserve. Its size isn't known: the struct ends at the last field found. An area around a character that an AI script watches.</summary>
[GameClass("CS::CSAiAreaCustomObserve")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x20)]
public unsafe struct CSAiAreaCustomObserve
{
    /// <summary>AI target number the area is attached to.</summary>
    [FieldOffset(0x18)]
    [Source("5090A0 turns it into a target with 51C5E0 and measures from it")]
    public int OriginTarget;

    /// <summary>AI target number that is looked for in the area.</summary>
    [FieldOffset(0x1C)]
    [Source("5090A0 turns it into the target that 51E300 tests; -2 for none")]
    public int ObservedTarget;
}
