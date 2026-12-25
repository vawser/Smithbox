using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::CSMenuManImp. Menu manager: owns the menu data, popup menus and loading screens, and records which menus are open</summary>
[GameClass("CS::CSMenuManImp", Vtable = 0x2AA0FC8, Size = 0x8A0)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x8A0)]
public unsafe struct CSMenuMan
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>Values the menus share with the game</summary>
    [FieldOffset(0x8)]
    [Source("read as CSMenuData by 65 functions, 768760 fills it")]
    public CSMenuData* MenuData;

    /// <summary>Works out the player's status values for the menus</summary>
    [FieldOffset(0x10)]
    [Source("destructor 766610 releases it as that class")]
    public PlayerStatusCalculator* StatusCalculator;

    /// <summary>Not named yet. Seen: compared with 0; set to 0; set to 1.</summary>
    [FieldOffset(0x19)]
    public byte Unk_19;

    /// <summary>True while the in-game HUD exists</summary>
    [FieldOffset(0x1A)]
    [Source("set after the in-game HUD is created (767340), cleared when it is torn down (7672D0)")]
    public bool IsInGameHudActive;

    /// <summary>Which kinds of menu are open, one bit per kind; 0 when none is open</summary>
    [FieldOffset(0x1C)]
    [Source("rebuilt every frame by 767820 from MenuStates and MenuFlags; read by most player input checks, HKS IsEquipmentMenuOpen and ESD")]
    public uint OpenMenuFlags;

    /// <summary>True once the textures all menus share are loaded</summary>
    [FieldOffset(0x20)]
    [Source("set by STEP_Wait_forResidentTextureLoad")]
    public bool HasResidentTextures;

    /// <summary>True once the resources all menus share are loaded</summary>
    [FieldOffset(0x21)]
    [Source("set by STEP_Wait_forResidentResourceLoad")]
    public bool HasResidentResources;

    /// <summary>Loaded file with the masks of the world map tiles</summary>
    [FieldOffset(0x28)]
    [Source("load of menu:/71_MapTile.mtmskbnd kept here (767270)")]
    public nint MapTileMaskFile;

    /// <summary>Opens the menus that the game world asks for</summary>
    [FieldOffset(0x80)]
    [Source("5F7440 reads it as CSPopupMenu; created by 7ED130")]
    public CSPopupMenu* PopupMenu;

    /// <summary>State of each menu by menu id; bit 0 is open, 3 in the low bits is open and active</summary>
    [FieldOffset(0x90)]
    [Source("indexed by menu id; ESD IsMenuOpen reads it")]
    public fixed byte MenuStates[71];

    /// <summary>1 while a message box is open, 11 for one kind of it; one element of the menu flags that start at 0xDC</summary>
    [FieldOffset(0x104)]
    [Source("set and cleared by MessageBoxDialog unless it marks 0x340 instead (928C00, 928FF0); read by the input checks (7EEA50)")]
    public int IsMessageBoxOpen;

    /// <summary>1 while the status screen is open</summary>
    [FieldOffset(0x110)]
    [Source("menu table row of PlayerStatusDialog sets this menu flag")]
    public int IsStatusMenuOpen;

    /// <summary>Not named yet. Seen: compared with 0.</summary>
    [FieldOffset(0x130)]
    public uint Unk_130;

    [FieldOffset(0x138)]
    public uint Unk_138;

    /// <summary>Not named yet. Seen: compared with 0.</summary>
    [FieldOffset(0x13C)]
    public uint Unk_13C;

    /// <summary>Not named yet. Seen: set to 0.</summary>
    [FieldOffset(0x188)]
    public uint Unk_188;

    /// <summary>1 while the item pickup window shows items</summary>
    [FieldOffset(0x19C)]
    [Source("set to 1 by CSItemGetMenuMan while it has entries, 0 when its list is empty (77B270)")]
    public int IsItemGetShown;

    /// <summary>Last button chosen in a small message box</summary>
    [FieldOffset(0x1EC)]
    [Source("result handler of MessageBox_Small (77C2E0)")]
    public int SmallMessageBoxResult;

    /// <summary>Last button chosen in a message box</summary>
    [FieldOffset(0x230)]
    [Source("result handler of the message box (77C1C0)")]
    public int MessageBoxResult;

    /// <summary>1 when a script has asked the open message box to close</summary>
    [FieldOffset(0x2B0)]
    [Source("set 1 by the ESD force-close command (EA0B20), 0 when a box is made")]
    public int IsForceCloseRequested;

    /// <summary>1 while an event fades the screen and warps the player</summary>
    [FieldOffset(0x324)]
    [Source("set each frame by the CSEventFadeWarpCtrl steps, cleared each frame; gives bit 20 of OpenMenuFlags")]
    public int IsEventFadeWarpActive;

    /// <summary>Non-zero to keep action button prompts from showing; also stops the switching of quick items and spells</summary>
    [FieldOffset(0x32C)]
    [Source("tested by the action button prompt code (771600) and by the HUD shortcut code that switches items and spells (7769E0)")]
    public int IsActionPromptBlocked;

    /// <summary>Not named yet. Seen: set to CS::CSMenuManImp+330.</summary>
    [FieldOffset(0x330)]
    public uint Unk_330;

    /// <summary>Not named yet. Seen: set to CS::CSMenuManImp+338.</summary>
    [FieldOffset(0x338)]
    public uint Unk_338;

    /// <summary>1 while a second kind of message box is open, one that doesn't set IsMessageBoxOpen</summary>
    [FieldOffset(0x340)]
    [Source("the flag MessageBoxDialog sets in place of the one at 0x104 when its byte 0x25EC is set (928C00, 928FF0)")]
    public int IsMessageBoxDialogOpen;

    [FieldOffset(0x390)]
    public uint Unk_390;

    /// <summary>Entry last selected in a talk list, so that the list reopens on it; -1 for none</summary>
    [FieldOffset(0x394)]
    [Source("ESD ClearPreviousMenuSelection sets -1; read by the talk command list")]
    public int TalkMenuSelection;

    /// <summary>Talk menu that TalkMenuSelection belongs to</summary>
    [FieldOffset(0x398)]
    [Source("compared with CSPopupMenu.TalkMenuId before TalkMenuSelection is used")]
    public int TalkMenuSelectionId;

    /// <summary>Reinforcement limit of the open shop for weapons of reinforce category 1</summary>
    [FieldOffset(0x47C)]
    [Source("chosen by EquipParamWeapon.reinforceShopCategory 1 (7856B0)")]
    public int ReinforceLimitCategory1;

    /// <summary>Reinforcement limit of the open shop for weapons of reinforce category 2</summary>
    [FieldOffset(0x480)]
    [Source("chosen by EquipParamWeapon.reinforceShopCategory 2 (7856B0)")]
    public int ReinforceLimitCategory2;

    /// <summary>Reinforcement limit of the open shop for weapons of reinforce category 3</summary>
    [FieldOffset(0x484)]
    [Source("chosen by EquipParamWeapon.reinforceShopCategory 3 (7856B0)")]
    public int ReinforceLimitCategory3;

    /// <summary>Reinforcement limit of the open shop for weapons of reinforce category 4</summary>
    [FieldOffset(0x488)]
    [Source("chosen by EquipParamWeapon.reinforceShopCategory 4 (7856B0)")]
    public int ReinforceLimitCategory4;

    /// <summary>Not named yet. Seen: tested for 0; set to 1.</summary>
    [FieldOffset(0x494)]
    public uint Unk_494;

    /// <summary>Not named yet. Seen: compared with 0.</summary>
    [FieldOffset(0x498)]
    public uint Unk_498;

    /// <summary>Not named yet. Seen: compared with 0; set to 0.</summary>
    [FieldOffset(0x658)]
    public byte Unk_658;

    /// <summary>Menu that opens when the player uses certain goods or spells</summary>
    [FieldOffset(0x660)]
    [Source("constructor 7663A0 calls 7C2540 on it")]
    public CSPlayerMenuCtrl PlayerMenuCtrl;

    /// <summary>vtable of an embedded CS::NullPlayerMenuCtrl, whose own fields aren't traced</summary>
    [FieldOffset(0x6A8)]
    public nint NullPlayerMenuCtrl;

    /// <summary>True to show the black back screen this frame; must be set again every frame</summary>
    [FieldOffset(0x6B0)]
    [Source("set by whoever needs the screen black this frame, consumed each frame; opens 01_900_Black")]
    public bool IsBlackScreenRequested;

    /// <summary>True to keep the black back screen hidden this frame</summary>
    [FieldOffset(0x6B1)]
    [Source("tested with the request before 01_900_Black is shown")]
    public bool IsBlackScreenSuppressed;

    /// <summary>Menu job that shows the black back screen</summary>
    [FieldOffset(0x708)]
    [Source("job of the 01_900_Black screen")]
    public nint BlackScreenJob;

    /// <summary>vtable of an embedded CS::BackScreenData, whose own fields aren't traced</summary>
    [FieldOffset(0x710)]
    public nint BackScreenData;

    /// <summary>vtable of an embedded CS::LoadingScreenData, whose own fields aren't traced</summary>
    [FieldOffset(0x720)]
    public nint LoadingScreenData;

    /// <summary>True when a warp or load has asked for the loading screen</summary>
    [FieldOffset(0x731)]
    [Source("written by the warp, cutscene and InGameStep steps next to the loading screen data")]
    public bool IsLoadingScreenRequested;

    /// <summary>Menu job of the loading or fade screen; not null while that screen is shown</summary>
    [FieldOffset(0x798)]
    [Source("tested against null by the pad, HUD and menu open checks")]
    public nint LoadingScreenJob;

    /// <summary>Not named yet. Seen: compared with 0; set to 0; set to 1.</summary>
    [FieldOffset(0x858)]
    public byte Unk_858;

    /// <summary>Not named yet. Seen: compared with 0; set to 0.</summary>
    [FieldOffset(0x859)]
    public byte Unk_859;

    /// <summary>Not named yet. Seen: compared with 0; set to 0.</summary>
    [FieldOffset(0x85A)]
    public byte Unk_85A;

    /// <summary>Queue of the system messages shown over the game</summary>
    [FieldOffset(0x860)]
    [Source("76B9E0 hands it to the HUD; destructor 766610")]
    public FeSystemAnnounceViewModel* SystemAnnounce;

    /// <summary>Runs the menu manager every frame</summary>
    [FieldOffset(0x868)]
    [Source("constructor 7663A0 sets it up and starts it")]
    public CSEzUpdateTask_CSEzTask UpdateTask;

    /// <summary>Saved flags of the shop tabs the player has already seen</summary>
    [FieldOffset(0x890)]
    [Source("made by 766D50 from the save data chunk CustomShop_TabFlag_%u")]
    public nint CustomShopTabFlags;

    /// <summary>Not named yet. Seen: set to the result of 59B9C84; compared with 0.</summary>
    [FieldOffset(0x89A)]
    public byte Unk_89A;

    /// <summary>Debug: show message ids beside menu texts</summary>
    [FieldOffset(0x89B)]
    [Source("selects the format with the id in the text lookup (764BB0, 764CE0)")]
    public bool ShowTextIds;

    /// <summary>Debug: show icon ids beside menu texts</summary>
    [FieldOffset(0x89C)]
    [Source("selects the (icon:%d) format in the text lookup (764CE0)")]
    public bool ShowIconIds;

    /// <summary>Debug: show a filler text in place of every menu text</summary>
    [FieldOffset(0x89D)]
    [Source("the text lookup returns one fixed string of repeated kana instead of the message (764BB0, 764CE0)")]
    public bool AreTextsReplaced;

    /// <summary>Not named yet. Seen: compared with 0.</summary>
    [FieldOffset(0x89E)]
    public byte Unk_89E;

    /// <summary>Debug: True to offer every shop item, whether released or not</summary>
    [FieldOffset(0x89F)]
    [Source("ShopLineupParam::IsRelease (D4D0D0) returns true for every row when set")]
    public bool IsShopStockUnlocked;
}
