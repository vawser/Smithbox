using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::CSEventObjSfxCtrl. Effects that event scripts create at assets (EMEVD 2006)</summary>
[GameClass("CS::CSEventObjSfxCtrl", Vtable = 0x2C2D280, Size = 0x28)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x28)]
public unsafe struct CSEventObjSfxCtrl
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>Start of the list of asset effects</summary>
    [FieldOffset(0x8)]
    [Source("617260 passes it as the head of the vector of effects")]
    public nint SfxListAllocator;

    /// <summary>First pointer of the list of running asset effects</summary>
    [FieldOffset(0x10)]
    [Source("walked in 617020")]
    public nint SfxListBegin;

    /// <summary>End of the list</summary>
    [FieldOffset(0x18)]
    [Source("6172DE adds a new effect here")]
    public nint SfxListEnd;

    /// <summary>End of the list's memory</summary>
    [FieldOffset(0x20)]
    [Source("6172D8 compares the end with it before it enlarges the list")]
    public nint SfxListCapacityEnd;
}
