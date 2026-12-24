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

    [FieldOffset(0x1B0)]
    public ulong Unk_1B0;

    [FieldOffset(0x1B8)]
    public WorldMapTileBackReader* WorldMapTileBackReader_1B8;

    [FieldOffset(0x1D8)]
    public ulong Unk_1D8;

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

    [FieldOffset(0x250)]
    public WorldMapViewModel* WorldMapViewModel;

    [FieldOffset(0x258)]
    public GestureEquipViewModel* GestureEquipViewModel;

    [FieldOffset(0x260)]
    public MultiPlayViewModel* MultiPlayViewModel;

    [FieldOffset(0x268)]
    public KeywordViewModel* KeywordViewModel;

    [FieldOffset(0x270)]
    public NetworkViewModel* NetworkViewModel;

    [FieldOffset(0x278)]
    public MainTopViewModel* MainTopViewModel;

    [FieldOffset(0x280)]
    public CSTutorialViewModel* TutorialViewModel;

    [FieldOffset(0x288)]
    public MatchingViewModel* MatchingViewModel;

    [FieldOffset(0x290)]
    public byte Unk_290;

    [FieldOffset(0x298)]
    public ulong Unk_298;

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

    [FieldOffset(0x318)]
    public ulong Unk_318;
}
