using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>DLTX::DLAllocatedStr&lt;1,DLTX::DLCodedStr&lt;1&gt; &gt;. Light string whose text is always allocated</summary>
[GameClass("DLTX::DLAllocatedStr<1,DLTX::DLCodedStr<1> >", Vtable = 0x29D2D08, Size = 0x30)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x30)]
public unsafe struct DLAllocatedStr_1_DLCodedStr_1
{
    [FieldOffset(0x0)]
    public DLCodedStr_1 Base;

    /// <summary>Characters the allocated buffer can hold; 0 until one is allocated</summary>
    [FieldOffset(0x20)]
    [Source("a request up to it keeps the buffer, a larger one allocates and stores its size here; Characters points here while it is 0, as the empty text")]
    public ulong Capacity;

    /// <summary>Allocator of the text</summary>
    [FieldOffset(0x28)]
    [Source("the buffer is allocated and freed through it")]
    public nint Allocator;
}
