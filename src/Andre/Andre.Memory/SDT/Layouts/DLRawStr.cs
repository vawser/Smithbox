using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>DLTX::DLRawStr. Base of the engine's light strings: where the text is and how long it is</summary>
[GameClass("DLTX::DLRawStr", Vtable = 0x2945440, Size = 0x20)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x20)]
public unsafe struct DLRawStr
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>The text</summary>
    [FieldOffset(0x8)]
    [Source("2F4900 and 2F5430 copy the text from it")]
    public nint Characters;

    /// <summary>Number of characters</summary>
    [FieldOffset(0x10)]
    [Source("2F5430 sets it to the number of characters copied")]
    public ulong Length;

    /// <summary>Hash of the text, if IsHashValid</summary>
    [FieldOffset(0x18)]
    [Source("2F4900 copies it only when IsHashValid is set in the source")]
    public uint Hash;

    /// <summary>Bytes per character; 2 for wide text</summary>
    [FieldOffset(0x1C)]
    [Source("2F5430 multiplies the length by it for the bytes to copy")]
    public ushort CharacterSize;

    /// <summary>Character encoding of the text</summary>
    [FieldOffset(0x1E)]
    [Source("2F5430 passes it on to the copy")]
    public byte Encoding;

    /// <summary>Bit 0: IsHashValid. True if Hash belongs to the current text (2F4900 sets it (mask 01) together with Hash; 2F5430 clears it when the text changes)</summary>
    [FieldOffset(0x1F)]
    public byte Flags_1F;
    public readonly bool IsHashValid => (Flags_1F >> 0 & 1) != 0;
}
