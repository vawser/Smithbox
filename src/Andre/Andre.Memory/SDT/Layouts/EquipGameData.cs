using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>NS_SPRJ::EquipGameData. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("NS_SPRJ::EquipGameData", Vtable = 0x29C4730)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x358)]
public unsafe struct EquipGameData
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0x98)]
    public ChrAsm ChrAsm;

    [FieldOffset(0x138)]
    public DbgMenuChrAsm* DbgMenuChrAsm;

    /// <summary>vtable of an embedded NS_SPRJ::ChrBodyScale, whose own fields aren't traced</summary>
    [FieldOffset(0x140)]
    public nint ChrBodyScale;

    [FieldOffset(0x168)]
    public EquipInventoryData EquipInventoryData;

    /// <summary>Points to a NS_SPRJ::EquipMagicData</summary>
    [FieldOffset(0x288)]
    public nint EquipMagicData;

    /// <summary>vtable of an embedded NS_SPRJ::EquipItemData, whose own fields aren't traced</summary>
    [FieldOffset(0x290)]
    public nint EquipItemData;

    /// <summary>Points to a NS_SPRJ::EquipThrowSkillData</summary>
    [FieldOffset(0x340)]
    public nint EquipThrowSkillData;

    /// <summary>Points to a NS_SPRJ::GestureEquipData</summary>
    [FieldOffset(0x348)]
    public nint GestureEquipData;

    [FieldOffset(0x350)]
    public EquipGameData_350* Unk_350;
}
