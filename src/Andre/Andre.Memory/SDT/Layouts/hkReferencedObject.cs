using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>hkReferencedObject. Base of Havok's objects that are shared and count their users</summary>
[GameClass("hkReferencedObject", Vtable = 0x299FE00, Size = 0x18)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x18)]
public unsafe struct hkReferencedObject
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>Number of users of the object</summary>
    [FieldOffset(0x12)]
    [Source("1655660 raises it, 16556D0 lowers it and deletes the object at the end")]
    public ushort RefCount;
}
