using System.Numerics;
using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::CSWorldTalkManImpl. Runs the talk scripts (ESD) of all loaded maps and tracks who is speaking to the player.</summary>
[GameClass("CS::CSWorldTalkManImpl", Vtable = 0x2CDF170, Size = 0x7320)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x7320)]
public unsafe struct CSWorldTalkMan
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0x10)]
    [Source("constructor FE8120 reads the areas and blocks to build from it")]
    public WorldInfo* WorldInfo;

    [FieldOffset(0x18)]
    [Source("constructor FE8120 builds that many CSWorldAreaTalk")]
    public int AreaCount;

    /// <summary>Array of AreaCount entries, one for each legacy map area.</summary>
    [FieldOffset(0x20)]
    [Source("constructor builds CSWorldAreaTalk here")]
    public CSWorldAreaTalk* Areas;

    [FieldOffset(0x28)]
    [Source("constructor builds that many CSWorldBlockTalk")]
    public int BlockCount;

    /// <summary>Array of BlockCount entries, one for each map block.</summary>
    [FieldOffset(0x30)]
    [Source("constructor builds CSWorldBlockTalk here")]
    public CSWorldBlockTalk* Blocks;

    [FieldOffset(0x38)]
    [Source("constructor builds that many CSWorldGridAreaTalk")]
    public int GridAreaCount;

    /// <summary>Array of GridAreaCount entries, one for each open world area.</summary>
    [FieldOffset(0x40)]
    [Source("constructor builds CSWorldGridAreaTalk here")]
    public CSWorldGridAreaTalk* GridAreas;

    /// <summary>Pointers to all areas, the legacy ones first.</summary>
    [FieldOffset(0x7180)]
    [Source("constructor FE8120 adds every area and grid area, FE9A70 updates each of them")]
    public fixed long AllAreas[30];

    [FieldOffset(0x7270)]
    [Source("constructor FE8120 adds 1 for every pointer it puts in AllAreas")]
    public int AllAreaCount;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 18; points to an object: calls its virtual 10.</summary>
    [FieldOffset(0x7278)]
    public ulong Unk_7278;

    /// <summary>Talk of characters that belong to no map.</summary>
    [FieldOffset(0x7280)]
    [Source("constructor FE8120 stores it at FE82CE, FE9A70 updates it each frame")]
    public CSWorldDynamicTalk* DynamicTalk;

    /// <summary>The script machine for the event control talk script, which belongs to no character.</summary>
    [FieldOffset(0x7288)]
    [Source("constructor FE8120 makes a CSEventControlEzState")]
    public CSEventControlEzState* EventControlTalk;

    /// <summary>The player used a talk prompt or the prompt that skips talk in this frame. A talk line that is playing then ends early.</summary>
    [FieldOffset(0x7290)]
    [Source("C35830 stores each frame whether the prompt ActionButtonParam 6001 (skip talk) was used, FD9550 sets it for an ESD prompt; FCF1B0 then goes on to the next line, ESD function 4 needs it")]
    public bool IsTalkPromptUsed;

    /// <summary>Not named yet. Seen: used in ESD function 4 ; set to -1.</summary>
    [FieldOffset(0x7294)]
    public uint Unk_7294;

    /// <summary>The talk line that is playing leaves the player free to use items and actions.</summary>
    [FieldOffset(0x7298)]
    [Source("item, magic and pad input checks treat a running talk line as none when set")]
    public bool CanActWhileTalking;

    /// <summary>Not named yet. Seen: used in ESD function 4 ; set to 0.</summary>
    [FieldOffset(0x7299)]
    public byte Unk_7299;

    /// <summary>Handle of the character that is speaking to the player, -1 for none.</summary>
    [FieldOffset(0x72A0)]
    [Source("FCEF40 sets it when a line starts, FCEC50 clears it to -1")]
    public long SpeakerHandle;

    /// <summary>Handle of the character that spoke before.</summary>
    [FieldOffset(0x72A8)]
    [Source("FCEC50 and FCEF40 move SpeakerHandle here")]
    public long PreviousSpeakerHandle;

    /// <summary>TalkParam ID of the line that is playing, -1 for none.</summary>
    [FieldOffset(0x72B0)]
    [Source("42E9F0 looks up TalkParam with it")]
    public int CurrentTalkParamId;

    /// <summary>Distance used for a talk line without its own, in metres.</summary>
    [FieldOffset(0x72B4)]
    [Source("FD5570 compares the distance to the player with it when the talk has no distance of its own")]
    public float DefaultTalkDistance;

    /// <summary>Distance from which the player counts as having left the conversation, in metres; 2.5 by default.</summary>
    [FieldOffset(0x72B8)]
    [Source("ESD function 32 compares a distance with it when the talk has no distance of its own")]
    public float DefaultLeaveDistance;

    /// <summary>Time left during which the player can't use items or actions because of a talk, in seconds.</summary>
    [FieldOffset(0x72BC)]
    [Source("ESD command SetTalkTime writes it; actions stay blocked while above 0")]
    public float TalkBlockTime;

    /// <summary>Time left during which prompts stay hidden after a talk line, in seconds.</summary>
    [FieldOffset(0x72C0)]
    [Source("FCF510 sets 1; prompts and item pickup are blocked while above 0")]
    public float ActionBlockTime;

    /// <summary>Seconds between two checks of how far the player moved.</summary>
    [FieldOffset(0x72C4)]
    [Source("FE9A70 checks the player's position again when MoveCheckTime reaches it")]
    public float MoveCheckInterval;

    /// <summary>Seconds since the last check of how far the player moved.</summary>
    [FieldOffset(0x72C8)]
    [Source("FE9A70 counts it up and clears it at each check")]
    public float MoveCheckTime;

    [FieldOffset(0x72CC)]
    [Source("ESD command TalkToPlayer in FDEE30 sets it; FE9A70 then checks the player's position at once and clears it")]
    public bool HasTalkStarted;

    /// <summary>Where the player was at the last check.</summary>
    [FieldOffset(0x72D0)]
    [Source("FE9A70 stores the player's position at each check")]
    public Vector4 PlayerPosition;

    /// <summary>How far the player moved between the last two checks, in metres.</summary>
    [FieldOffset(0x72E0)]
    [Source("FE9A70 stores the distance between the position now and PlayerPosition")]
    public float PlayerMoveDistance;

    [FieldOffset(0x72E4)]
    [Source("42F120 sets it when the player is hit; ESD HasPlayerBeenAttacked reads it, ClearPlayerDamageInfo clears it")]
    public bool WasPlayerAttacked;

    /// <summary>Handle of the character that last attacked the player, -1 for none.</summary>
    [FieldOffset(0x72E8)]
    [Source("42F120 stores the attacker's handle with WasPlayerAttacked, ClearPlayerDamageInfo sets -1")]
    public long PlayerAttackerHandle;

    /// <summary>Turns that talk scripts asked for.</summary>
    [FieldOffset(0x72F0)]
    [Source("ESD command TurnCharacterToFaceEntity uses it")]
    public CSEventTurnCtrl* TurnCtrl;

    /// <summary>The player died at once from falling.</summary>
    [FieldOffset(0x72F8)]
    [Source("441EE0 sets it; ESD function 228 PlayerDiedFromFallInstantly returns it in FD9550")]
    public bool DiedFromFallInstantly;

    [FieldOffset(0x72F9)]
    [Source("442810 sets it for the player; ESD PlayerDiedFromFallDamage follows it")]
    public bool DiedFromFall;

    /// <summary>The player is resting at a Site of Grace.</summary>
    [FieldOffset(0x72FA)]
    [Source("ESD commands StartBonfireAnimLoop and EndBonfireKindleAnimLoop set and clear it")]
    public bool IsBonfireAnimLooping;

    [FieldOffset(0x72FB)]
    [Source("ESD CompareBonfireState and CompareBonfireLevel use the two values below when set")]
    public bool UseDebugBonfireState;

    [FieldOffset(0x72FC)]
    [Source("ESD CompareBonfireState returns it when UseDebugBonfireState is set")]
    public byte DebugBonfireState;

    [FieldOffset(0x7300)]
    [Source("ESD CompareBonfireLevel tests it above 0 when UseDebugBonfireState is set")]
    public int DebugBonfireLevel;

    /// <summary>Not named yet. Seen: compared with FFh.</summary>
    [FieldOffset(0x7306)]
    public sbyte Unk_7306;

    /// <summary>Updates of the talk system so far.</summary>
    [FieldOffset(0x7308)]
    [Source("FE9A70 adds 1 at the end of each update")]
    public int FrameCount;

    /// <summary>Not named yet. Seen: passed as rcx to 80FEC9; tested for 0.</summary>
    [FieldOffset(0x7310)]
    public ulong Unk_7310;
}
