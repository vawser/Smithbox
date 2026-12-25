using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::CSPopupMenu. Opens the menus that the game world asks for: talk lists, message boxes, shops, the world map and tutorials</summary>
[GameClass("CS::CSPopupMenu", Vtable = 0x2ABCAC8, Size = 0x320)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x320)]
public unsafe struct CSPopupMenu
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>The menu manager</summary>
    [FieldOffset(0x8)]
    [Source("ctor argument, used as the menu manager throughout")]
    public CSMenuMan* MenuMan;

    /// <summary>Menu job of the open popup window; null when none is open</summary>
    [FieldOffset(0xB0)]
    [Source("set when a popup window is opened (7F1E80); 80EB40 answers is-open by testing it")]
    public nint CurrentMenuJob;

    /// <summary>Not named yet. Seen: is an index into a table at CS::CSPopupMenu+D0; set to 0.</summary>
    [FieldOffset(0x118)]
    public ulong Unk_118;

    /// <summary>True when the open popup menu has been told to close</summary>
    [FieldOffset(0x120)]
    [Source("set by 766C00 when all menus are to be closed")]
    public bool IsCloseRequested;

    [FieldOffset(0x160)]
    public WorldMapTileBackReader* WorldMapTileBackReader;

    /// <summary>Number raised whenever a popup menu opens or closes, so that callers can tell whether theirs is still the open one</summary>
    [FieldOffset(0x168)]
    [Source("raised at each open and close; callers keep the value and compare it (80E460, 80EAF0)")]
    public ulong MenuSerial;

    /// <summary>Entry chosen in the talk list; -1 while nothing is chosen</summary>
    [FieldOffset(0x178)]
    [Source("ESD GetTalkListEntryResult returns it; -1 when a list starts")]
    public int TalkListResult;

    /// <summary>Id of the talk menu that is open; -1 for none</summary>
    [FieldOffset(0x180)]
    [Source("taken from the talk script by ESD commands 1 and 112; compared with CSMenuManImp.TalkMenuSelectionId")]
    public int TalkMenuId;

    /// <summary>Button chosen in the generic dialog opened by a talk script</summary>
    [FieldOffset(0x1A0)]
    [Source("ESD GetGenericDialogButtonResult returns it (77C0E0)")]
    public int GenericDialogResult;

    /// <summary>Number chosen in the number selection dialog; -1 when none</summary>
    [FieldOffset(0x1A4)]
    [Source("ESD GetValueFromNumberSelectDialog returns it (77C0B0); the clear command sets -1")]
    public int NumberSelectResult;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 68; points to an object: calls its virtual 50.</summary>
    [FieldOffset(0x1B0)]
    public ulong Unk_1B0;

    [FieldOffset(0x1B8)]
    public WorldMapTileBackReader* WorldMapTileBackReader_1B8;

    /// <summary>Number of system messages of the multiplayer waiting to be shown, 4 at most</summary>
    [FieldOffset(0x1D8)]
    [Source("7EF840 adds a text for 5F7180 only while fewer than 4 wait")]
    public ulong AnnounceCount;

    /// <summary>False to keep tutorial messages from being shown</summary>
    [FieldOffset(0x1E0)]
    [Source("tested before a TutorialParam row is shown (7EF870); 0 at MoveMap start, 1 later")]
    public bool AreTutorialsAllowed;

    /// <summary>Queue of the tutorial messages shown at the side of the screen</summary>
    [FieldOffset(0x1E8)]
    [Source("a TutorialParam row with menuType 0 or 1 is added to this list (7EF870)")]
    public nint TutorialToastQueue;

    [FieldOffset(0x1F0)]
    public WorldMapTileBackReader* WorldMapTileBackReader_1F0;

    /// <summary>Queue of the tutorial messages shown as a window</summary>
    [FieldOffset(0x218)]
    [Source("a TutorialParam row with menuType 100 is added to this list; a toast that is showing is closed and queued again (7EF870)")]
    public nint TutorialModalQueue;

    [FieldOffset(0x220)]
    public WorldMapTileBackReader* WorldMapTileBackReader_220;

    [FieldOffset(0x248)]
    public WorldMapTileBackReader* WorldMapTileBackReader_248;

    /// <summary>World map data, also used by the compass</summary>
    [FieldOffset(0x250)]
    [Source("made in 7EEB70, used by 777950 and 8880D0")]
    public WorldMapView* WorldMap;

    /// <summary>Data of the gesture menu</summary>
    [FieldOffset(0x258)]
    [Source("made in the constructor 7ED130")]
    public GestureEquipViewModel* GestureEquip;

    /// <summary>Data of the multiplayer menu</summary>
    [FieldOffset(0x260)]
    [Source("made in the constructor 7ED130")]
    public MultiPlayViewModel* MultiPlay;

    /// <summary>Data of the multiplayer password menu</summary>
    [FieldOffset(0x268)]
    [Source("made in the constructor 7ED130")]
    public KeywordViewModel* Keyword;

    /// <summary>Data of the network menu</summary>
    [FieldOffset(0x270)]
    [Source("made in the constructor 7ED130")]
    public NetworkViewModel* Network;

    /// <summary>Data of the top page of the main menu</summary>
    [FieldOffset(0x278)]
    [Source("made in the constructor 7ED130")]
    public MainTopViewModel* MainTop;

    /// <summary>Data of the tutorial messages</summary>
    [FieldOffset(0x280)]
    [Source("made in the constructor 7ED130, reset by 7EEAC0")]
    public CSTutorialViewModel* Tutorial;

    /// <summary>Data of the matchmaking menu</summary>
    [FieldOffset(0x288)]
    [Source("made in the constructor 7ED130")]
    public MatchingViewModel* Matching;

    /// <summary>Not named yet. Seen: passed as rdx to AE6A00; set to 0.</summary>
    [FieldOffset(0x290)]
    public byte Unk_290;

    /// <summary>Not named yet. Seen: compared with 0; address passed as rcx to 7AA890; address passed as rcx to 1BCBF0.</summary>
    [FieldOffset(0x298)]
    public ulong Unk_298;

    /// <summary>Not named yet. Seen: address passed as rcx to 1BCBF0; address passed as rcx to 7AA790; set to 0.</summary>
    [FieldOffset(0x2F8)]
    public ulong Unk_2F8;

    /// <summary>Seconds the player's actions stay blocked after a time of day was chosen at a site of grace</summary>
    [FieldOffset(0x300)]
    [Source("copied to TalkBlockTime by the pass-time menu (7F6B80, text about waiting until night); 0.5 by default")]
    public float TimePassBlockTime;

    /// <summary>Seconds the talk command list waits in its menu job</summary>
    [FieldOffset(0x304)]
    [Source("passed to MenuJob::WaitSec while the talk command list is set up (7F7FD0); 0.22 by default")]
    public float CommandListWaitTime;

    /// <summary>Not named yet. Seen: passed as rdx to 5683AFD; set to 0.</summary>
    [FieldOffset(0x318)]
    public ulong Unk_318;
}
