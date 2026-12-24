using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>What CS::CSFileImp points to at 0x40. It has no vtable, so the game doesn't tell its name.</summary>
[GameClass("CS::CSFileImp+40")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x10)]
public unsafe struct CSFileImp_40
{
    [FieldOffset(0x0)] public ulong Unk_0;
    [FieldOffset(0x8)] public ulong Unk_8;
}
