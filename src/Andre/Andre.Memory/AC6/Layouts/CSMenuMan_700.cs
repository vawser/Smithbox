using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>What CSMenuMan points to at 0x700. It has no vtable, so the game doesn't tell its name.</summary>
[GameClass("CSMenuMan+700")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x8)]
public unsafe struct CSMenuMan_700
{
    [FieldOffset(0x0)]
    public ulong Unk_0;
}
