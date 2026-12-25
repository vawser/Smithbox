using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>hkReferencedObject. Base of all counted Havok objects</summary>
[GameClass("hkReferencedObject", Vtable = 0x2BE3040, Size = 0x18)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x18)]
public unsafe struct hkReferencedObject
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>Extra properties attached to the object</summary>
    [FieldOffset(0x8)]
    [Source("inferred: constructors such as 1529850 clear it before the counts; the class's first member after its vtable, as in ER")]
    public nint PropertyBag;

    /// <summary>Memory size of the object and flags</summary>
    [FieldOffset(0x10)]
    [Source("181B9E0 tests it before it frees the object")]
    public ushort MemSizeAndFlags;

    /// <summary>Number of references; the object is freed at 0</summary>
    [FieldOffset(0x12)]
    [Source("181B9E0 lowers it and frees the object at 0")]
    public ushort RefCount;
}
