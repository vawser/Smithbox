using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>hkReferencedObject. Base of all counted Havok objects</summary>
[GameClass("hkReferencedObject", Vtable = 0x29E3978, Size = 0x18)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x18)]
public unsafe struct hkReferencedObject
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>Extra properties attached to the object</summary>
    [FieldOffset(0x8)]
    [Source("member name propertyBag in the exe's reflection data (17ABA50)")]
    public nint PropertyBag;

    /// <summary>Memory size of the object and flags</summary>
    [FieldOffset(0x10)]
    [Source("member name memSizeAndFlags in the exe's reflection data")]
    public ushort MemSizeAndFlags;

    /// <summary>Number of references; the object is freed at 0</summary>
    [FieldOffset(0x12)]
    [Source("member name refCount in the exe's reflection data; 16843C0 raises it, 1684500 lowers it")]
    public ushort RefCount;
}
