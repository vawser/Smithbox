using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>What CSEzWorkPool points to at 0x10. It has no vtable, so the game doesn't tell its name.</summary>
[GameClass("CSEzWorkPool+10")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x8)]
public unsafe struct CSEzWorkPool_10
{
    [FieldOffset(0x0)]
    public ulong Unk_0;
}
