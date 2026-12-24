using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>What CSEzWorkPool points to at 0x18. It has no vtable, so the game doesn't tell its name.</summary>
[GameClass("CSEzWorkPool+18")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xF8)]
public unsafe struct CSEzWorkPool_18
{
    [FieldOffset(0x0)]
    public ulong Unk_0;

    [FieldOffset(0xF0)]
    public ulong Unk_F0;
}
