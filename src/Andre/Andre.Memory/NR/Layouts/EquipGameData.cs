using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::EquipGameData. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("CS::EquipGameData", Vtable = 0x2BE4970)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x2F8)]
public unsafe struct EquipGameData
{
    [FieldOffset(0x0)] public nint Vtable;

    /// <summary>vtable of an embedded CS::IGameDataElem, whose own fields aren't traced</summary>
    [FieldOffset(0x1C8)] public nint IGameDataElem;

    /// <summary>vtable of an embedded CS::IGameDataElem, whose own fields aren't traced</summary>
    [FieldOffset(0x248)] public nint IGameDataElem_248;

    /// <summary>Points to a CS::GestureEquipData</summary>
    [FieldOffset(0x2F0)] public nint GestureEquipData;
}
