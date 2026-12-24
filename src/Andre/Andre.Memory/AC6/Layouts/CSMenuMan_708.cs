using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>What CSMenuMan points to at 0x708. It has no vtable, so the game doesn't tell its name.</summary>
[GameClass("CSMenuMan+708")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x8)]
public unsafe struct CSMenuMan_708
{
    [FieldOffset(0x0)]
    public ulong Unk_0;
}
