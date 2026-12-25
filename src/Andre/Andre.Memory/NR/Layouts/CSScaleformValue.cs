using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::CSScaleformValue. Value handed between the game and a Scaleform menu, such as a number, a text or an object</summary>
[GameClass("CS::CSScaleformValue", Vtable = 0x2C38BB8, Size = 0x38)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x38)]
public unsafe struct CSScaleformValue
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>Scaleform object that counts the uses of Value; only for values that need it</summary>
    [FieldOffset(0x18)]
    [Source("copy 750F72C takes it over only for a value with bit 6 of TypeFlags and has it add a reference to Value")]
    public nint ObjectInterface;

    /// <summary>Kind of value; bit 6 marks a value that has to be released</summary>
    [FieldOffset(0x20)]
    [Source("0 in the constructor; bit 6 decides in 750F72C whether a reference is added")]
    public uint TypeFlags;

    /// <summary>The value, or a pointer to it</summary>
    [FieldOffset(0x28)]
    [Source("750F72C copies it and passes it to ObjectInterface")]
    public ulong Value;
}
