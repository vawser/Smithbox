using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::CSMenuManImp. Menu manager: owns the menu data, popup menus and loading screens, and records which menus are open</summary>
[GameClass("CS::CSMenuManImp", Vtable = 0x2C3AD00, Size = 0x8D0)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x8D0)]
public unsafe struct CSMenuMan
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>Values the menus share with the game</summary>
    [FieldOffset(0x8)]
    [Source("members read through it in 68 functions, such as GetGenericDialogButtonResult (866920)")]
    public CSMenuData* MenuData;

    /// <summary>Works out the player's status values for the menus</summary>
    [FieldOffset(0x10)]
    [Source("826EC0 hands it to the MenuPlayerChrStatus it builds (82B5E0); made in constructor 7B3D10")]
    public PlayerStatusCalculator* StatusCalculator;

    /// <summary>Not named yet. Seen: is an index into a table; set to 0.</summary>
    [FieldOffset(0x38)]
    public ulong Unk_38;

    /// <summary>Not named yet. Seen: returned by 7B5140; set through 7B57C0 to 1, by C3CAF0; set through 7B57C0 to 1, by C20B20.</summary>
    [FieldOffset(0x40)]
    public byte Unk_40;

    /// <summary>Not named yet. Seen: compared with 0; set to 0; set to 1.</summary>
    [FieldOffset(0x41)]
    public byte Unk_41;

    /// <summary>True while the in-game HUD exists</summary>
    [FieldOffset(0x42)]
    [Source("set after the in-game HUD is created (7B5210), cleared when it is torn down (7B5160)")]
    public bool IsInGameHudActive;

    /// <summary>Which kinds of menu are open, one bit per kind; 0 when none is open</summary>
    [FieldOffset(0x48)]
    [Source("rebuilt every frame by 7B58F0 from MenuStates and the menu flags after it; read by most player input checks and the HUD")]
    public uint OpenMenuFlags;

    /// <summary>True once the textures all menus share are loaded</summary>
    [FieldOffset(0x4C)]
    [Source("set by EBBF90, right before HasResidentResources; the ER step STEP_Wait_forResidentTextureLoad does the same")]
    public bool HasResidentTextures;

    /// <summary>True once the resources all menus share are loaded</summary>
    [FieldOffset(0x4D)]
    [Source("set by STEP_Wait_forResidentResourceLoad")]
    public bool HasResidentResources;

    /// <summary>Opens the menus the game world asks for</summary>
    [FieldOffset(0xA0)]
    [Source("the object made by 84C120, read in 99 functions")]
    public CSPopupMenu* PopupMenu;

    /// <summary>State of each menu by menu id; bit 0 is open, 3 in the low bits is open and active</summary>
    [FieldOffset(0xB0)]
    [Source("indexed by menu id; ESD IsMenuOpen reads it")]
    public fixed byte MenuStates[71];

    /// <summary>1 while a message box is open; one element of the menu flags that start at 0xF0</summary>
    [FieldOffset(0x118)]
    [Source("set to 1 by SystemInfoDialog (9FFD60), cleared when a MessageBoxDialog ends (A00480); gives bit 2 of OpenMenuFlags (7B58F0)")]
    public int IsMessageBoxOpen;

    /// <summary>Not named yet. Seen: compared with 0.</summary>
    [FieldOffset(0x144)]
    public uint Unk_144;

    /// <summary>Not named yet. Seen: compared with 0.</summary>
    [FieldOffset(0x14C)]
    public uint Unk_14C;

    /// <summary>1 while the item pickup window shows items</summary>
    [FieldOffset(0x1AC)]
    [Source("set to 1 while the pickup window has items to show (7E06E0), cleared by 7E08E0")]
    public int IsItemGetShown;

    /// <summary>1 once a talk script has closed an open message box by force</summary>
    [FieldOffset(0x2C0)]
    [Source("set to 1 by the talk script command that closes menus by force (FD32E0, ESD command 32), which then closes the box itself through 866550; nothing found reads or clears it")]
    public int IsForceCloseRequested;

    /// <summary>1 while an event fades the screen and warps the player</summary>
    [FieldOffset(0x334)]
    [Source("set each frame by the CSEventFadeWarpCtrl steps, cleared each frame; gives bit 22 of OpenMenuFlags (7B5AF7)")]
    public int IsEventFadeWarpActive;

    /// <summary>Non-zero to keep action button prompts from showing; also stops the switching of quick items and weapons</summary>
    [FieldOffset(0x33C)]
    [Source("tested by the action button prompt code (7C67E0) and by the HUD shortcut code that switches items and weapons (7D1490)")]
    public int IsActionPromptBlocked;

    /// <summary>Not named yet. Seen: set to CS::CSMenuManImp+340.</summary>
    [FieldOffset(0x340)]
    public uint Unk_340;

    /// <summary>Not named yet. Seen: set to CS::CSMenuManImp+348.</summary>
    [FieldOffset(0x348)]
    public uint Unk_348;

    /// <summary>Entry last selected in a talk list, so that the list reopens on it; -1 for none</summary>
    [FieldOffset(0x39C)]
    [Source("ESD ClearPreviousMenuSelection sets -1; read by the talk command list")]
    public int TalkMenuSelection;

    /// <summary>Talk menu that TalkMenuSelection belongs to</summary>
    [FieldOffset(0x3A0)]
    [Source("compared with CSPopupMenu.TalkMenuId before TalkMenuSelection is used")]
    public int TalkMenuSelectionId;

    /// <summary>Not named yet. Seen: tested for 0; set to 1.</summary>
    [FieldOffset(0x4A8)]
    public uint Unk_4A8;

    /// <summary>Not named yet. Seen: compared with 0.</summary>
    [FieldOffset(0x4AC)]
    public uint Unk_4AC;

    /// <summary>Kind of controller in use at the last update</summary>
    [FieldOffset(0x66C)]
    [Source("update 7B5C50 stores the pad type of 1EAE30 and reloads the button pictures when it changes")]
    public byte LastPadType;

    /// <summary>True when keyboard keys were shown at the last update</summary>
    [FieldOffset(0x66D)]
    [Source("update 7B5C50 stores the answer of CSPcKeyConfigImp (1EAE60) and reloads the button pictures when it changes")]
    public bool WasKeyboardInput;

    /// <summary>Not named yet. Seen: compared with 0; set to 0.</summary>
    [FieldOffset(0x66E)]
    public byte Unk_66E;

    /// <summary>Menu that opens when the player uses certain goods or spells</summary>
    [FieldOffset(0x670)]
    [Source("constructor 7B3D10 calls 822670 on it")]
    public CSPlayerMenuCtrl PlayerMenuCtrl;

    /// <summary>True to show the black back screen this frame; must be set again every frame</summary>
    [FieldOffset(0x6C0)]
    [Source("set by whoever needs the screen black this frame, consumed each frame; opens 01_900_Black")]
    public bool IsBlackScreenRequested;

    /// <summary>True when a warp or load has asked for the loading screen</summary>
    [FieldOffset(0x741)]
    [Source("written by the warp, cutscene and InGameStep steps next to the loading screen data")]
    public bool IsLoadingScreenRequested;

    /// <summary>Menu job of the loading or fade screen; not null while that screen is shown</summary>
    [FieldOffset(0x7A8)]
    [Source("tested against null by the pad, HUD and menu open checks")]
    public nint LoadingScreenJob;

    /// <summary>Not named yet. Seen: passed as r8 to 7B2F30; passed as rcx to 8E0680.</summary>
    [FieldOffset(0x7B0)]
    public ulong Unk_7B0;

    /// <summary>Not named yet. Seen: compared with 0; set to 1.</summary>
    [FieldOffset(0x870)]
    public byte Unk_870;

    /// <summary>Not named yet. Seen: compared with 0; set to 0.</summary>
    [FieldOffset(0x871)]
    public byte Unk_871;

    /// <summary>Not named yet. Seen: compared with 0; set to 0.</summary>
    [FieldOffset(0x872)]
    public byte Unk_872;

    /// <summary>Queue of the system messages shown over the game</summary>
    [FieldOffset(0x878)]
    [Source("7BEE60 hands it to the HUD, 187710 adds a message")]
    public FeSystemAnnounceViewModel* SystemAnnounce;

    /// <summary>Not named yet. Seen: returned by 777110; returned by 879220; passed as rcx to 774E30.</summary>
    [FieldOffset(0x880)]
    public ulong Unk_880;

    /// <summary>Not named yet. Seen: address passed as rcx to virtual 28 of CS::CSMenuManImp.</summary>
    [FieldOffset(0x888)]
    public ulong Unk_888;

    /// <summary>Saved flags of the shop tabs the player has already seen</summary>
    [FieldOffset(0x8B0)]
    [Source("read when the popup menus are made (7B54CA); made from the save data chunk CustomShop_TabFlag_%u (7B4164)")]
    public nint CustomShopTabFlags;

    /// <summary>Not named yet. Seen: compared with 0.</summary>
    [FieldOffset(0x8B8)]
    public byte Unk_8B8;

    /// <summary>Debug: show message ids beside menu texts</summary>
    [FieldOffset(0x8BB)]
    [Source("selects the format with the id in the text lookup (7B1E70, 7B2250)")]
    public bool ShowTextIds;

    /// <summary>Debug: show icon ids beside menu texts</summary>
    [FieldOffset(0x8BC)]
    [Source("selects the (icon:%d) format in the text lookup (7B1E70)")]
    public bool ShowIconIds;

    /// <summary>Debug: show a filler text in place of every menu text</summary>
    [FieldOffset(0x8BD)]
    [Source("the text lookup returns a fixed string instead of the message (7B1E70, 7B2250)")]
    public bool AreTextsReplaced;

    /// <summary>Not named yet. Seen: compared with 0.</summary>
    [FieldOffset(0x8BE)]
    public byte Unk_8BE;

    /// <summary>Debug: True to offer every shop item, whether released or not</summary>
    [FieldOffset(0x8BF)]
    [Source("makes ShopLineupParam::IsRelease return true for every row (E9C500)")]
    public bool IsShopStockUnlocked;

    /// <summary>Not named yet. Seen: compared with 0.</summary>
    [FieldOffset(0x8C1)]
    public byte Unk_8C1;

    /// <summary>Not named yet. Seen: compared with 0.</summary>
    [FieldOffset(0x8C4)]
    public byte Unk_8C4;

    [FieldOffset(0x8C5)]
    public byte Unk_8C5;

    /// <summary>Not named yet. Seen: compared with 3.</summary>
    [FieldOffset(0x8C6)]
    public byte Unk_8C6;
}
