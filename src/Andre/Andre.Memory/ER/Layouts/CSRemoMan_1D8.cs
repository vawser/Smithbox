using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>What CS::CSRemoMan points to at 0x1D8. It has no vtable, so the game doesn't tell its name.</summary>
[GameClass("CS::CSRemoMan+1D8")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x18)]
public unsafe struct CSRemoMan_1D8
{
    [FieldOffset(0x0)]
    public ulong Unk_0;

    [FieldOffset(0x8)]
    public ulong Unk_8;

    [FieldOffset(0x10)]
    public ulong Unk_10;
}
