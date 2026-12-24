using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>What CS::CSRemoMan points to at 0xD8. It has no vtable, so the game doesn't tell its name.</summary>
[GameClass("CS::CSRemoMan+D8")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x8)]
public unsafe struct CSRemoMan_D8
{
    [FieldOffset(0x0)]
    public ulong Unk_0;
}
