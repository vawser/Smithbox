using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>DLTX::DLHybridStr&lt;1,7,DLTX::DLCodedStr&lt;1&gt; &gt;. Light string that keeps up to 7 characters inside itself</summary>
[GameClass("DLTX::DLHybridStr<1,7,DLTX::DLCodedStr<1> >", Vtable = 0x2BDAD70, Size = 0x40)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x40)]
public unsafe struct DLHybridStr_1_7_DLCodedStr_1
{
    [FieldOffset(0x0)]
    public DLCodedStr_1 Base;

    /// <summary>Allocator of longer texts</summary>
    [FieldOffset(0x20)]
    [Source("destructor 1BF8C20 frees the text through it when AllocatedCapacity is not 0")]
    public nint Allocator;

    /// <summary>Characters the allocated buffer can hold; 0 while the text is kept inside</summary>
    [FieldOffset(0x28)]
    [Source("destructor 1BF8C20 only frees the text if it is not 0; constructor 5C4A2F9 clears it")]
    public ulong AllocatedCapacity;

    /// <summary>Short text, with its end mark</summary>
    [FieldOffset(0x30)]
    [Source("constructor 5C4A2F9 points Characters here and writes an end mark")]
    public fixed ushort InlineCharacters[8];
}
