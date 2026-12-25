using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::CSPopupMenu. Opens the menus that the game world asks for: talk lists, message boxes, shops, the world map and tutorials</summary>
[GameClass("CS::CSPopupMenu", Vtable = 0x2C40B08, Size = 0x398)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x398)]
public unsafe struct CSPopupMenu
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>The menu manager</summary>
    [FieldOffset(0x8)]
    [Source("ctor argument, used as the menu manager throughout")]
    public CSMenuMan* MenuMan;

    /// <summary>Menu job of the open popup window; null when none is open</summary>
    [FieldOffset(0x100)]
    [Source("set when a popup window is opened (850CA0); 8675A0 answers is-open by testing it")]
    public nint CurrentMenuJob;

    /// <summary>Not named yet. Seen: passed as rdx to 2888918; set to 0.</summary>
    [FieldOffset(0x170)]
    public ulong Unk_170;

    /// <summary>True when the open popup menu has been told to close</summary>
    [FieldOffset(0x178)]
    [Source("set by 7B49F0, 866550 and 8668C0 when the menus are to be closed")]
    public bool IsCloseRequested;

    /// <summary>Number raised whenever a popup menu opens or closes, so that callers can tell whether theirs is still the open one</summary>
    [FieldOffset(0x180)]
    [Source("raised at each open and close; callers keep the value and compare it (866760, 867548)")]
    public ulong MenuSerial;

    /// <summary>Entry chosen in the talk list; -1 while nothing is chosen</summary>
    [FieldOffset(0x190)]
    [Source("ESD GetTalkListEntryResult returns it; -1 when a list starts")]
    public int TalkListResult;

    /// <summary>Id of the talk menu that is open; -1 for none</summary>
    [FieldOffset(0x198)]
    [Source("taken from the talk script by ESD commands 1 and 112; compared with CSMenuManImp.TalkMenuSelectionId")]
    public int TalkMenuId;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 50; address passed as rcx to 851460.</summary>
    [FieldOffset(0x1A0)]
    public ulong Unk_1A0;

    /// <summary>Blocks of the queue of system messages</summary>
    [FieldOffset(0x1B0)]
    [Source("block table of the queue; 84E040 adds a text, 84D970 takes the first one off when its dialog AA24D0 closes")]
    public nint AnnounceMap;

    /// <summary>Number of places in AnnounceMap</summary>
    [FieldOffset(0x1B8)]
    [Source("same queue, 84E040")]
    public ulong AnnounceMapSize;

    /// <summary>Place of the oldest system message in the queue</summary>
    [FieldOffset(0x1C0)]
    [Source("same queue, 84D970 sets it to 0 when empty")]
    public ulong AnnounceOffset;

    /// <summary>Number of system messages waiting to be shown, 4 at most</summary>
    [FieldOffset(0x1C8)]
    [Source("84E040 adds a text only while fewer than 4 wait")]
    public ulong AnnounceCount;

    /// <summary>False to keep tutorial messages from being shown</summary>
    [FieldOffset(0x1D8)]
    [Source("set by the constructor (84C229, 84C46B), then 0 from the map step C330E0 and 1 from C4B930")]
    public bool AreTutorialsAllowed;

    /// <summary>Queue of the tutorial messages shown at the side of the screen</summary>
    [FieldOffset(0x1E0)]
    [Source("inferred: first of two queues of the same kind made by 84C120 and emptied together by 84D780; the order is the one of ER")]
    public nint TutorialToastQueue;

    [FieldOffset(0x1E8)]
    public ulong Unk_1E8;

    [FieldOffset(0x200)]
    public ulong Unk_200;

    [FieldOffset(0x208)]
    public ulong Unk_208;

    /// <summary>Queue of the tutorial messages shown as a window</summary>
    [FieldOffset(0x210)]
    [Source("inferred: second of two queues of the same kind made by 84C120 and emptied together by 84D780; the order is the one of ER")]
    public nint TutorialModalQueue;

    [FieldOffset(0x218)]
    public ulong Unk_218;

    [FieldOffset(0x230)]
    public ulong Unk_230;

    [FieldOffset(0x238)]
    public ulong Unk_238;

    /// <summary>World map data, also used by the compass</summary>
    [FieldOffset(0x240)]
    [Source("made in 84D840 by 90DC80")]
    public WorldMapView* WorldMap;

    /// <summary>Data of the gesture menu</summary>
    [FieldOffset(0x248)]
    [Source("constructor 8CE1F0 called from 84C120")]
    public GestureEquipViewModel* GestureEquip;

    /// <summary>Data of the multiplayer menu</summary>
    [FieldOffset(0x250)]
    [Source("constructor 8E1BC0 called from 84C120")]
    public MultiPlayViewModel* MultiPlay;

    /// <summary>Data of the session keyword menu</summary>
    [FieldOffset(0x258)]
    [Source("constructor 8E0700 called from 84C120")]
    public KeywordViewModel* Keyword;

    /// <summary>Data of the network menu</summary>
    [FieldOffset(0x260)]
    [Source("constructor 8E2090 called from 84C120 with MultiPlay and Keyword")]
    public NetworkViewModel* Network;

    /// <summary>Not named yet. Seen: returned by 84DC20; passed as xmm0 to 7B6A80; asked for through 84DC20 by 7B5C50.</summary>
    [FieldOffset(0x268)]
    public ulong Unk_268;

    /// <summary>Data of the tutorial messages</summary>
    [FieldOffset(0x270)]
    [Source("constructor 903EF0 called from 84C120")]
    public CSTutorialViewModel* Tutorial;

    /// <summary>Data of the matchmaking menu and of the matchmaking panel on the HUD</summary>
    [FieldOffset(0x278)]
    [Source("constructor 8DE470 called from 84C120")]
    public MatchingViewModel* Matching;

    /// <summary>Data of the training area menu</summary>
    [FieldOffset(0x280)]
    [Source("constructor 903E50 called from 84C120")]
    public TrainingAreaViewModel* TrainingArea;

    /// <summary>Data of the relic menu</summary>
    [FieldOffset(0x288)]
    [Source("constructor 896AA0 called from 84C120")]
    public AntiqueViewModel* Relics;

    /// <summary>Data of the menu that chooses the character</summary>
    [FieldOffset(0x290)]
    [Source("constructor 8D25B0 called from 84C120")]
    public HeroSelectViewModel* HeroSelect;

    /// <summary>Data of the guide to the skills of a character</summary>
    [FieldOffset(0x298)]
    [Source("constructor 8D0580 called from 84C120")]
    public HeroOperationGuideViewModel* HeroGuide;

    /// <summary>Data of the Remembrance quests of the characters</summary>
    [FieldOffset(0x2A0)]
    [Source("constructor 8E87E0 called from 84C120; read by _UpdateRecollectionPanel (7CE920)")]
    public PersonalScenarioViewModel* Remembrance;

    /// <summary>Not named yet. Seen: compared with 0; passed as rdx to C20690; set to 0.</summary>
    [FieldOffset(0x2A8)]
    public byte Unk_2A8;

    /// <summary>Not named yet. Seen: compared with 0; address passed as rcx to 80D630.</summary>
    [FieldOffset(0x2B0)]
    public ulong Unk_2B0;

    /// <summary>Seconds the player's actions stay blocked after a time of day was chosen</summary>
    [FieldOffset(0x310)]
    [Source("read by the pass-time menu job, whose text is about waiting until night (853870)")]
    public float TimePassBlockTime;

    /// <summary>Debug: True to show a filler text in place of player names</summary>
    [FieldOffset(0x378)]
    [Source("827FA0 and A46170 then show DummyText0123456789 instead of the real name")]
    public bool IsDummyTextUsed;

    /// <summary>Not named yet. Seen: passed as rdx to 769FEE0.</summary>
    [FieldOffset(0x390)]
    public ulong Unk_390;
}
