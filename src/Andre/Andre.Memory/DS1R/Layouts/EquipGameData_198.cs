using System.Runtime.InteropServices;

namespace Andre.Memory.DS1R;

/// <summary>What NS_FRPG::EquipGameData points to at 0x198. It has no vtable, so the game doesn't tell its name.</summary>
[GameClass("NS_FRPG::EquipGameData+198")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x8)]
public unsafe struct EquipGameData_198
{
    [FieldOffset(0x0)]
    public ulong Unk_0;
}
