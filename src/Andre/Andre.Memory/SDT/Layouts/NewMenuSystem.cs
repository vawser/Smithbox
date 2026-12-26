using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>AppMenu::NewMenuSystem. Opens the menus that the game world asks for, such as talk lists, message boxes, shops and the travel menu, and holds the data of the HUD</summary>
[GameClass("AppMenu::NewMenuSystem", Vtable = 0x2AF36D8, Size = 0x1338B0)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x1338B0)]
public unsafe struct NewMenuSystem
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>Not named yet. Seen: is an index into a table; set to 0.</summary>
    [FieldOffset(0x38)]
    public ulong Unk_38;

    /// <summary>Menu job of the black screen</summary>
    [FieldOffset(0xD0)]
    [Source("started in D884F0 with D96710, window 01_900_Black")]
    public nint BlackScreenJob;

    /// <summary>Menu job of the loading screen and its fade; null when none is shown</summary>
    [FieldOffset(0xD8)]
    [Source("started in D884F0 with D999B0, window 01_910_Fade; other menus wait while it exists (D87CF0)")]
    public nint FadeJob;

    /// <summary>Menu job of the screen effect at low health</summary>
    [FieldOffset(0xE0)]
    [Source("started by D89940, window 01_200_DyingEffect")]
    public nint DyingEffectJob;

    /// <summary>Menu job of the screen effect while hiding</summary>
    [FieldOffset(0xE8)]
    [Source("started by D89C10, window 01_201_StealthEffect")]
    public nint StealthEffectJob;

    /// <summary>Menu job of the death screen</summary>
    [FieldOffset(0xF0)]
    [Source("started by D89890, window 01_210_Dead; 11D3430 tests it at a death")]
    public nint DeathJob;

    /// <summary>Menu job of the tutorial messages</summary>
    [FieldOffset(0xF8)]
    [Source("started by D89CD0 with D9B870, window 01_250_TutorialMessage")]
    public nint TutorialMessageJob;

    /// <summary>Menu job of the open menu; null when none is open</summary>
    [FieldOffset(0x100)]
    [Source("set when a menu opens (D8C110) and removed by D86930; D884F0 tests it for null")]
    public nint CurrentMenuJob;

    /// <summary>Menu job of a message box that belongs to no other menu</summary>
    [FieldOffset(0x108)]
    [Source("started by D8C750, window 01_010_MessageBox")]
    public nint MessageBoxJob;

    /// <summary>Menu job of the captions</summary>
    [FieldOffset(0x128)]
    [Source("started by D87DB0, window 01_060_Caption")]
    public nint CaptionJob;

    /// <summary>Not named yet. Seen: compared with argument rdx; compared with 0; points to an object: reads its +0 (UInt64).</summary>
    [FieldOffset(0x168)]
    public ulong Unk_168;

    /// <summary>Not named yet. Seen: is an index into a table; points to a table of 1-byte steps (UInt16); returned by D8B340.</summary>
    [FieldOffset(0x1B8)]
    public ulong Unk_1B8;

    /// <summary>True once the HUD windows were started</summary>
    [FieldOffset(0x1C0)]
    [Source("set in D87D60 once the HUD windows were started; 8CBA10 opens no message window before")]
    public bool IsHudStarted;

    /// <summary>True to close the open menu in the next update</summary>
    [FieldOffset(0x1C1)]
    [Source("set by E131B0, taken by D884F0, which then closes the menu (D86930)")]
    public bool IsCloseAsked;

    /// <summary>True to hide the HUD as in a cutscene</summary>
    [FieldOffset(0x1C2)]
    [Source("debug menu D86A10, label \"put the menu into its cutscene state\"; EMEVD 2003[71] Hide HUD and cutscenes write it (E13760)")]
    public bool IsCutsceneStateOn;

    /// <summary>Display state of the HUD that the open menu asks for</summary>
    [FieldOffset(0x1C3)]
    [Source("set in D87F20, cleared in D880C0, copied to DisplayState of the HUD by D884F0")]
    public byte OpeningHudState;

    /// <summary>Seconds the character ignores the controller after a choice in a talk list</summary>
    [FieldOffset(0x1C4)]
    [Source("debug menu D86A10, label \"seconds the pad is held back after a choice in an event list\"; 0.5 by default; copied to TalkBlockTime (D94D30)")]
    public float EventListPadBlockTime;

    /// <summary>Seconds the character ignores the controller after a choice in the travel menu opened by an item</summary>
    [FieldOffset(0x1C8)]
    [Source("debug menu D86A10, label \"seconds the pad is held back after a choice in the warp menu of an item\"; 0.22 by default")]
    public float ItemWarpPadBlockTime;

    /// <summary>Number raised whenever a menu opens or closes, so that callers can tell whether theirs is still the open one</summary>
    [FieldOffset(0x1D0)]
    [Source("D86930 adds 1 when it closes a menu; D8C110 when it opens one")]
    public ulong MenuSerial;

    /// <summary>Not named yet. Seen: compared with 0; set to 0; set to 1.</summary>
    [FieldOffset(0x1DA)]
    public byte Unk_1DA;

    /// <summary>All values the HUD shows</summary>
    [FieldOffset(0x1E0)]
    [Source("filled each frame by E32330; \"FE DATA\" of the debug menu E30BF0")]
    public HudViewData Hud;

    /// <summary>vtable of an embedded FD4::FD4StepBase&lt;NS_SPRJ::CSStealthEffectStep&gt;, whose own fields aren't traced</summary>
    [FieldOffset(0xC8190)]
    public nint FD4StepBase_CSStealthEffectStep;

    /// <summary>Data of the open talk list</summary>
    [FieldOffset(0xC8380)]
    [Source("constructor D83CA0")]
    public CSEventListDialogViewModel TalkList;

    /// <summary>Data of the menu of the sculptor's idol</summary>
    [FieldOffset(0xC8410)]
    [Source("vtable of an embedded AppMenu::CSBonfireHomeDialogViewModel, whose own fields aren't traced")]
    public nint IdolMenu;

    [FieldOffset(0x133790)]
    public ArrayMenuWindowJob* ArrayMenuWindowJob;

    /// <summary>Debug: show message IDs beside menu texts</summary>
    [FieldOffset(0x133870)]
    [Source("debug menu D86A10, label \"show the text ID (= item ID)\"")]
    public bool ShowTextIds;

    /// <summary>Debug: fill all texts with long ones, to check the space</summary>
    [FieldOffset(0x133871)]
    [Source("debug menu D86A10, label \"show long texts in all places\"")]
    public bool ShowLongTexts;

    /// <summary>Debug: show icon IDs</summary>
    [FieldOffset(0x133872)]
    [Source("debug menu D86A10, label \"show the icon ID\"")]
    public bool ShowIconIds;

    /// <summary>Debug: meant to add debug entries to the main menu</summary>
    [FieldOffset(0x133873)]
    [Source("debug menu D86A10, label \"add debug entries to the top menu\"; set by the constructor D84890, no code was found that reads it")]
    public bool HasDebugMenuEntry;

    /// <summary>Debug: keep the help menu from opening</summary>
    [FieldOffset(0x133874)]
    [Source("debug menu D86A10, label \"disable the help menu\"")]
    public bool IsHelpMenuDisabled;

    /// <summary>Debug: stop filling the HUD values, so that they can be set by hand</summary>
    [FieldOffset(0x133875)]
    [Source("debug menu D86A10, label \"stop the update of the FE data\"; D884F0 then skips E32330")]
    public bool IsHudUpdateStopped;

    /// <summary>Debug: row of the event texts to show as a test message</summary>
    [FieldOffset(0x133878)]
    [Source("debug lines D8A810, \"message ID to show (Event Text.xlsm)\"")]
    public int DebugMessageId;

    /// <summary>Debug: id of the character name for the test message</summary>
    [FieldOffset(0x13387C)]
    [Source("debug lines D8A810, \"NPC name\"; D89D80 changes it")]
    public int DebugNpcNameId;

    /// <summary>Debug: number of lines of the test message</summary>
    [FieldOffset(0x133880)]
    [Source("debug menu D86A10, \"lines\"")]
    public int DebugLineCount;

    /// <summary>Debug: kind of item for the test item window, in the high four bits</summary>
    [FieldOffset(0x133884)]
    [Source("debug menu D86A10, label \"type of the item\"; constructor D84890 sets 40000000h, goods")]
    public int DebugItemCategory;

    /// <summary>Debug: how the item of the test item window is shown</summary>
    [FieldOffset(0x133888)]
    [Source("debug menu D86A10, label \"display grade of the picked up item\"")]
    public int DebugItemDisplayGrade;
}
