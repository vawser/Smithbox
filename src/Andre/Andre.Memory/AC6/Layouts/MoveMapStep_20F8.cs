using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>What CS::MoveMapStep points to at 0x20F8. It has no vtable, so the game doesn't tell its name.</summary>
[GameClass("CS::MoveMapStep+20F8")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x8)]
public unsafe struct MoveMapStep_20F8
{
    [FieldOffset(0x0)]
    public ulong Unk_0;
}
