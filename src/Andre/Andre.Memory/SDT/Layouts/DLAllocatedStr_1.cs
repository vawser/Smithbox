using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>DLTX::DLAllocatedStr&lt;1&gt;. Light string whose text is always allocated</summary>
[GameClass("DLTX::DLAllocatedStr<1>", Vtable = 0x2945518, Size = 0x30)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x30)]
public unsafe struct DLAllocatedStr_1
{
    [FieldOffset(0x0)]
    public DLCodedStr_1 Base;

    /// <summary>Characters the buffer can hold; Characters points here while it is 0, as the empty text</summary>
    [FieldOffset(0x20)]
    [Source("19EA460 allocates when more is asked for and stores the new size here")]
    public ulong Capacity;

    /// <summary>Allocator of the text</summary>
    [FieldOffset(0x28)]
    [Source("19EA460 allocates and frees the text through it")]
    public nint Allocator;
}
