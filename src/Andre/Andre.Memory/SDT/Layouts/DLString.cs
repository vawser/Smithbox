using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>DLTX::DLBasicString&lt;wchar_t,DLTX::DLStringTraits,3&gt;. Text of the engine library, UTF-16; short texts are kept inside the string</summary>
[GameClass("DLTX::DLBasicString<wchar_t,DLTX::DLStringTraits,3>", Size = 0x30)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x30)]
public unsafe struct DLString
{
    /// <summary>Allocator of the character buffer</summary>
    [FieldOffset(0x0)]
    [Source("1161800 frees the buffer through it")]
    public nint Allocator;

    /// <summary>The text itself if Capacity is 7, else a pointer to it in the first 8 bytes</summary>
    [FieldOffset(0x8)]
    [Source("1161800 frees the pointer here when Capacity is 8 or more")]
    public fixed byte Characters[16];

    /// <summary>Number of characters</summary>
    [FieldOffset(0x18)]
    [Source("1161800 sets it to 0 together with the first character")]
    public ulong Length;

    /// <summary>Characters that fit; 7 means the text is inside the string</summary>
    [FieldOffset(0x20)]
    [Source("1161800 compares it with 8 and resets it to 7")]
    public ulong Capacity;

    /// <summary>Character encoding of the text; 1 for UTF-16</summary>
    [FieldOffset(0x28)]
    [Source("123360, which puts byte text into the string, takes the encoding from here when it is given the default one (3BBE798); 19E3800 counts the characters by it and 19E3620 converts them; 10ABE70 writes 1")]
    public byte Encoding;
}
