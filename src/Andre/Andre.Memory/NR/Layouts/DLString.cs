using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>DLTX::DLBasicString&lt;wchar_t,DLTX::DLStringTraits,3&gt;. Text of the engine library, UTF-16; short texts are kept inside the string</summary>
[GameClass("DLTX::DLBasicString<wchar_t,DLTX::DLStringTraits,3>", Size = 0x30)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x30)]
public unsafe struct DLString
{
    /// <summary>Allocator of the character buffer</summary>
    [FieldOffset(0x0)]
    [Source("destructor DCBFB0 frees the buffer of the string at 68 through it")]
    public nint Allocator;

    /// <summary>The text itself if Capacity is 7, else a pointer to it in the first 8 bytes</summary>
    [FieldOffset(0x8)]
    [Source("DCC850 reads it as a pointer when Capacity is 8 or more, else as text")]
    public fixed byte Characters[16];

    /// <summary>Number of characters in the text</summary>
    [FieldOffset(0x18)]
    [Source("DCBFB0 clears it when it empties the text")]
    public ulong Length;

    /// <summary>Most characters the current buffer can hold; 7 while the text is kept inside</summary>
    [FieldOffset(0x20)]
    [Source("DCC850 sets it to 7 and compares it with 8 to choose where the text is")]
    public ulong Capacity;

    /// <summary>Character encoding of the text</summary>
    [FieldOffset(0x28)]
    [Source("constructor writes 1 for wide text (DCBC60, DCC850)")]
    public byte Encoding;
}
