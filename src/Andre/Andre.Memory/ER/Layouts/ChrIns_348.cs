using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>What CS::ChrIns points to at 0x348. It has no vtable, so the game doesn't tell its name.</summary>
[GameClass("CS::ChrIns+348")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x18)]
public unsafe struct ChrIns_348
{
    [FieldOffset(0x0)]
    public ulong Unk_0;

    [FieldOffset(0x8)]
    public ulong Unk_8;

    [FieldOffset(0x10)]
    public ulong Unk_10;
}
