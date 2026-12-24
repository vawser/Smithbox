using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>What CS::CSFileImp points to at 0x10. It has no vtable, so the game doesn't tell its name.</summary>
[GameClass("CS::CSFileImp+10")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x8)]
public unsafe struct CSFileImp_10
{
    [FieldOffset(0x0)] public ulong Unk_0;
}
