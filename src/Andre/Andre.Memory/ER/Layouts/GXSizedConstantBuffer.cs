using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>What GXSR::GXFlverDrawSystem points to at 0x458. It has no vtable, so the game doesn't tell its name. A constant buffer together with its size.</summary>
[GameClass("GXSR::GXFlverDrawSystem+458", Size = 0x10)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x10)]
public unsafe struct GXSizedConstantBuffer
{
    [FieldOffset(0x0)]
    [Source("function 1C26190 makes the GPU buffer here")]
    public nint Buffer;

    /// <summary>Size in bytes.</summary>
    [FieldOffset(0x8)]
    [Source("function 1C26190 stores entry size times count, rounded up to 16 and at most 65536")]
    public int Size;

    [FieldOffset(0xC)]
    [Source("function 1C26190 stores the size of one entry")]
    public int EntrySize;
}
