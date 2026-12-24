using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>What CS::CSFileImp points to at 0x10. It has no vtable, so the game doesn't tell its name.</summary>
[GameClass("CS::CSFileImp+10")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xE0)]
public unsafe struct CSFileImp_10
{
    [FieldOffset(0xD0)] public ulong Unk_D0;
    [FieldOffset(0xD8)] public ulong Unk_D8;
}
