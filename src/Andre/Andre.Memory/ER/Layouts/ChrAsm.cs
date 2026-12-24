using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>What CS::PlayerIns points to at 0x638. It has no vtable, so the game doesn't tell its name. Equipment of a player: which slots are in use and the items in them.</summary>
[GameClass("CS::PlayerIns+638")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xD4)]
public unsafe struct ChrAsm
{
    /// <summary>1 one-handed, 2 left weapon in both hands, 3 right weapon in both hands.</summary>
    [FieldOffset(0x8)]
    [Source("getter is virtual 250; CSChrArmStyle.cpp code")]
    public int ArmStyle;

    /// <summary>Left weapon in use, 0 to 2.</summary>
    [FieldOffset(0xC)]
    [Source("4C55C0 and 3BE440: index times 2")]
    public int LeftWeaponSlot;

    /// <summary>Right weapon in use, 0 to 2.</summary>
    [FieldOffset(0x10)]
    [Source("4C55C0 and 3BE440: index times 2 plus 1")]
    public int RightWeaponSlot;

    /// <summary>Arrow slot of the first ammunition.</summary>
    [FieldOffset(0x14)]
    [Source("4C55C0: index times 2 plus 6")]
    public int ArrowSlot1;

    /// <summary>Arrow slot of the second ammunition.</summary>
    [FieldOffset(0x18)]
    [Source("4C55C0: index times 2 plus 6")]
    public int ArrowSlot2;

    /// <summary>Bolt slot of the first ammunition.</summary>
    [FieldOffset(0x1C)]
    [Source("4C55C0: index times 2 plus 7")]
    public int BoltSlot1;

    /// <summary>Bolt slot of the second ammunition.</summary>
    [FieldOffset(0x20)]
    [Source("4C55C0: index times 2 plus 7")]
    public int BoltSlot2;

    /// <summary>Item handle of each slot, in the order of EquipParamIds.</summary>
    [FieldOffset(0x24)]
    [Source("3BE1C0")]
    public fixed int GaitemHandles[22];

    /// <summary>Param row of each slot: 0 to 5 left and right weapon 1 to 3 in turn, 6 to 9 arrow and bolt 1 and 2 in turn, 12 head, 13 chest, 14 arms, 15 legs.</summary>
    [FieldOffset(0x7C)]
    [Source("3BE1C0; 3BE960 adds 12 to the armour part")]
    public fixed int EquipParamIds[22];
}
