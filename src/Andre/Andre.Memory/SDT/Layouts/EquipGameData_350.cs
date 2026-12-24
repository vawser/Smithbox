using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>What NS_SPRJ::EquipGameData points to at 0x350. It has no vtable, so the game doesn't tell its name.</summary>
[GameClass("NS_SPRJ::EquipGameData+350")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x4010)]
public unsafe struct EquipGameData_350
{
    [FieldOffset(0x4008)]
    public ulong Unk_4008;
}
