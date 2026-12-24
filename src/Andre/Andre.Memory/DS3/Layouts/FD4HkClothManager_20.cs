using System.Runtime.InteropServices;

namespace Andre.Memory.DS3;

/// <summary>What FD4HkClothManager points to at 0x20. It has no vtable, so the game doesn't tell its name.</summary>
[GameClass("FD4HkClothManager+20")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x40)]
public unsafe struct FD4HkClothManager_20
{
    [FieldOffset(0x0)]
    public ulong Unk_0;

    [FieldOffset(0x38)]
    public ulong Unk_38;
}
