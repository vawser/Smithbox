using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>DLTX::DLHybridStr&lt;1,7,DLTX::DLCodedStr&lt;1&gt; &gt;. Light string that keeps up to 7 characters inside itself</summary>
[GameClass("DLTX::DLHybridStr<1,7,DLTX::DLCodedStr<1> >", Vtable = 0x29D2A18, Size = 0x40)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x40)]
public unsafe struct DLHybridStr_1_7_DLCodedStr_1
{
    [FieldOffset(0x0)]
    public DLCodedStr_1 Base;

    /// <summary>Allocator of longer texts</summary>
    [FieldOffset(0x20)]
    [Source("a buffer larger than the inside one is allocated and freed through it")]
    public nint Allocator;

    /// <summary>Characters the allocated buffer can hold; 0 while the text is kept inside</summary>
    [FieldOffset(0x28)]
    [Source("the buffer is freed only if this is not 0; a larger request allocates")]
    public ulong AllocatedCapacity;

    /// <summary>Short text, with its end mark</summary>
    [FieldOffset(0x30)]
    [Source("Characters points here at first")]
    public fixed ushort InlineCharacters[8];
}
