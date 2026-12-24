using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>What CSEzWorkPool points to at 0x50. It has no vtable, so the game doesn't tell its name.</summary>
[GameClass("CSEzWorkPool+50")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x8)]
public unsafe struct CSEzWorkPool_50
{
    [FieldOffset(0x0)]
    public ulong Unk_0;
}
