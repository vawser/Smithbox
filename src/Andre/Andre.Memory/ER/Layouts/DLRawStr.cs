using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>DLTX::DLRawStr. Base of the engine's light strings: where the text is and how long it is</summary>
[GameClass("DLTX::DLRawStr", Vtable = 0x29D28D8, Size = 0x20)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x20)]
public unsafe struct DLRawStr
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>The text</summary>
    [FieldOffset(0x8)]
    [Source("returned as the text")]
    public nint Characters;

    /// <summary>Number of characters in the text, without the end mark</summary>
    [FieldOffset(0x10)]
    [Source("set to the number of characters copied, also when the text gets shorter; 155030 counts up to the end mark for it")]
    public ulong Length;

    /// <summary>Hash of the text, if IsHashValid</summary>
    [FieldOffset(0x18)]
    [Source("copied to an equal string together with IsHashValid")]
    public uint Hash;

    /// <summary>Bytes per character; 2 for wide text</summary>
    [FieldOffset(0x1C)]
    [Source("byte sizes are divided by it")]
    public ushort CharacterSize;

    /// <summary>Character encoding of the text</summary>
    [FieldOffset(0x1E)]
    [Source("constructor writes 1 for wide text; copying passes it on")]
    public byte Encoding;

    /// <summary>Bit 0: IsHashValid. True if Hash belongs to the current text (cleared whenever the text is handed out for writing)</summary>
    [FieldOffset(0x1F)]
    public byte Flags_1F;
    public readonly bool IsHashValid => (Flags_1F >> 0 & 1) != 0;
}
