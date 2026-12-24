using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>What CS::EquipGameData points to at 0x340. It has no vtable, so the game doesn't tell its name.</summary>
[GameClass("CS::EquipGameData+340")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x10)]
public unsafe struct EquipGameData_340
{
    [FieldOffset(0x0)] public ulong Unk_0;
    [FieldOffset(0x8)] public ulong Unk_8;
}
