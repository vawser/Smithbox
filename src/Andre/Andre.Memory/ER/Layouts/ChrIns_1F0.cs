using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>What CS::ChrIns points to at 0x1F0. It has no vtable, so the game doesn't tell its name.</summary>
[GameClass("CS::ChrIns+1F0")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x38)]
public unsafe struct ChrIns_1F0
{
    [FieldOffset(0x0)] public ulong Unk_0;
    [FieldOffset(0x30)] public ulong Unk_30;
}
