using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>What CSSound points to at 0x4028. It has no vtable, so the game doesn't tell its name.</summary>
[GameClass("CSSound+4028")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x10)]
public unsafe struct CSSound_4028
{
    [FieldOffset(0x8)]
    public ulong Unk_8;
}
