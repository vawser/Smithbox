using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>What CSEzWorkPool points to at 0x48. It has no vtable, so the game doesn't tell its name.</summary>
[GameClass("CSEzWorkPool+48")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xF8)]
public unsafe struct CSEzWorkPool_48
{
    [FieldOffset(0x0)]
    public ulong Unk_0;

    [FieldOffset(0xF0)]
    public ulong Unk_F0;
}
