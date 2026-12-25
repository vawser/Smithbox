using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>CS::CSMenuManImp. Menu manager: owns the menu data, popup menus and loading screens, and records which menus are open</summary>
[GameClass("CS::CSMenuManImp", Vtable = 0x38F2E88, Size = 0x768)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x768)]
public unsafe struct CSMenuMan
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>Values the menus share with the game</summary>
    [FieldOffset(0x8)]
    [Source("read as CSMenuData by 65 functions, 768760 fills it")]
    public CSMenuData* MenuData;

    /// <summary>True while menus and the HUD may be drawn</summary>
    [FieldOffset(0x10)]
    [Source("CD2A70 returns it for the HUD mode; CD3510 sets it")]
    public bool IsMenuDisplayOn;

    /// <summary>Not named yet. Seen: set to the result of 11DD510; compared with 0; set to 1.</summary>
    [FieldOffset(0x11)]
    public byte Unk_11;

    /// <summary>True while the in-game HUD exists</summary>
    [FieldOffset(0x12)]
    [Source("CD2C80 sets it once the HUD is made, CD2B50 clears it when the HUD goes")]
    public bool IsInGameHudActive;

    /// <summary>True once the textures all menus share are loaded</summary>
    [FieldOffset(0x13)]
    [Source("set by STEP_Wait_forResidentTextureLoad")]
    public bool HasResidentTextures;

    /// <summary>True once the resources all menus share are loaded</summary>
    [FieldOffset(0x14)]
    [Source("set by STEP_Wait_forResidentResourceLoad")]
    public bool HasResidentResources;

    /// <summary>Opens the menus that the game world asks for</summary>
    [FieldOffset(0x18)]
    [Source("CD2E70 makes it, 81 functions read it")]
    public CSPopupMenu* PopupMenu;

    /// <summary>Menu job of the black screen, the screen fades and the cutscene bars</summary>
    [FieldOffset(0x20)]
    [Source("CD2E70 stores the job that D46010 makes with 01_900_Black, the fade screens and the letter box")]
    public MenuJob* BlackScreenJob;

    /// <summary>Menu job of the captions and the small system notices</summary>
    [FieldOffset(0x28)]
    [Source("CD2E70 stores the job made with 01_060_Caption and 01_SystemToast")]
    public MenuJob* SystemToastJob;

    /// <summary>State of each menu by menu id; bit 0 is open and stays when the window is only hidden, 3 in the low bits is open and active</summary>
    [FieldOffset(0x30)]
    [Source("1003D90 sets bits 0 and 1 of the byte at the menu id when the window is shown; it and C87860 clear bits 1 and 2 when the window is hidden; FE0AA0 and FBF280 set 0; ids from 0x63 up are left out")]
    public fixed byte MenuStates[99];

    /// <summary>Not named yet. Seen: is an index into a table; points to a table of 1-byte steps (UInt16); points to a table of 1-byte steps (UInt32).</summary>
    [FieldOffset(0xA0)]
    public ulong Unk_A0;

    [FieldOffset(0xB8)]
    public uint Unk_B8;

    [FieldOffset(0xBC)]
    public uint Unk_BC;

    [FieldOffset(0xC8)]
    public uint Unk_C8;

    /// <summary>Not named yet. Seen: compared with 7; set to 7; set to 0.</summary>
    [FieldOffset(0xD0)]
    public uint Unk_D0;

    [FieldOffset(0xDC)]
    public uint Unk_DC;

    [FieldOffset(0xE0)]
    public uint Unk_E0;

    [FieldOffset(0xE4)]
    public uint Unk_E4;

    /// <summary>1 while a message box is open, 11 for one kind of it; one element of the menu flags that start at 0xB0</summary>
    [FieldOffset(0xF4)]
    [Source("1005E10 sets 1 or 11 when it builds the message box, D83090 and D830D0 clear it; D83130 asks for it")]
    public int IsMessageBoxOpen;

    [FieldOffset(0xF8)]
    public uint Unk_F8;

    [FieldOffset(0xFC)]
    public uint Unk_FC;

    /// <summary>Not named yet. Seen: compared with 0.</summary>
    [FieldOffset(0x108)]
    public uint Unk_108;

    /// <summary>Not named yet. Seen: compared with 0.</summary>
    [FieldOffset(0x10C)]
    public uint Unk_10C;

    /// <summary>Not named yet. Seen: compared with 0.</summary>
    [FieldOffset(0x114)]
    public uint Unk_114;

    [FieldOffset(0x11C)]
    public uint Unk_11C;

    [FieldOffset(0x12C)]
    public uint Unk_12C;

    [FieldOffset(0x130)]
    public uint Unk_130;

    [FieldOffset(0x134)]
    public uint Unk_134;

    /// <summary>Not named yet. Seen: compared with 0.</summary>
    [FieldOffset(0x13C)]
    public uint Unk_13C;

    /// <summary>Not named yet. Seen: compared with 0.</summary>
    [FieldOffset(0x140)]
    public uint Unk_140;

    /// <summary>Not named yet. Seen: compared with 0.</summary>
    [FieldOffset(0x144)]
    public uint Unk_144;

    [FieldOffset(0x158)]
    public uint Unk_158;

    [FieldOffset(0x17C)]
    public uint Unk_17C;

    /// <summary>Not named yet. Seen: compared with 0.</summary>
    [FieldOffset(0x188)]
    public uint Unk_188;

    /// <summary>Not named yet. Seen: compared with 0; set to 0.</summary>
    [FieldOffset(0x194)]
    public uint Unk_194;

    [FieldOffset(0x19C)]
    public uint Unk_19C;

    /// <summary>1 while the item pickup window shows items</summary>
    [FieldOffset(0x1AC)]
    [Source("set to 1 by CSItemGetMenuMan while it has entries, 0 when its list is empty (D168C0)")]
    public int IsItemGetShown;

    /// <summary>Not named yet. Seen: compared with 0.</summary>
    [FieldOffset(0x1B4)]
    public uint Unk_1B4;

    /// <summary>Last button chosen in a small message box</summary>
    [FieldOffset(0x204)]
    [Source("result handler of MessageBox_Small (D228E0)")]
    public int SmallMessageBoxResult;

    /// <summary>Last button chosen in a message box</summary>
    [FieldOffset(0x248)]
    [Source("result handler of the message box (D21E10)")]
    public int MessageBoxResult;

    /// <summary>1 when a script has asked the open message box to close</summary>
    [FieldOffset(0x2CC)]
    [Source("set 1 by the ESD force-close command (1782D20), 0 when a box is made")]
    public int IsForceCloseRequested;

    /// <summary>Not named yet. Seen: compared with 0; set to 1.</summary>
    [FieldOffset(0x34C)]
    public uint Unk_34C;

    [FieldOffset(0x358)]
    public uint Unk_358;

    /// <summary>Not named yet. Seen: set to CS::CSMenuManImp+35C.</summary>
    [FieldOffset(0x35C)]
    public uint Unk_35C;

    [FieldOffset(0x364)]
    public uint Unk_364;

    [FieldOffset(0x368)]
    public uint Unk_368;

    /// <summary>Not named yet. Seen: set to CS::CSMenuManImp+36C.</summary>
    [FieldOffset(0x36C)]
    public uint Unk_36C;

    /// <summary>1 while a second kind of message box is open, one that doesn't set IsMessageBoxOpen</summary>
    [FieldOffset(0x374)]
    [Source("1005E10 sets 1 through D2E7F0 in place of IsMessageBoxOpen, D2E7A0 clears it when that box goes; D83130 asks for both")]
    public int IsMessageBoxDialogOpen;

    [FieldOffset(0x3E8)]
    public uint Unk_3E8;

    /// <summary>Entry last selected in a talk list, so that the list reopens on it; -1 for none</summary>
    [FieldOffset(0x3EC)]
    [Source("ESD ClearPreviousMenuSelection sets -1; read by the talk command list")]
    public int TalkMenuSelection;

    /// <summary>Talk menu that TalkMenuSelection belongs to</summary>
    [FieldOffset(0x3F0)]
    [Source("compared with CSPopupMenu.TalkMenuId before TalkMenuSelection is used")]
    public int TalkMenuSelectionId;

    /// <summary>1 when the game should tell the player about a network error</summary>
    [FieldOffset(0x474)]
    [Source("AA7D10 and AA7E90 set 1, step STEP_WaitDialogOk clears it (B0DB00)")]
    public int IsNetworkErrorDialogAsked;

    /// <summary>Not 0 once the player has closed the network error message</summary>
    [FieldOffset(0x478)]
    [Source("steps STEP_Wait and STEP_WaitDialogOk of CSEventNetworkErrorMapExitStep test and clear it")]
    public int IsNetworkErrorDialogDone;

    /// <summary>Not named yet. Seen: set to the result of CD5BF0; compared with argument rdx; points to a table of 8-byte steps (UInt64).</summary>
    [FieldOffset(0x510)]
    public ulong Unk_510;

    /// <summary>Not named yet. Seen: compared with a calculation with CS::CSMenuManImp+510; compared with argument rdx; compared with CS::CSMenuManImp+510.</summary>
    [FieldOffset(0x518)]
    public ulong Unk_518;

    /// <summary>Menu that opens when the player uses certain goods</summary>
    [FieldOffset(0x528)]
    [Source("constructor CCFAE0 sets it up with D7A480; 75A4B0 hands it to the new player character")]
    public CSPlayerMenuCtrl PlayerMenuCtrl;

    /// <summary>Not named yet. Seen: compared with 0; set to 1.</summary>
    [FieldOffset(0x590)]
    public byte Unk_590;

    /// <summary>True when a warp or load has asked for the loading screen</summary>
    [FieldOffset(0x655)]
    [Source("written by the warp, cutscene and InGameStep steps next to the loading screen data")]
    public bool IsLoadingScreenRequested;

    /// <summary>Menu job of the loading or fade screen; not null while that screen is shown</summary>
    [FieldOffset(0x6C8)]
    [Source("CAAFC0 and C66410; tested against null by the pad, HUD and menu open checks")]
    public nint LoadingScreenJob;

    /// <summary>Not named yet. Seen: copied to another object.</summary>
    [FieldOffset(0x6D0)]
    public byte Unk_6D0;

    [FieldOffset(0x6D8)]
    public DLReferenceCountObject* DLReferenceCountObject;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 8; points to an object: calls its virtual 50.</summary>
    [FieldOffset(0x6E0)]
    public ulong Unk_6E0;

    /// <summary>Not named yet. Seen: compared with 0; set to 0.</summary>
    [FieldOffset(0x6E8)]
    public byte Unk_6E8;

    /// <summary>Queue of the system messages shown over the game</summary>
    [FieldOffset(0x6F0)]
    [Source("CE8DA0 hands it to the HUD; destructor CCFAE0")]
    public FeSystemAnnounceViewModel* SystemAnnounce;

    /// <summary>Data of the small system notices</summary>
    [FieldOffset(0x6F8)]
    [Source("CD2E70 hands it to 01_SystemToast (CCE4E0), destructor CCFAE0")]
    public nint SystemToast;

    [FieldOffset(0x700)]
    public DLReferenceCountObject* DLReferenceCountObject_700;

    [FieldOffset(0x708)]
    public DLReferenceCountObject* DLReferenceCountObject_708;

    /// <summary>Language the menu fonts were loaded for</summary>
    [FieldOffset(0x710)]
    [Source("1605870 stores 16C8A60 when it loads the menu fonts; ED9650 compares it with the current one")]
    public int FontLanguage;

    /// <summary>True when the language was changed after the fonts were loaded</summary>
    [FieldOffset(0x714)]
    [Source("ED9650 and ED9870 set it when FontLanguage differs from the current language")]
    public bool IsFontLanguageOutdated;

    /// <summary>Not named yet. Seen: address passed as rcx to virtual 28 of CS::CSMenuManImp.</summary>
    [FieldOffset(0x718)]
    public ulong Unk_718;

    /// <summary>Not named yet. Seen: passed as rdx to 982A57; passed as rcx to C695B7; passed as rcx to 61DE36C.</summary>
    [FieldOffset(0x740)]
    public ulong Unk_740;

    /// <summary>Debug: True to hide the HUD and the menus</summary>
    [FieldOffset(0x748)]
    [Source("CD2A70 answers no while it is set; nothing found sets it")]
    public bool AreMenusHidden;

    /// <summary>Debug: show message ids beside menu texts</summary>
    [FieldOffset(0x74B)]
    [Source("CB2780 picks a format with the id by it")]
    public bool ShowTextIds;

    /// <summary>Debug: show the sort numbers beside the names of items</summary>
    [FieldOffset(0x74D)]
    [Source("E860A0 picks sort(%2d:%7d),%s by it")]
    public bool ShowSortIds;

    /// <summary>Debug: show a filler text in place of every menu text</summary>
    [FieldOffset(0x74E)]
    [Source("CB2780 returns another text before it looks at the message")]
    public bool AreTextsReplaced;
}
