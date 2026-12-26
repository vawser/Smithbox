using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>NS_SPRJ::ChrAsm. Equipment of a player: which slots are in use and the items in them</summary>
[GameClass("NS_SPRJ::ChrAsm", Vtable = 0x2A1EDD0, Size = 0xA0)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xA0)]
public unsafe struct ChrAsm
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>0 no weapon in hand, 1 one-handed, 2 left weapon in both hands, 3 right weapon in both hands.</summary>
    [FieldOffset(0x8)]
    [Source("debug menu A0A770 ArmStyle")]
    public int ArmStyle;

    /// <summary>Left weapon in use, 0 to 2.</summary>
    [FieldOffset(0xC)]
    [Source("debug menu A0A770 CurrentWepSlotOffset LEFT; 9CB210 takes slot index times 2")]
    public int LeftWeaponSlot;

    /// <summary>Right weapon in use, 0 to 2.</summary>
    [FieldOffset(0x10)]
    [Source("debug menu A0A770 CurrentWepSlotOffset RIGHT; 9CC430 takes slot index times 2 plus 1")]
    public int RightWeaponSlot;

    /// <summary>Arrows in use for the left weapon.</summary>
    [FieldOffset(0x14)]
    [Source("debug menu A0A770 CurrentWepSlotOffset LEFT_ARROW")]
    public int LeftArrowSlot;

    /// <summary>Arrows in use for the right weapon.</summary>
    [FieldOffset(0x18)]
    [Source("debug menu A0A770 CurrentWepSlotOffset RIGHT_ARROW")]
    public int RightArrowSlot;

    /// <summary>Bolts in use for the left weapon.</summary>
    [FieldOffset(0x1C)]
    [Source("debug menu A0A770 CurrentWepSlotOffset LEFT_BOLT")]
    public int LeftBoltSlot;

    /// <summary>Bolts in use for the right weapon.</summary>
    [FieldOffset(0x20)]
    [Source("debug menu A0A770 CurrentWepSlotOffset RIGHT_BOLT")]
    public int RightBoltSlot;

    /// <summary>Item handle of each slot. 0 to 5 are the left and right weapon 1 to 3 in turn, 6 to 9 arrows and bolts, 10 and 11 weapon slots that stay empty, 12 to 15 the head, body, arm and leg armour, 16 the hair, 17 to 21 unused ring slots. 22 stands for the ninjutsu; 23 and 24 have no use.</summary>
    [FieldOffset(0x24)]
    [Source("9CBE40 returns the handle of a slot after its checks of the slot number; C37BF0 looks up the item; 7B4E10 fills 12 to 15 from equip_Helm, equip_Armer, equip_Gaunt and equip_Leg of CharaInitParam; 7B7120 fills 16 along with PlayerGameData.HairType; 7B4700 empties 10 and 11")]
    public fixed int GaitemHandles[25];

    /// <summary>EquipParamProtector row shown in place of the worn head armour while a SpEffect transforms the player; negative for none.</summary>
    [FieldOffset(0x88)]
    [Source("constructor 9CAFA0 sets -1; A35C00 stores SpEffectVfxParam.transformProtectorId of an active SpEffect; E7B000 loads the head armour from it when it isn't negative")]
    public int HeadModelOverride;

    /// <summary>EquipParamProtector set shown in place of the worn body, arm and leg armour while a SpEffect transforms the player; negative for none.</summary>
    [FieldOffset(0x8C)]
    [Source("constructor 9CAFA0 sets -1; A35C00 stores transformProtectorId here instead when SpEffectVfxParam.isFullBodyTransformProtectorId is set; E7B000 adds 1000, 2000 and 3000 for the body, arm and leg armour")]
    public int ArmourModelOverride;

    /// <summary>A bolt is loaded, one for each weapon slot in the order of GaitemHandles.</summary>
    [FieldOffset(0x90)]
    [Source("debug menu A0A770, bolt loading of left and right weapon 1 to 3; 9CCD70 sets one by weapon slot")]
    public fixed bool AreBoltsLoaded[12];
}
