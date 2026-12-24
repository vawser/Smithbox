using System.Numerics;
using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::CSWorldTalkManImpl. Runs the talk scripts (ESD) of all loaded maps and tracks who is speaking to the player.</summary>
[GameClass("CS::CSWorldTalkManImpl", Vtable = 0x2C05DB0, Size = 0x9360)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x9360)]
public unsafe struct CSWorldTalkMan
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0x10)]
    [Source("constructor argument, its counts size the three arrays below")]
    public WorldInfo* WorldInfo;

    [FieldOffset(0x18)]
    [Source("constructor builds that many CSWorldAreaTalk")]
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
    [FieldOffset(0x91A0)]
    [Source("constructor adds every area and grid area, 43F860 and EB08B0 walk it")]
    public fixed long AllAreas[34];

    [FieldOffset(0x92B0)]
    [Source("constructor adds 1 for every pointer it puts in AllAreas")]
    public int AllAreaCount;

    /// <summary>Talk of characters that belong to no map.</summary>
    [FieldOffset(0x92B8)]
    [Source("constructor makes a CSWorldDynamicTalk")]
    public CSWorldDynamicTalk* DynamicTalk;

    [FieldOffset(0x92C0)]
    public byte Unk_92C0;

    [FieldOffset(0x92C4)]
    public uint Unk_92C4;

    /// <summary>The talk line that is playing leaves the player free to use items and actions.</summary>
    [FieldOffset(0x92C8)]
    [Source("item, magic and pad input checks treat a running talk line as none when set")]
    public bool CanActWhileTalking;

    [FieldOffset(0x92C9)]
    public byte Unk_92C9;

    /// <summary>Handle of the character that is speaking to the player, -1 for none.</summary>
    [FieldOffset(0x92D0)]
    [Source("E9CE20 sets it when a line starts, E9CC70 clears it to -1")]
    public long SpeakerHandle;

    /// <summary>Handle of the character that spoke before.</summary>
    [FieldOffset(0x92D8)]
    [Source("E9CC70 and E9CE20 move SpeakerHandle here")]
    public long PreviousSpeakerHandle;

    /// <summary>TalkParam ID of the line that is playing, -1 for none.</summary>
    [FieldOffset(0x92E0)]
    [Source("43F700 looks up TalkParam with it")]
    public int CurrentTalkParamId;

    [FieldOffset(0x92E4)]
    public float Unk_92E4;

    /// <summary>Distance from which the player counts as having left the conversation, in metres; 2.5 by default.</summary>
    [FieldOffset(0x92E8)]
    [Source("ESD function 32 compares a distance with it when the talk has no distance of its own")]
    public float DefaultLeaveDistance;

    /// <summary>Time left during which the player can't use items or actions because of a talk, in seconds.</summary>
    [FieldOffset(0x92EC)]
    [Source("ESD command SetTalkTime writes it; actions stay blocked while above 0")]
    public float TalkBlockTime;

    /// <summary>Time left during which prompts stay hidden after a talk line, in seconds.</summary>
    [FieldOffset(0x92F0)]
    [Source("E9D380 sets 1; prompts and item pickup are blocked while above 0")]
    public float ActionBlockTime;

    [FieldOffset(0x92F4)]
    public ulong Unk_92F4;

    [FieldOffset(0x92FC)]
    [Source("ESD command TalkToPlayer sets it")]
    public bool HasTalkStarted;

    [FieldOffset(0x9300)]
    public Vector4 Unk_9300;

    [FieldOffset(0x9314)]
    [Source("43F860 sets it when the player is hit; ESD HasPlayerBeenAttacked reads it, ClearPlayerDamageInfo clears it")]
    public bool WasPlayerAttacked;

    /// <summary>Handle of the character that last attacked the player, -1 for none.</summary>
    [FieldOffset(0x9318)]
    [Source("43F860 stores the attacker's handle with WasPlayerAttacked, ClearPlayerDamageInfo sets -1")]
    public long PlayerAttackerHandle;

    /// <summary>Turns that talk scripts asked for.</summary>
    [FieldOffset(0x9320)]
    [Source("ESD command TurnCharacterToFaceEntity uses it")]
    public CSEventTurnCtrl* TurnCtrl;

    [FieldOffset(0x9329)]
    [Source("44E7E0 sets it for the player; ESD PlayerDiedFromFallDamage follows it")]
    public bool DiedFromFall;

    /// <summary>File handle of the common talk scripts.</summary>
    [FieldOffset(0x9330)]
    [Source("constructor reads talkscript:/%s.talkesdbnd into it")]
    public nint TalkEsdFile;

    /// <summary>File handle of the debug names of the common talk scripts.</summary>
    [FieldOffset(0x9338)]
    [Source("constructor reads TestData:/edd/%s.eddbnd into it")]
    public nint DebugEddFile;

    /// <summary>The player is resting at a Site of Grace.</summary>
    [FieldOffset(0x9340)]
    [Source("ESD commands StartBonfireAnimLoop and EndBonfireKindleAnimLoop set and clear it")]
    public bool IsBonfireAnimLooping;

    [FieldOffset(0x9341)]
    [Source("ESD CompareBonfireState and CompareBonfireLevel use the two values below when set")]
    public bool UseDebugBonfireState;

    [FieldOffset(0x9342)]
    [Source("ESD CompareBonfireState returns it when UseDebugBonfireState is set")]
    public byte DebugBonfireState;

    [FieldOffset(0x9344)]
    [Source("ESD CompareBonfireLevel tests it above 0 when UseDebugBonfireState is set")]
    public int DebugBonfireLevel;

    [FieldOffset(0x934A)]
    public byte Unk_934A;

    [FieldOffset(0x9350)]
    public ulong Unk_9350;
}
