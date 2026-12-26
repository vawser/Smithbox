using System.Numerics;
using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>NS_SPRJ::SprjWorldTalkManImpl. Runs the talk scripts (ESD) of all loaded maps and tracks who is speaking to the player.</summary>
[GameClass("NS_SPRJ::SprjWorldTalkManImpl", Vtable = 0x2BD4870, Size = 0x2190)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x2190)]
public unsafe struct CSWorldTalkMan
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0x10)]
    [Source("constructor 11D0E40 stores its argument, its counts size the arrays below")]
    public WorldInfo* WorldInfo;

    [FieldOffset(0x18)]
    [Source("constructor 11D0E40 builds that many SprjWorldAreaTalk")]
    public int AreaCount;

    /// <summary>Array of AreaCount entries, one for each map area.</summary>
    [FieldOffset(0x20)]
    [Source("constructor 11D0E40 builds each with 11CDA90")]
    public SprjWorldAreaTalk* Areas;

    [FieldOffset(0x28)]
    [Source("constructor 11D0E40 builds that many SprjWorldBlockTalk")]
    public int BlockCount;

    /// <summary>Array of BlockCount entries, one for each map block.</summary>
    [FieldOffset(0x30)]
    [Source("constructor 11D0E40 builds each with 11CE7A0")]
    public SprjWorldBlockTalk* Blocks;

    /// <summary>The player used a talk prompt or skipped a talk line in this frame.</summary>
    [FieldOffset(0x20E0)]
    [Source("A775B0 sets it for this frame, also for the button that skips a talk line; ESD function CheckActionButtonArea (11C1A20) too; debug menu 11D1950 text Is Press Talk")]
    public bool IsTalkPromptUsed;

    /// <summary>Talk ID whose prompt was used, -1 for none.</summary>
    [FieldOffset(0x20E4)]
    [Source("A775B0 stores it together with IsTalkPromptUsed; ESD function 4 compares it with the ID of its own talk")]
    public int UsedPromptTalkId;

    /// <summary>The talk line that is playing leaves the player free to use items and actions.</summary>
    [FieldOffset(0x20E8)]
    [Source("11CBE50 and 11CC0B0 set it for a talk line, A775B0 tests it")]
    public bool CanActWhileTalking;

    /// <summary>Not named yet. Seen: used in ESD function 4 ; set to 0.</summary>
    [FieldOffset(0x20E9)]
    public byte Unk_20E9;

    /// <summary>Talk ID (number of the talk script) of the character that is speaking to the player, -1 for none.</summary>
    [FieldOffset(0x20EC)]
    [Source("11CBE50 and 11CC0B0 store the talk ID of the running talk, ESD function 31 compares it with its own; debug menu 11D1950 text Now Talking EzStateId")]
    public int SpeakerTalkId;

    /// <summary>Talk ID of the character that spoke before.</summary>
    [FieldOffset(0x20F0)]
    [Source("11D17B0, 11CC0B0 and 11CC4A0 move SpeakerTalkId here; debug menu 11D1950 text Last Talk EzStateId")]
    public int PreviousSpeakerTalkId;

    /// <summary>Talk line that plays now, -1 for none.</summary>
    [FieldOffset(0x20F4)]
    [Source("11D2200 compares it with PreviousTalkId and starts CurrentPageTime again when it changes")]
    public int CurrentTalkId;

    /// <summary>Talk line at the last update.</summary>
    [FieldOffset(0x20F8)]
    [Source("11D2200 copies CurrentTalkId here each update")]
    public int PreviousTalkId;

    /// <summary>Distance in metres, only shown in the debug menu; each talk has its own.</summary>
    [FieldOffset(0x20FC)]
    [Source("constructor 11D0E40 sets 17; debug menu 11D1950 text Update Distance; nothing else reads it")]
    public float UpdateDistance;

    /// <summary>Seconds after which ESD function 32 reports that a character could not talk for too long, for talks that have no limit of their own.</summary>
    [FieldOffset(0x2100)]
    [Source("constructor 11D0E40 sets 2.5; ESD function 32 (11C1A20) compares it with the time that 11CA6D0 counts for the talk; debug menu 11D1950 text Max UnTalk Time")]
    public float DefaultMaxUnTalkTime;

    /// <summary>Seconds since the conversation started.</summary>
    [FieldOffset(0x2104)]
    [Source("11D2200 counts it up and clears it when nobody speaks; 11D1FA0 compares it with ConversationPadBlockTime")]
    public float ConversationTime;

    /// <summary>Seconds since the current talk line started.</summary>
    [FieldOffset(0x2108)]
    [Source("11D2200 counts it up; 11D1F80 compares it with PagePadBlockTime")]
    public float CurrentPageTime;

    /// <summary>Seconds left during which the player can't use items or actions because of a talk.</summary>
    [FieldOffset(0x210C)]
    [Source("ESD command 68 SetTalkTime writes it, 11D2200 counts it down")]
    public float TalkBlockTime;

    /// <summary>Seconds left during which actions are off after a talk.</summary>
    [FieldOffset(0x2110)]
    [Source("11CC4A0 sets 1 when a talk ends that did not leave the player free to act (CanActWhileTalking); 6C2120, 95FFD0 and C6BB10 refuse actions above 0; 11D2200 counts it down; debug menu 11D1950 text Menu Action Disable Time")]
    public float MenuActionDisableTime;

    /// <summary>Seconds left during which the menus and the HUD are off.</summary>
    [FieldOffset(0x2114)]
    [Source("ESD command 128 SetMenuDisableTime writes it, D884F0 hides the HUD above 0")]
    public float MenuDisableTime;

    /// <summary>Seconds for which talk prompts stay off after an event animation.</summary>
    [FieldOffset(0x2118)]
    [Source("A775B0 sets 0.05 while an event animation holds prompts back and counts it down; ESD function CheckActionButtonArea says no above 0")]
    public float EventAnimBlockTime;

    /// <summary>Seconds between two checks of how far the player moved.</summary>
    [FieldOffset(0x211C)]
    [Source("11D2620 checks the player's position again when MoveCheckTime reaches it; 1 second")]
    public float MoveCheckInterval;

    /// <summary>Seconds since the last check of how far the player moved.</summary>
    [FieldOffset(0x2120)]
    [Source("11D2620 counts it up and clears it at each check")]
    public float MoveCheckTime;

    /// <summary>Check now how far the player moved.</summary>
    [FieldOffset(0x2124)]
    [Source("ESD command TalkToPlayer sets it, 11D2620 then checks at once and clears it")]
    public bool IsMoveCheckRequested;

    /// <summary>Where the player was at the last check.</summary>
    [FieldOffset(0x2130)]
    [Source("11D2620 stores the player's position at each check; ESD function 30 measures the distance from it")]
    public Vector4 PlayerPosition;

    /// <summary>How far the player moved between the last two checks. Only shown in the debug menu: ESD function 30 measures from PlayerPosition itself.</summary>
    [FieldOffset(0x2140)]
    [Source("11D2620 stores the distance between the position now and PlayerPosition; debug menu 11D1950 text Player Move Dist")]
    public float PlayerMoveDistance;

    /// <summary>The player was hit since the talk script last cleared it.</summary>
    [FieldOffset(0x2144)]
    [Source("BDB220 sets it, ESD command 39 ClearPlayerDamageInfo clears it, ESD function 33 returns it")]
    public bool WasPlayerAttacked;

    /// <summary>Handle of the character that hit the player, -1 for none.</summary>
    [FieldOffset(0x2148)]
    [Source("BDB220 stores it with WasPlayerAttacked")]
    public int PlayerAttackerHandle;

    /// <summary>Turns that talk scripts asked for.</summary>
    [FieldOffset(0x2150)]
    [Source("constructor 11D0E40; ESD command 103 TurnCharacterToFaceEntity adds to it")]
    public SprjEventTurnCtrl* TurnCtrl;

    /// <summary>File handle of the common talk scripts.</summary>
    [FieldOffset(0x2158)]
    [Source("constructor 11D0E40 reads talkscript:/%s.talkesdbnd into it")]
    public nint TalkEsdFile;

    /// <summary>File handle of the debug names of the common talk scripts.</summary>
    [FieldOffset(0x2160)]
    [Source("constructor 11D0E40 reads TestData:/edd/%s.eddbnd into it")]
    public nint DebugEddFile;

    /// <summary>The player is resting at a Sculptor's Idol.</summary>
    [FieldOffset(0x2168)]
    [Source("ESD commands 42 and 43 set and clear it")]
    public bool IsBonfireAnimLooping;

    [FieldOffset(0x2169)]
    [Source("ESD CompareBonfireState and CompareBonfireLevel (11C1A20) use the values below when set")]
    public bool UseDebugBonfireState;

    [FieldOffset(0x216A)]
    [Source("ESD CompareBonfireState returns it when UseDebugBonfireState is set")]
    public byte DebugBonfireState;

    [FieldOffset(0x216C)]
    [Source("ESD CompareBonfireLevel tests it when UseDebugBonfireState is set")]
    public int DebugBonfireLevel;

    [FieldOffset(0x2170)]
    [Source("debug menu 11D1950 text Env Bonfire IsParent; ESD function 39 returns it when UseDebugBonfireState is set")]
    public bool DebugBonfireIsParent;

    /// <summary>Debug: answer that every generic dialog gives, -1 for the real one.</summary>
    [FieldOffset(0x2172)]
    [Source("debug menu 11D1950 text Event GenDlg Type; E11570 and E11F90 take it instead of the player's answer unless it is -1")]
    public sbyte DebugDialogResult;

    /// <summary>Updates of the talk system so far.</summary>
    [FieldOffset(0x2174)]
    [Source("11D2200 adds 1")]
    public int FrameCount;

    /// <summary>Page in the debug menu that plays single talk lines.</summary>
    [FieldOffset(0x2178)]
    [Source("11D1950 makes it, 11BCCB0 fills its menu 会話パラメータデバッグ, 11D2200 updates it")]
    public nint DebugTalkParamMenu;

    [FieldOffset(0x2180)]
    [Source("debug menu 11D1950 text デバッグ用ティッカーを描画するか; nothing else reads it")]
    public bool DrawsDebugTicker;

    /// <summary>Seconds after the start of a conversation in which the player can't skip it.</summary>
    [FieldOffset(0x2184)]
    [Source("constructor 11D0E40 reads the game property MenuMan.MenuOpenPadBlockTime; 11D1FA0, asked by EA5B70")]
    public float ConversationPadBlockTime;

    /// <summary>Seconds after the start of a talk line in which the player can't skip it.</summary>
    [FieldOffset(0x2188)]
    [Source("constructor 11D0E40 sets 0.1; 11D1F80, asked by EA5B70")]
    public float PagePadBlockTime;
}
