using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>NS_SPRJ::MenuMan. Menu manager for what the game world and the scripts share with the menus: menu flags, dialogs, HUD gauges, markers and loading screens</summary>
[GameClass("NS_SPRJ::MenuMan", Vtable = 0x29F3AD0, Size = 0x3310)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x3310)]
public unsafe struct MenuMan
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>Debug: meant to draw the layout of the menu part under the cursor. Nothing was found that uses it in this game</summary>
    [FieldOffset(0x14)]
    [Source("debug menu 8C8260, \"Draw Layout on Cursor\"; nothing else was found that reads it")]
    public bool DrawLayoutOnCursor;

    /// <summary>Debug: meant to draw the layout of the last part only. Nothing was found that uses it in this game</summary>
    [FieldOffset(0x15)]
    [Source("debug menu 8C8260, \"Draw Layout only Last\"; nothing else was found that reads it")]
    public bool DrawLayoutOnlyLast;

    /// <summary>Debug: meant to write the position next to the drawn layouts. Nothing was found that uses it in this game</summary>
    [FieldOffset(0x16)]
    [Source("debug menu 8C8260, \"Draw Layout Disp Pos\"; nothing else was found that reads it")]
    public bool DrawLayoutPosition;

    /// <summary>Debug: meant to draw the layout of registered parts only. Nothing was found that uses it in this game</summary>
    [FieldOffset(0x17)]
    [Source("debug menu 8C8260, \"Draw Layout only Registed\"; nothing else was found that reads it")]
    public bool DrawLayoutOnlyRegistered;

    /// <summary>True to show the action button prompts</summary>
    [FieldOffset(0x18)]
    [Source("config \"MenuMan.ShowActionButton\"; debug menu 8C8260, \"Show Action Button\"; read by E337A0")]
    public bool ShowActionButton;

    /// <summary>True to hide the HUD</summary>
    [FieldOffset(0x19)]
    [Source("debug menu 8C8260, \"Hide FE\"; read by CF5550 and 10FDE10")]
    public bool IsHudHidden;

    /// <summary>True to hide every menu and the HUD</summary>
    [FieldOffset(0x1A)]
    [Source("debug menu 8C8260, \"Hide All Menu\"; read by 10FDE10")]
    public bool IsAllMenuHidden;

    /// <summary>Not named yet. Seen: returned by 8C57E0; returned by A814E0; asked for through 8C57E0 by A814E0.</summary>
    [FieldOffset(0x1B)]
    public byte Unk_1B;

    /// <summary>Not named yet. Seen: returned by A85C00 virtual std::_Func_impl&lt;&lt;lambda_554bc2edb3460b2133d153dd5ea2b84d&gt;,std::allocator&lt;int&gt;,bool&gt;[10]; returned by A8CAD0 virtual std::_Func_impl&lt;&lt;lambda_d5333fbeb0bbe91757016f6e6a4e987f&gt;,std::allocator&lt;int&gt;,bool&gt;[10]; returned by 8C57D0.</summary>
    [FieldOffset(0x1C)]
    public byte Unk_1C;

    /// <summary>First of 1000 menu flags that scripts and menus use to talk to each other; this one says if menus may be shown</summary>
    [FieldOffset(0x20)]
    [Source("menu flag 0; 8C6BF0 writes it, 8C4F20 tests it; \"Flag[%d]\" of the debug menu 8C8260")]
    public int IsMenuAllowed;

    /// <summary>Not named yet. Seen: set to 0.</summary>
    [FieldOffset(0x38)]
    public uint Unk_38;

    /// <summary>State of the main menu, 0 when it is closed</summary>
    [FieldOffset(0x40)]
    [Source("menu flag 8; gives bit 6 of IsShowMenu (8C58E0)")]
    public int MainMenuState;

    /// <summary>What kind of talk is running: 0 none, 1 shop message, 4 talk text</summary>
    [FieldOffset(0x44)]
    [Source("menu flag 9; debug menu 8C8260, \"Start Talk Scene\"; 8B61D0 sets 4 for talk text, 8B6220 sets 1 for a shop message")]
    public int TalkState;

    /// <summary>State of the general message dialog, 0 when none is open</summary>
    [FieldOffset(0x64)]
    [Source("menu flag 17; opening a MessageBoxDialog (DE53B0) sets 1 or 11, its destructor DE7440 sets 0; 8B6380 tests it")]
    public int GeneralDialogState;

    /// <summary>Not named yet. Seen: set to 0.</summary>
    [FieldOffset(0x78)]
    public uint Unk_78;

    /// <summary>Not named yet. Seen: compared with 0; set to 1; set to 2.</summary>
    [FieldOffset(0xA0)]
    public uint Unk_A0;

    /// <summary>State of the old window with information messages, 0 when it is closed. Stays 0 while NewMenuSystem exists, which then opens the message window itself</summary>
    [FieldOffset(0xAC)]
    [Source("menu flag 35; 8CB250 would set 1 to 4, but only while there is no NewMenuSystem; Lua IsShowMenu_InfoMenu reads it")]
    public int InfoMenuState;

    /// <summary>State of the travel menu of the sculptor's idols</summary>
    [FieldOffset(0xB0)]
    [Source("menu flag 36; 8CFC00 sets 1 or 3 after reading BonfireWarpParam")]
    public int WarpMenuState;

    /// <summary>1 while a loading screen is shown</summary>
    [FieldOffset(0xD0)]
    [Source("menu flag 44; the LoadingScreen constructor D91410 sets 1, its destructor 0")]
    public int IsLoadingScreenShown;

    /// <summary>1 while a message that an event script asked for is to be shown by the old menus. Stays 0 while NewMenuSystem exists, which then shows the message itself</summary>
    [FieldOffset(0xF8)]
    [Source("menu flag 54; 8C7160 sets 1 after it stored an event text with 8C7220, but E15BD0 (Lua RecallMenuEvent, 67A7E0) calls it only while there is no NewMenuSystem; SprjLuaEventConditionRequestMenu is met while it is 0")]
    public int IsMenuRequested;

    /// <summary>1 while captions are shown</summary>
    [FieldOffset(0xFC)]
    [Source("menu flag 55; debug menu 8C8260, \"caption flag\"; used by CaptionMenuWindow D5FDE0")]
    public int IsCaptionShown;

    /// <summary>Not named yet. Seen: compared with 0; set to 1.</summary>
    [FieldOffset(0x104)]
    public uint Unk_104;

    [FieldOffset(0x124)]
    public uint Unk_124;

    /// <summary>Not named yet. Seen: compared with NS_SPRJ::SprjLuaEventConditionTextEffect+20; returned by 8C5240; passed as xmm0 to 68CC90.</summary>
    [FieldOffset(0x19C)]
    public uint Unk_19C;

    /// <summary>Answer given in the last dialog: 0 cancelled, 1 and up the pressed button, -1 for none yet</summary>
    [FieldOffset(0x1B8)]
    [Source("menu flag 102; the MessageBoxDialog sets the number of the pressed button from 1 (DE8100) or 0 when it is cancelled (DEC990), through 8B6B90; 8C4AC0 resets it to -1")]
    public int DialogResult;

    /// <summary>Meant for the inventory entry selected in the menu. Not used in this game</summary>
    [FieldOffset(0x1BC)]
    [Source("debug menu 8C8260, \"Selected_InvenId\"; nothing else was found that uses it")]
    public int SelectedInventoryId;

    /// <summary>Meant for the inventory entry to go back to after dropping an item. Not used in this game</summary>
    [FieldOffset(0x1C0)]
    [Source("debug menu 8C8260, \"DropRet_InvenId\"; nothing else was found that uses it")]
    public int DropReturnInventoryId;

    /// <summary>Meant for the equipment slot selected in the menu. Not used in this game</summary>
    [FieldOffset(0x1C4)]
    [Source("debug menu 8C8260, \"Selected_InvenSlot\"; nothing else was found that uses it")]
    public int SelectedInventorySlot;

    /// <summary>Meant for the page of the inventory menu. Not used in this game</summary>
    [FieldOffset(0x1C8)]
    [Source("debug menu 8C8260, \"Inventory_PageState\"; nothing else was found that uses it")]
    public int InventoryPageState;

    /// <summary>Meant for the selected entry in the sorted inventory list. Not used in this game</summary>
    [FieldOffset(0x1CC)]
    [Source("debug menu 8C8260, \"Selected_SortInvenId\"; nothing else was found that uses it")]
    public int SelectedSortedInventoryId;

    /// <summary>Meant for the kind of tab opened in the menu. Not used in this game, only set to 0</summary>
    [FieldOffset(0x214)]
    [Source("menu flag 125; debug menu 8C8260, \"MenuTab_Type\"; 8B61A0 sets 0, nothing else was found that uses it")]
    public int MenuTabType;

    /// <summary>Not named yet. Seen: tested for 0; set to 0; set to 1.</summary>
    [FieldOffset(0x284)]
    public uint Unk_284;

    /// <summary>Not named yet. Seen: compared with 0; set through 8C6900 to 0, by DE5DE0 sets up or destroys SystemDialog; set to argument rcx.</summary>
    [FieldOffset(0x2A0)]
    public uint Unk_2A0;

    /// <summary>Not named yet. Seen: compared with 1; set to 0.</summary>
    [FieldOffset(0x2C4)]
    public uint Unk_2C4;

    /// <summary>1 in the frames in which a script keeps the menu from opening</summary>
    [FieldOffset(0x2C8)]
    [Source("menu flag 170; debug \"OutMenu_MenuBrake\"; Lua SetMenuBrake (8C6B80); cleared in each update 8CBA10")]
    public int IsMenuBraked;

    /// <summary>1 to keep the menus from taking input</summary>
    [FieldOffset(0x2D0)]
    [Source("menu flag 172; debug \"Menu Pad State\"; 8C6BB0 writes the opposite of its argument")]
    public int IsMenuPadDisabled;

    /// <summary>1 when menus are switched off</summary>
    [FieldOffset(0x2D4)]
    [Source("menu flag 173; debug \"Menu Visible State\"; 8C6BF0 writes the opposite of its argument")]
    public int IsMenuDisabled;

    /// <summary>Not named yet. Seen: passed as r8 to 8CF740; set to NS_SPRJ::MenuMan+2D8.</summary>
    [FieldOffset(0x2D8)]
    public uint Unk_2D8;

    /// <summary>1 when a script keeps sub menus from opening</summary>
    [FieldOffset(0x2DC)]
    [Source("menu flag 175; Lua SetSubMenuBrake")]
    public int IsSubMenuBraked;

    /// <summary>1 to keep popup menus from opening</summary>
    [FieldOffset(0x2E8)]
    [Source("menu flag 178; config \"MenuMan.DisablePopupMenu\"; debug menu 8C8260; kept when the flags are cleared (8C6040)")]
    public int IsPopupMenuDisabled;

    /// <summary>Not named yet. Seen: compared with NS_SPRJ::MenuMan+44 TalkState.</summary>
    [FieldOffset(0x35C)]
    public uint Unk_35C;

    /// <summary>Not named yet. Seen: set through 8C5FF0 to 1, by 8CCA30; set through 8C5FF0 to 2, by 8CCA30; set through 8C5FF0 to 6, by 8CCA30.</summary>
    [FieldOffset(0x388)]
    public uint Unk_388;

    /// <summary>1 when the player did something in the shop</summary>
    [FieldOffset(0x394)]
    [Source("menu flag 221, label IsAnyActBasicShop; set by DD3FA0, read by 11C13B0 for ESD, cleared by ESD command 35")]
    public int HasUsedBasicShop;

    /// <summary>1 when the player repaired something; no menu of this game sets it</summary>
    [FieldOffset(0x398)]
    [Source("menu flag 222, label IsAnyActFixShop; read by 11C13B0 for ESD, cleared by ESD command 35; apart from the debug function 8CD0B0 nothing sets it: DE1DC0 and DE2600 set flags from the window table 3B0F590, which doesn't hold this one")]
    public int HasUsedFixShop;

    /// <summary>1 when the player upgraded a weapon in the last menu; no menu of this game sets it</summary>
    [FieldOffset(0x39C)]
    [Source("menu flag 223, label IsAnyActCustomShopWep; read by 11C13B0 for ESD, cleared by ESD command 35; only the debug function 8CD0B0 sets it, it is not in the window table 3B0F590")]
    public int HasUsedWeaponShop;

    /// <summary>1 when the player upgraded protective gear in the last menu; no menu of this game sets it</summary>
    [FieldOffset(0x3A0)]
    [Source("menu flag 224, label IsAnyActCustomShopPro; read by 11C13B0 for ESD, cleared by ESD command 35; only the debug function 8CD0B0 sets it, it is not in the window table 3B0F590")]
    public int HasUsedProtectorShop;

    /// <summary>1 when the player changed the base of an item in the last menu</summary>
    [FieldOffset(0x3A4)]
    [Source("menu flag 225, label IsAnyActCustomShopBaseChange; set by DDB240, read by 11C13B0 for ESD, cleared by ESD command 35")]
    public int HasUsedBaseChangeShop;

    /// <summary>1 when the player sold something in the last menu</summary>
    [FieldOffset(0x3A8)]
    [Source("menu flag 226, label IsAnyActSellShop; set by DDB320")]
    public int HasUsedSellShop;

    /// <summary>1 when the player changed the equipped magic in the last menu; no menu of this game sets it</summary>
    [FieldOffset(0x3AC)]
    [Source("menu flag 227, label IsAnyActMagicEquip; read by 11C13B0 for ESD, cleared by ESD command 35; only the debug function 8CD0B0 sets it, it is not in the window table 3B0F590")]
    public int HasChangedMagic;

    /// <summary>1 when the player raised a level in the last menu; no menu of this game sets it</summary>
    [FieldOffset(0x3B0)]
    [Source("menu flag 228, label IsAnyActSoulLvUp; read by 11C13B0 for ESD, cleared by ESD command 35; only the debug function 8CD0B0 sets it, it is not in the window table 3B0F590")]
    public int HasLeveledUp;

    /// <summary>Not named yet. Seen: compared with 0.</summary>
    [FieldOffset(0x3B4)]
    public uint Unk_3B4;

    /// <summary>1 when a return to the title screen is asked for</summary>
    [FieldOffset(0x3E8)]
    [Source("menu flag 242; Lua RegistReturnTitle; tested by A71190")]
    public int IsTitleReturnAsked;

    /// <summary>1 when the return to the title screen is confirmed</summary>
    [FieldOffset(0x3EC)]
    [Source("menu flag 243; Lua Check_ReturnTitle (8C2B30)")]
    public int IsTitleReturnConfirmed;

    /// <summary>Not named yet. Seen: compared with 0.</summary>
    [FieldOffset(0x408)]
    public uint Unk_408;

    /// <summary>State of the loading screen in the old menus: 0 none, 1 asked for, 3 end asked for. Not used in this game, stays 0</summary>
    [FieldOffset(0xFC0)]
    [Source("debug \"Nowloading State\"; 8C7850 would set 1 and 8C3E60 3, but only if 8C4670 were false, and it is always true (973DF0)")]
    public int LoadingState;

    /// <summary>Kind of loading screen to show</summary>
    [FieldOffset(0xFC4)]
    [Source("debug \"Nowloading Screen ID\"; 8C6D50 writes it")]
    public int LoadingScreenId;

    /// <summary>Step of the map change that is running</summary>
    [FieldOffset(0xFC8)]
    [Source("debug menu 8C8260, \"MoveMapStep StepNo\"")]
    public int MapMoveStep;

    /// <summary>Seconds the running map change has taken</summary>
    [FieldOffset(0xFCC)]
    [Source("debug menu 8C8260, \"MoveMapStep UpdateTime\", shown against a maximum of 600")]
    public float MapMoveTime;

    /// <summary>Message ID of the talk text on the screen</summary>
    [FieldOffset(0xFD4)]
    [Source("debug menu 8C8260, \"Talk Msg Id\"")]
    public int TalkMessageId;

    /// <summary>True to show the icon beside the talk text</summary>
    [FieldOffset(0xFD8)]
    [Source("debug menu 8C8260, \"Icon Enable\"; written by 8C7450")]
    public bool IsTalkIconShown;

    /// <summary>Message ID of the shop text on the screen; the menus of this game only ever store -1</summary>
    [FieldOffset(0xFE0)]
    [Source("debug menu 8C8260, \"Shop Msg Id\"; written by 8C7510, whose two callers (E182D0, E18610) both pass -1")]
    public int ShopMessageId;

    /// <summary>Seconds the action button prompt stays hidden; stays 0 in this game</summary>
    [FieldOffset(0x1004)]
    [Source("debug menu 8C8260, \"UnVisible Time\"; 8CB250 opens no message window while it is above 0; only the constructor writes it")]
    public float ActionButtonHideTime;

    /// <summary>First of 6 places where an action button prompt can be shown, each 0x50 bytes</summary>
    [FieldOffset(0x1010)]
    [Source("8C4C50 returns entry n at 1010 + 50h * n")]
    public ActionSpot FirstActionSpot;

    /// <summary>Text ids of the action guide lines; the guide with the highest priority comes first</summary>
    [FieldOffset(0x11F0)]
    [Source("EA33A0 stores the first three guides (8C6580); E33570 shows them on the HUD")]
    public fixed int ActionGuideTextIds[3];

    /// <summary>Mark on the grapple point the player could swing to now</summary>
    [FieldOffset(0x1200)]
    [Source("8B5BE0 fills it from WireActionTargetMngImp (EFA8D0)")]
    public GrappleMarker GrappleTarget;

    /// <summary>Mark on the grapple point the player is swinging to</summary>
    [FieldOffset(0x1230)]
    [Source("8B58E0 fills it from the target taken by SetWireActionActive (EFAE70)")]
    public GrappleMarker GrappleTargetInUse;

    /// <summary>Category of the item a script gave</summary>
    [FieldOffset(0x1260)]
    [Source("debug \"Menu Drop Data\", EquipType; 8C6850, from Lua AddInventoryItem and ESD command 52; 917B20 reads the block through 8C4D00")]
    public int GivenItemType;

    /// <summary>ID of the item a script gave</summary>
    [FieldOffset(0x1264)]
    [Source("debug \"Menu Drop Data\", EquipId; 8C6850; read by 917B20")]
    public int GivenItemId;

    /// <summary>Durability of the item a script gave</summary>
    [FieldOffset(0x1268)]
    [Source("debug \"Menu Drop Data\", Durability; 8C6850")]
    public int GivenItemDurability;

    /// <summary>How many of the item a script gave</summary>
    [FieldOffset(0x126C)]
    [Source("debug \"Menu Drop Data\", Quantity; 8C6850")]
    public int GivenItemQuantity;

    /// <summary>Not named yet. Seen: copied to NS_SPRJ::MenuMan+1270; set to argument rcx; set to 0.</summary>
    [FieldOffset(0x1284)]
    public ushort Unk_1284;

    /// <summary>Not named yet. Seen: copied to NS_SPRJ::MenuMan+1280; returned by 8C6DC0; passed as xmm0 to 75A8A0.</summary>
    [FieldOffset(0x1294)]
    public byte Unk_1294;

    /// <summary>Not named yet. Seen: returned by 8C5270 virtual NS_SPRJ::CsPlayerMenuCtrl[D0]; set to argument rcx; set through 8C7710 to std::_Func_base&lt;void&gt;+14, by DD4210.</summary>
    [FieldOffset(0x1494)]
    public uint Unk_1494;

    /// <summary>First of 7 gauges shown above other players, each 0x128 bytes</summary>
    [FieldOffset(0x1688)]
    [Source("debug menu 8C8260, \"Floating PC Gauge\", 7 entries of 128h; 8C4D70 returns entry n, 8B4C40 fills them from the party members")]
    public FloatingPlayerGauge FirstFloatingGauge;

    /// <summary>Screen X of the lock-on marker</summary>
    [FieldOffset(0x1EA0)]
    [Source("debug menu 8C8260, \"Targetting Site\"; written by 8B4810, copied to the HUD by E34070")]
    public float LockOnMarkerX;

    /// <summary>Screen Y of the lock-on marker</summary>
    [FieldOffset(0x1EA4)]
    [Source("debug menu 8C8260, \"Targetting Site\"; written by 8B4810, copied to the HUD by E34070")]
    public float LockOnMarkerY;

    /// <summary>Third part of the position of the lock-on marker; the HUD doesn't use it</summary>
    [FieldOffset(0x1EA8)]
    [Source("debug menu 8C8260, \"Targetting Site\"; written with X and Y by 8C75C0; E34070 doesn't copy it")]
    public float LockOnMarkerZ;

    /// <summary>True to show the lock-on marker</summary>
    [FieldOffset(0x1EB8)]
    [Source("debug menu 8C8260; E34070 shows the marker only when set")]
    public bool IsLockOnMarkerShown;

    /// <summary>Debug: meant to always show the lock-on marker. Has no effect in this game</summary>
    [FieldOffset(0x1EB9)]
    [Source("debug menu 8C8260, \"Force Visible Enable\"; 8C75C0 writes over it, E34070 doesn't read it")]
    public bool IsLockOnMarkerForced;

    /// <summary>Screen X of the menu effect</summary>
    [FieldOffset(0x1ED8)]
    [Source("debug menu 8C8260, \"MenuVfxData\"; 8B4A50 projects the position of the effect, E32330 copies it to the HUD")]
    public float VfxX;

    /// <summary>Screen Y of the menu effect</summary>
    [FieldOffset(0x1EDC)]
    [Source("debug menu 8C8260, \"MenuVfxData\"; 8B4A50 projects the position of the effect, E32330 copies it to the HUD")]
    public float VfxY;

    /// <summary>True in the frame in which a menu effect is to be shown</summary>
    [FieldOffset(0x1EE0)]
    [Source("debug menu 8C8260, \"MenuVfxData\"; 8B4A50 clears it each frame and sets it when there is a new effect in view, E32330 copies it to the HUD")]
    public bool IsVfxShown;

    /// <summary>Sen lost by the last death that the HUD has yet to show</summary>
    [FieldOffset(0x1FA0)]
    [Source("11D3430 stores the sen taken by TentativePlayerParam.MoneyLostRate; D4F540 shows it and sets 0; E34F40 hands it to the HUD")]
    public int LostSen;

    /// <summary>Skill experience lost by the last death that the HUD has yet to show</summary>
    [FieldOffset(0x1FA4)]
    [Source("11D3430 stores the part taken by TentativePlayerParam.SkillPointLostRate; D50930 shows it and sets 0; E34F40 hands it to the HUD")]
    public int LostSkillExperience;

    /// <summary>False in frames in which the HUD shows the prosthetic tool greyed out</summary>
    [FieldOffset(0x1FA8)]
    [Source("HKS act 3038 ShowProstheticToolUnusable clears it (8C7770); 8C3BD0 sets it again each frame")]
    public bool IsProstheticToolUsable;

    /// <summary>False in frames in which the HUD shows the ninjutsu greyed out</summary>
    [FieldOffset(0x1FA9)]
    [Source("HKS act 3040 clears it (8C7760); 8C3BD0 sets it again each frame")]
    public bool IsNinjutsuUsable;

    /// <summary>False in frames in which the HUD shows the combat art greyed out</summary>
    [FieldOffset(0x1FAA)]
    [Source("HKS act 3039 clears it (8C7750); 8C3BD0 sets it again each frame")]
    public bool IsCombatArtUsable;

    /// <summary>Control of the general message dialog that is open</summary>
    [FieldOffset(0x1FB0)]
    [Source("debug text \"GenDlgCtrl\"; the result of the pressed button is read at 18")]
    public nint GeneralDialogControl;

    /// <summary>True when texts written by other players must not be shown</summary>
    [FieldOffset(0x1FB8)]
    [Source("debug menu 8C8260, \"UGC Restricte\"")]
    public bool IsUserContentRestricted;

    /// <summary>Stack of information messages waiting to be shown</summary>
    [FieldOffset(0x1FC0)]
    [Source("constructor 8B7590, debug menu 8B7960; 8CB250 shows them")]
    public InfoMessageStack InfoMessages;

    /// <summary>True while a system dialog is open</summary>
    [FieldOffset(0x2110)]
    [Source("set and cleared by SystemDialog")]
    public bool IsSystemDialogOpen;

    /// <summary>Entries of the choice list a talk script is building</summary>
    [FieldOffset(0x2118)]
    [Source("filled by AddTalkListData (8CF5A0), emptied by ClearTalkListData (8CF740)")]
    public nint TalkList;

    /// <summary>Choice the player made in the talk list, -1 for none yet</summary>
    [FieldOffset(0x2120)]
    [Source("returned by ESD GetTalkListEntryResult; -1 before a choice")]
    public int TalkListResult;

    /// <summary>ID of the last talk that was shown</summary>
    [FieldOffset(0x2128)]
    [Source("debug menu 8C8260, \"Last Talk ID\"")]
    public int LastTalkId;

    /// <summary>Message ID of the first caption line</summary>
    [FieldOffset(0x212C)]
    [Source("debug menu 8C8260, \"Caption\", MsgID; 8C66D0 writes it, CaptionMenuWindow reads it (D5FDE0)")]
    public int CaptionMessageId;

    /// <summary>Opacity of the first caption line</summary>
    [FieldOffset(0x2130)]
    [Source("debug menu 8C8260, \"Caption\", Alpha")]
    public byte CaptionAlpha;

    /// <summary>Message ID of the second caption line</summary>
    [FieldOffset(0x2134)]
    [Source("second entry of 8 bytes after the first (8C8260); 8C66D0 writes it, CaptionMenuWindow reads it (D5FDE0)")]
    public int SecondCaptionMessageId;

    /// <summary>Opacity of the second caption line</summary>
    [FieldOffset(0x2138)]
    [Source("second entry of 8 bytes after the first (8C8260)")]
    public byte SecondCaptionAlpha;

    /// <summary>Not named yet. Seen: compared with 0; set to 0.</summary>
    [FieldOffset(0x213C)]
    public byte Unk_213C;

    /// <summary>First ShopLineupParam row of the shop a talk script opened last</summary>
    [FieldOffset(0x2348)]
    [Source("debug menu 8C8260, \"Shop Lineup StartId\"; 8C73F0, from the talk commands that open a shop (11BB330, 11BB470)")]
    public int ShopLineupStart;

    /// <summary>Last ShopLineupParam row of the shop a talk script opened last</summary>
    [FieldOffset(0x234C)]
    [Source("debug menu 8C8260, \"Shop Lineup EndId\"; 8C73F0, from the talk commands that open a shop (11BB330, 11BB470)")]
    public int ShopLineupEnd;

    /// <summary>Debug: meant to open the shop with a test range. Not used in this game</summary>
    [FieldOffset(0x2350)]
    [Source("debug menu 8C8260, \"Is Shop Test Enable\"; nothing else was found that reads it")]
    public bool IsShopTestOn;

    /// <summary>First of 8 health gauges above enemies, each 0x2C bytes</summary>
    [FieldOffset(0x2354)]
    [Source("debug menu 8C8260, \"Enemy Gauge\"; 8C4D10 returns entry n; E34100 hands them to the HUD")]
    public EnemyGauge FirstEnemyGauge;

    /// <summary>First of 8 gauges for enemies with a breakable part, each 0x2C bytes</summary>
    [FieldOffset(0x24B4)]
    [Source("8C4D30 returns entry n; E34860 shows them for characters whose part takes damage (SprjEventPartsDamageCtrl)")]
    public EnemyGauge FirstPartGauge;

    /// <summary>Big screen texts waiting to be shown in the old menus, by their ID. Not used in this game; see TextEffect of the HUD values</summary>
    [FieldOffset(0x2AF0)]
    [Source("8C75F0 adds a text effect here only if 8C4670 is false, and it is always true (973DF0)")]
    public fixed int TextEffectQueue[22];

    /// <summary>Entry of TextEffectQueue to fill next. Not used in this game</summary>
    [FieldOffset(0x2B4C)]
    [Source("8C75F0 writes at it and wraps after 21, but only if 8C4670 is false, and it is always true (973DF0)")]
    public int TextEffectWriteIndex;

    /// <summary>Place name that was last due to be shown as a banner; -1 for none yet. Not changed on entering an area whose name isn't due</summary>
    [FieldOffset(0x2B58)]
    [Source("8CBA10 stores the place name of the ground under the player, or of the map ID, when it is due to be shown, and hands it to the HUD (D87FF0)")]
    public int PlaceNameId;

    /// <summary>Place name last shown as a banner or passed over; -1 for none yet, 0 when one that is due only once was passed over</summary>
    [FieldOffset(0x2B5C)]
    [Source("8CBA10 compares it with the new place name; names stored as negative numbers and those of the map are due when they differ from it, the others only while it is -1")]
    public int LastPlaceNameId;

    /// <summary>Place name written into the save for the load menu</summary>
    [FieldOffset(0x2B60)]
    [Source("debug text \"GetSaveMapNameId\"; written by 8C73E0, read by 8C5180")]
    public int SaveMapNameId;

    /// <summary>First of 3 health bars for lesser bosses, each 0xA8 bytes</summary>
    [FieldOffset(0x2C08)]
    [Source("debug menu 8C8260, \"Semi Boss Gauge Data\"")]
    public BossGauge FirstSemiBossGauge;

    /// <summary>Meant for the health of each lesser boss, as BossLastHp. Nothing was found that fills it, so it seems to only count down from 0</summary>
    [FieldOffset(0x2E00)]
    [Source("inferred: 8C6D90 takes Damage of gauge n off it (B69120), as 8C6D60 does with BossLastHp; nothing was found that stores the health here")]
    public fixed int SemiBossLastHp[3];

    /// <summary>First of 3 health bars for bosses, each 0xA8 bytes</summary>
    [FieldOffset(0x2E10)]
    [Source("debug menu 8C8260, \"Boss Gauge Data\"")]
    public BossGauge FirstBossGauge;

    /// <summary>Health of each boss in the last frame, to find damage done by others</summary>
    [FieldOffset(0x3008)]
    [Source("8CBA10 compares it with the health now, adds the loss to NetDamage of gauge n and stores the health; 8C6D60 takes Damage of the gauge off first (B69120); 8C3D00 sets 0 when the gauge is set up")]
    public fixed int BossLastHp[3];

    /// <summary>Meant for the category of the equipment selected in the menu. Not used in this game</summary>
    [FieldOffset(0x3014)]
    [Source("debug menu 8C8260, \"Select Equip Info\", Equip Type; nothing else was found that uses it")]
    public int SelectedEquipType;

    /// <summary>Meant for the ID of the equipment selected in the menu. Not used in this game</summary>
    [FieldOffset(0x3018)]
    [Source("debug menu 8C8260, \"Select Equip Info\", Equip ID; nothing else was found that uses it")]
    public int SelectedEquipId;

    /// <summary>Meant for the durability of the equipment selected in the menu. Not used in this game</summary>
    [FieldOffset(0x301C)]
    [Source("debug menu 8C8260, \"Select Equip Info\", Durability; nothing else was found that uses it")]
    public int SelectedEquipDurability;

    /// <summary>Message IDs of the warnings about worn or broken equipment. Nothing was found that shows them in this game</summary>
    [FieldOffset(0x3024)]
    [Source("debug menu 8C8260, \"Conditon Data\"; 8B5560 adds a message when equipment is about to break or broke, going round over 6 entries; nothing was found that reads them")]
    public fixed int ConditionMessageIds[6];

    /// <summary>Meant for the entry of ConditionMessageIds shown now. Not used in this game</summary>
    [FieldOffset(0x3054)]
    [Source("debug menu 8C8260, \"cur msg idx\"; nothing else was found that uses it")]
    public int ConditionMessageIndex;

    /// <summary>Entry of ConditionMessageIds to fill next</summary>
    [FieldOffset(0x3058)]
    [Source("debug menu 8C8260, \"next msg idx\"; 8B5560 writes a message at it and moves it on")]
    public int NextConditionMessageIndex;

    /// <summary>Meant for the speed of the tab animation of the main menu. Not used in this game</summary>
    [FieldOffset(0x3078)]
    [Source("debug menu 8C8260, \"StartTab Anim Play Speed\"; nothing else was found that reads it")]
    public float StartTabAnimationSpeed;

    /// <summary>Meant to show the equipment while the face is edited. Not used in this game</summary>
    [FieldOffset(0x307C)]
    [Source("debug menu 8C8260, \"IsShowEquipFaceMaking\"; nothing else was found that reads it")]
    public bool IsFaceMakingEquipShown;

    /// <summary>Not named yet. Seen: set to the result of 8BC680; returned by 8C5160; passed as rcx to 8BC800.</summary>
    [FieldOffset(0x3080)]
    public nint Unk_3080;

    /// <summary>Not named yet. Seen: set to a new object of 130h bytes; returned by 8C4D50; passed as rcx to 8B90A0.</summary>
    [FieldOffset(0x3088)]
    public nint Unk_3088;

    /// <summary>Not named yet. Seen: returned by 8C5170; passed as xmm0 to 4ECFA0; set through 8C73D0 to 4, by 9DC390 virtual NS_SPRJ::ChrResonanceMagicSlot[18].</summary>
    [FieldOffset(0x3090)]
    public uint Unk_3090;

    /// <summary>inferred: seconds until the main menu can be opened again after it was closed</summary>
    [FieldOffset(0x3094)]
    [Source("8C6B10 sets 0.3 from the main menu dialog, 8CBA10 counts it down, 8C3620 tests it for A76470")]
    public float MenuReopenDelay;

    /// <summary>Not named yet. Seen: compared with NS_SPRJ::SprjLuaEventConditionBonfire+20; returned by 8C4CD0; passed as xmm0 to 66AEE0.</summary>
    [FieldOffset(0x3098)]
    public uint Unk_3098;

    /// <summary>Not named yet. Seen: returned by 8C58D0; returned by E13310; passed as rdx to 11D9810.</summary>
    [FieldOffset(0x309C)]
    public byte Unk_309C;

    /// <summary>Not named yet. Seen: address passed as rcx to DDE840; address passed as rcx to 75DC90; set to 0.</summary>
    [FieldOffset(0x30A0)]
    public ulong Unk_30A0;

    /// <summary>inferred: last selected tab of the main menu</summary>
    [FieldOffset(0x3140)]
    [Source("first of a block of 5 ints that 8C3C90 resets and 8C6930 writes")]
    public int TopMenuTab;

    /// <summary>Last selected entry of the main menu</summary>
    [FieldOffset(0x3148)]
    [Source("debug menu 8C8260, label \"top menu: last selected item\"")]
    public int TopMenuItem;

    /// <summary>Not named yet. Seen: copied to another object; set to 0.</summary>
    [FieldOffset(0x3150)]
    public uint Unk_3150;

    /// <summary>Last selected entry of the equipment menu</summary>
    [FieldOffset(0x315C)]
    [Source("debug menu 8C8260, label \"equip top: last selected item\"")]
    public int EquipMenuItem;

    /// <summary>Not named yet. Seen: copied to another object; set to 0.</summary>
    [FieldOffset(0x3164)]
    public uint Unk_3164;

    /// <summary>Last selected tab of the inventory</summary>
    [FieldOffset(0x3168)]
    [Source("debug menu 8C8260, label \"inventory: last selected tab\"")]
    public int InventoryTab;

    /// <summary>Scroll position of the inventory tabs</summary>
    [FieldOffset(0x316C)]
    [Source("debug menu 8C8260, label \"inventory: scroll position of the last tab\"")]
    public int InventoryTabScroll;

    /// <summary>Last selected entry of the inventory</summary>
    [FieldOffset(0x3170)]
    [Source("debug menu 8C8260, label \"inventory: last selected item\"")]
    public int InventoryItem;

    /// <summary>Scroll position of the inventory list</summary>
    [FieldOffset(0x3174)]
    [Source("debug menu 8C8260, label \"inventory: scroll position of the last item\"")]
    public int InventoryItemScroll;

    /// <summary>Not named yet. Seen: copied to another object; set to 0.</summary>
    [FieldOffset(0x3178)]
    public uint Unk_3178;

    /// <summary>Last selected tab of the message menu.</summary>
    [FieldOffset(0x317C)]
    [Source("debug menu 8C8260, label \"blood message top: last selected tab\"")]
    public int BloodMessageTab;

    /// <summary>Last selected entry of the message menu.</summary>
    [FieldOffset(0x3184)]
    [Source("debug menu 8C8260, label \"blood message top: last selected item\"")]
    public int BloodMessageItem;

    /// <summary>Scroll position of the message menu.</summary>
    [FieldOffset(0x3188)]
    [Source("debug menu 8C8260, label \"blood message top: scroll position\"")]
    public int BloodMessageItemScroll;

    /// <summary>Last used way of writing a message.</summary>
    [FieldOffset(0x318C)]
    [Source("debug menu 8C8260, label \"blood message top: last selected edit mode\"")]
    public int BloodMessageEditMode;

    /// <summary>Last selected tab of the options</summary>
    [FieldOffset(0x3190)]
    [Source("debug menu 8C8260, label \"options: last selected tab\"")]
    public int OptionsTab;

    /// <summary>Last selected entry of the options</summary>
    [FieldOffset(0x3198)]
    [Source("debug menu 8C8260, label \"options: last selected item\"")]
    public int OptionsItem;

    /// <summary>Not named yet. Seen: copied to another object; set to 0.</summary>
    [FieldOffset(0x31A0)]
    public uint Unk_31A0;

    /// <summary>Debug: always start menus at the first entry</summary>
    [FieldOffset(0x31B8)]
    [Source("debug menu 8C8260, label \"ignore the remembered cursor positions\"")]
    public bool IsCursorMemoryIgnored;

    /// <summary>Debug: load the menu textures again</summary>
    [FieldOffset(0x31B9)]
    [Source("set by 8CAC60, taken by SprjScaleformStep::STEP_UpdateB (10ED9C0)")]
    public bool IsTextureReloadAsked;

    /// <summary>True to hold back text effects and message windows</summary>
    [FieldOffset(0x31BA)]
    [Source("debug text \"Text Effect Disable Flag\"; 8C6820 from A76470; 8CBA10 opens no message window while it is set")]
    public bool IsInfoMenuBlocked;

    /// <summary>True to hold back text effects and message windows, second source</summary>
    [FieldOffset(0x31BB)]
    [Source("debug text \"Text Effect Disable Flag\"; 8C6840 from A73CD0; 8CBA10 opens no message window while it is set")]
    public bool IsInfoMenuBlockedBySystem;

    /// <summary>True to pass over the next place name that would be shown; false again after that</summary>
    [FieldOffset(0x31BC)]
    [Source("EMEVD 2012[08] Set Area Welcome Message State (909470) stores true when its argument is not 1; 8CBA10 then passes over the next place name that is due and clears it; 8C6020 clears it too")]
    public bool IsAreaWelcomeMessageBlocked;

    /// <summary>Number of the controller in use</summary>
    [FieldOffset(0x31C0)]
    [Source("debug menu 8C8260, \"m_curPlayerPadIdx\"")]
    public int PlayerPadIndex;

    /// <summary>Number of the controller the user should have</summary>
    [FieldOffset(0x31C4)]
    [Source("debug menu 8C8260, \"m_desirePlayerPadIdx\"; 8CBA10 takes it from UserManImp")]
    public int WantedPlayerPadIndex;

    /// <summary>True when the controller number changed and the device has to be fetched again</summary>
    [FieldOffset(0x31C8)]
    [Source("debug menu 8C8260, \"m_isNeedUpdatePadDevice\"; set and handled in 8CBA10")]
    public bool IsPadUpdateNeeded;

    /// <summary>Not named yet. Seen: returned by 8C55B0; passed as xmm0 to 8C55C0; asked for through 8C55B0 by CC7F00 virtual AppMenu::CSOptionPageComponent[50].</summary>
    [FieldOffset(0x31DA)]
    public byte Unk_31DA;

    /// <summary>Not named yet. Seen: returned by 8C55C0; passed as xmm0 to D5AF40; asked for through 8C55C0 by CC7F00 virtual AppMenu::CSOptionPageComponent[50].</summary>
    [FieldOffset(0x31DB)]
    public byte Unk_31DB;

    /// <summary>Gives the player's character the input made in menus</summary>
    [FieldOffset(0x31E0)]
    [Source("constructor 8C15A0")]
    public CsPlayerMenuCtrl PlayerMenuControl;

    /// <summary>vtable of an embedded NS_SPRJ::NullPlayerMenuCtrl, whose own fields aren't traced</summary>
    [FieldOffset(0x3238)]
    public nint NullPlayerMenuCtrl;

    /// <summary>Time left of the fade to the loading screen</summary>
    [FieldOffset(0x3240)]
    [Source("8C7850 sets the seconds at 3248, 8CBA10 counts them down, 8C3600 tests them")]
    public FD4TimeTemplate_float LoadingFadeTimer;

    [FieldOffset(0x3250)]
    public SprjEzUpdateTask_SprjEzTask EzUpdateTask_SprjEzTask;

    /// <summary>Not named yet. Seen: tested for 0; set to 0.</summary>
    [FieldOffset(0x3308)]
    public ulong Unk_3308;
}
