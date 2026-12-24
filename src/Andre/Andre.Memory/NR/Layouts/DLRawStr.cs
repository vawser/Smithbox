using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>DLTX::DLRawStr. Base of the engine's light strings: where the text is and how long it is</summary>
[GameClass("DLTX::DLRawStr", Vtable = 0x2BD9F38, Size = 0x20)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x20)]
public unsafe struct DLRawStr
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>The text</summary>
    [FieldOffset(0x8)]
    [Source("the copy 114AC0 reads and writes the text through it")]
    public nint Characters;

    /// <summary>Number of characters in the text, without the end mark</summary>
    [FieldOffset(0x10)]
    [Source("114AC0 copies one character more than this, for the end mark, and stores it in the copy")]
    public ulong Length;

    /// <summary>Hash of the text, if IsHashValid</summary>
    [FieldOffset(0x18)]
    [Source("114A50 copies it to an equal string and sets IsHashValid there")]
    public uint Hash;

    /// <summary>Bytes per character; 2 for wide text</summary>
    [FieldOffset(0x1C)]
    [Source("114AC0 multiplies the length by it to get bytes")]
    public ushort CharacterSize;

    /// <summary>Character encoding of the text; 1 for wide text</summary>
    [FieldOffset(0x1E)]
    [Source("114AC0 only copies directly when both strings have the same; else it converts")]
    public byte Encoding;

    /// <summary>Bit 0: IsHashValid. True if Hash belongs to the current text (114A50 tests and sets it (mask 01); F9B010 clears it when the text changes)</summary>
    [FieldOffset(0x1F)]
    public byte Flags_1F;
    public readonly bool IsHashValid => (Flags_1F >> 0 & 1) != 0;
}
