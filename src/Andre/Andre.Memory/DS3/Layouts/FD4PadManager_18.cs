using System.Runtime.InteropServices;

namespace Andre.Memory.DS3;

/// <summary>What FD4::FD4PadManager points to at 0x18. It has no vtable, so the game doesn't tell its name.</summary>
[GameClass("FD4::FD4PadManager+18")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x10)]
public unsafe struct FD4PadManager_18
{
    [FieldOffset(0x8)] public ulong Unk_8;
}
