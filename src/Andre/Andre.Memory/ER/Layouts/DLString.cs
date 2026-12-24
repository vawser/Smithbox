using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>DLTX::DLBasicString&lt;wchar_t,DLTX::DLStringTraits,3&gt;. Text of the engine library, UTF-16; short texts are kept inside the string</summary>
[GameClass("DLTX::DLBasicString<wchar_t,DLTX::DLStringTraits,3>", Size = 0x30)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x30)]
public unsafe struct DLString
{
    /// <summary>Allocator of the character buffer</summary>
    [FieldOffset(0x0)]
    [Source("the buffer is freed through it")]
    public nint Allocator;

    /// <summary>The text itself if Capacity is 7, else a pointer to it in the first 8 bytes</summary>
    [FieldOffset(0x8)]
    [Source("read as a pointer when Capacity is 8 or more, else as text")]
    public fixed byte Characters[16];

    /// <summary>Number of characters in the text</summary>
    [FieldOffset(0x18)]
    [Source("set to the number of characters on assignment")]
    public ulong Length;

    /// <summary>Most characters the current buffer can hold; 7 while the text is kept inside</summary>
    [FieldOffset(0x20)]
    [Source("set to 7 by the constructor; compared with 8 to choose where the text is")]
    public ulong Capacity;

    /// <summary>Character encoding of the text</summary>
    [FieldOffset(0x28)]
    [Source("constructor writes 1 for wide text, 3 for the byte text of a thread name")]
    public byte Encoding;
}
