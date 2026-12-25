using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>DLTX::DLRawStr</summary>
[GameClass("DLTX::DLRawStr", Vtable = 0x4235B68, Size = 0x20)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x20)]
public unsafe struct DLRawStr
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>The text</summary>
    [FieldOffset(0x8)]
    [Source("the copy 26ADE0 reads and writes the text through it")]
    public nint Characters;

    /// <summary>Number of characters in the text, without the end mark</summary>
    [FieldOffset(0x10)]
    [Source("26ADE0 copies one character more than this, for the end mark, and stores it in the copy")]
    public ulong Length;

    /// <summary>Hash of the text, if IsHashValid</summary>
    [FieldOffset(0x18)]
    [Source("269ED0 copies it to an equal string and sets IsHashValid there")]
    public uint Hash;

    /// <summary>Bytes per character; 2 for wide text</summary>
    [FieldOffset(0x1C)]
    [Source("26ADE0 multiplies the length by it to get bytes")]
    public ushort CharacterSize;

    /// <summary>Character encoding of the text; 1 for wide text</summary>
    [FieldOffset(0x1E)]
    [Source("26ADE0 only copies directly when both strings have the same; else it converts")]
    public byte Encoding;

    /// <summary>Bit 0: IsHashValid. True if Hash belongs to the current text (269ED0 tests and sets it (mask 01); 17372A0 clears it when the text changes)</summary>
    [FieldOffset(0x1F)]
    public byte Flags_1F;
    public readonly bool IsHashValid => (Flags_1F >> 0 & 1) != 0;
}
