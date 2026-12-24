using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>What CS::ReplayGhostIns points to at 0x670. It has no vtable, so the game doesn't tell its name. Equipment of a player: which slots are in use and the items in them.</summary>
[GameClass("CS::ReplayGhostIns+670")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x11C)]
public unsafe struct ChrAsm
{
    /// <summary>1 one-handed, 2 left weapon in both hands, 3 right weapon in both hands.</summary>
    [FieldOffset(0x0)]
    [Source("getter is virtual 250; CSChrArmStyle.cpp code")]
    public int ArmStyle;

    /// <summary>Left weapon in use, 0 to 2.</summary>
    [FieldOffset(0x4)]
    [Source("4CD760: index times 2")]
    public int LeftWeaponSlot;

    /// <summary>Right weapon in use, 0 to 2.</summary>
    [FieldOffset(0x8)]
    [Source("4CD760: index times 2 plus 1")]
    public int RightWeaponSlot;

    /// <summary>Arrow slot of the first ammunition.</summary>
    [FieldOffset(0xC)]
    [Source("4CD760 and 381220: index times 2 plus 10")]
    public int ArrowSlot1;

    /// <summary>Arrow slot of the second ammunition.</summary>
    [FieldOffset(0x10)]
    [Source("4CD760 and 381220: index times 2 plus 10")]
    public int ArrowSlot2;

    /// <summary>Bolt slot of the first ammunition.</summary>
    [FieldOffset(0x14)]
    [Source("4CD760 and 381220: index times 2 plus 11")]
    public int BoltSlot1;

    /// <summary>Bolt slot of the second ammunition.</summary>
    [FieldOffset(0x18)]
    [Source("4CD760 and 381220: index times 2 plus 11")]
    public int BoltSlot2;

    /// <summary>Item handle of each slot, in the order of EquipParamIds.</summary>
    [FieldOffset(0x1C)]
    [Source("380FC0; 3820F0 loops over 32 entries")]
    public fixed int GaitemHandles[32];

    /// <summary>Param row of each slot: 0 to 5 left and right weapon 1 to 3 in turn, 10 to 13 arrow and bolt 1 and 2 in turn, 16 to 20 armour, 21 to 25 talismans, 26 to 28 relics, 29 to 31 deep relics.</summary>
    [FieldOffset(0x9C)]
    [Source("381100 walks 20h slots; 4CD760 gives the ammo slots; 3817B0 reads the armour, 381350 the talismans, 381160, 2046E0 and 20D8B0 the relics")]
    public fixed int EquipParamIds[32];
}
