using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>What CS::EquipGameData points to at 0x338. It has no vtable, so the game doesn't tell its name.</summary>
[GameClass("CS::EquipGameData+338")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x4010)]
public unsafe struct EquipGameData_338
{
    [FieldOffset(0x4008)] public ulong Unk_4008;
}
