using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>CS::CSScaleformValue. Value handed between the game and a Scaleform menu, such as a number, a text or an object</summary>
[GameClass("CS::CSScaleformValue", Vtable = 0x38DF450, Size = 0x38)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x38)]
public unsafe struct CSScaleformValue
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>Scaleform object that counts the uses of Value; only for values that need it</summary>
    [FieldOffset(0x18)]
    [Source("copy C737E0 takes it over only for a value with bit 6 of TypeFlags and has it add a reference to Value")]
    public nint ObjectInterface;

    /// <summary>Kind of value; bit 6 marks a value that has to be released</summary>
    [FieldOffset(0x20)]
    [Source("0 in the constructor; bit 6 decides in C737E0 whether a reference is added")]
    public uint TypeFlags;

    /// <summary>The value, or a pointer to it</summary>
    [FieldOffset(0x28)]
    [Source("C737E0 copies it and passes it to ObjectInterface")]
    public ulong Value;
}
