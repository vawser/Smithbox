using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>DLTX::DLBasicString&lt;wchar_t,DLTX::DLStringTraits,3&gt;. Text of the engine library, UTF-16; short texts are kept inside the string</summary>
[GameClass("DLTX::DLBasicString<wchar_t,DLTX::DLStringTraits,3>", Size = 0x30)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x30)]
public unsafe struct DLString
{
    /// <summary>Allocator of the character buffer</summary>
    [FieldOffset(0x0)]
    [Source("173FD40 frees a long text through it")]
    public nint Allocator;

    /// <summary>The text itself if Capacity is 7, else a pointer to it in the first 8 bytes</summary>
    [FieldOffset(0x8)]
    [Source("173FD40 reads it as a pointer when Capacity is 8 or more, else as text")]
    public fixed byte Characters[16];

    /// <summary>Number of characters in the text</summary>
    [FieldOffset(0x18)]
    [Source("constructor 3230480 of a pad clears the one of its string")]
    public ulong Length;

    /// <summary>Most characters the current buffer can hold; 7 while the text is inside the string</summary>
    [FieldOffset(0x20)]
    [Source("constructor 3230480 of a pad stores 7; 2F02DB0 compares it with 8 to choose where the text is")]
    public ulong Capacity;

    /// <summary>Character encoding of the text</summary>
    [FieldOffset(0x28)]
    [Source("constructor 3230480 of a pad stores 1 for this wide text; 173FD40 stores 3 for a byte text")]
    public byte Encoding;
}
