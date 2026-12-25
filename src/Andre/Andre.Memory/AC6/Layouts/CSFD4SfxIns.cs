using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>CS::CSFD4SfxIns. A running visual effect as the game sees it.</summary>
[GameClass("CS::CSFD4SfxIns", Vtable = 0x3B0FFC8, Size = 0x70)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x70)]
public unsafe struct CSFD4SfxIns
{
    [FieldOffset(0x0)]
    public DLReferenceCountObject Base;

    /// <summary>inferred: Stage of the effect.</summary>
    [FieldOffset(0x10)]
    [Source("161BAF2 compares it with 3")]
    public int State;
}
