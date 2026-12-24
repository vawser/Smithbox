using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>What CSEzWorkPool points to at 0x8. It has no vtable, so the game doesn't tell its name.</summary>
[GameClass("CSEzWorkPool+8")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xF4)]
public unsafe struct CSEzWorkPool_8
{
    [FieldOffset(0x0)]
    public ulong Unk_0;

    [FieldOffset(0xF0)]
    public uint Unk_F0;
}
