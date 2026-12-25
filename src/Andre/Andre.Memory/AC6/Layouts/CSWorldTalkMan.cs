using System.Numerics;
using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>CS::CSWorldTalkManImpl. Its size isn't known: the struct ends at the last field found. Runs the talk scripts (ESD) of all loaded maps and tracks who is speaking to the player.</summary>
[GameClass("CS::CSWorldTalkManImpl")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x5360)]
public unsafe struct CSWorldTalkMan
{
    /// <summary>Not named yet. Seen: passed as r8 to virtual 0 of CS::CSWorldTalkManImpl.</summary>
    [FieldOffset(0x0)]
    public ulong Unk_0;

    [FieldOffset(0x18)]
    [Source("17B99B0 and 17BA150 test area indices against it")]
    public int AreaCount;

    /// <summary>Array of AreaCount entries, one for each legacy map area.</summary>
    [FieldOffset(0x20)]
    [Source("17B99B0 and 17BA150 step through it by 0x88")]
    public CSWorldAreaTalk* Areas;

    [FieldOffset(0x28)]
    [Source("17B9AD0 and 17BA250 test block indices against it")]
    public int BlockCount;

    /// <summary>Array of BlockCount entries, one for each map block.</summary>
    [FieldOffset(0x30)]
    [Source("17B9AD0 and 17BA250 step through it by 0xD0")]
    public CSWorldBlockTalk* Blocks;

    /// <summary>Not named yet. Seen: passed as rcx to 178976A; tested for 0.</summary>
    [FieldOffset(0x60)]
    public ulong Unk_60;

    /// <summary>Pointers to all areas, the legacy ones first.</summary>
    [FieldOffset(0x5050)]
    [Source("17B99F0, 17B9A50 and 17BA190 search it by area number, 17B21B0 runs all")]
    public fixed long AllAreas[34];

    /// <summary>How many entries of AllAreas are used.</summary>
    [FieldOffset(0x51A8)]
    [Source("17B21B0 and 17B99F0 walk AllAreas with it")]
    public int AllAreaCount;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 0; passed as rcx to 2921E60.</summary>
    [FieldOffset(0x51B0)]
    public ulong Unk_51B0;

    /// <summary>Talk that belongs to the player character itself.</summary>
    [FieldOffset(0x51B8)]
    [Source("17B9B20 makes it from TentativePlayerParam.talkId1 and the following ones, 17B21B0 runs it after all areas")]
    public nint PlayerTalk;

    /// <summary>Not named yet. Seen: passed as rdx to 6062A70.</summary>
    [FieldOffset(0x51C0)]
    public ulong Unk_51C0;

    /// <summary>Not named yet. Seen: passed as r8 to 6062A70.</summary>
    [FieldOffset(0x51C8)]
    public ulong Unk_51C8;

    /// <summary>The player used a talk prompt or the prompt that skips talk in this frame. A talk line that is playing then ends early.</summary>
    [FieldOffset(0x51D0)]
    [Source("11A69C0's prompts for talk; 1799FE0 ends a line with it and 1278510, 1799270 set it")]
    public bool IsTalkPromptUsed;

    /// <summary>Not named yet. Seen: used in ESD function 4 ; set to -1.</summary>
    [FieldOffset(0x51D4)]
    public uint Unk_51D4;

    /// <summary>The talk line that is playing leaves the player free to use items and actions.</summary>
    [FieldOffset(0x51D8)]
    [Source("736270, 1195100 and 11A69C0 treat a running talk line as none when set")]
    public bool CanActWhileTalking;

    /// <summary>Not named yet. Seen: used in ESD function 4 ; set to 0.</summary>
    [FieldOffset(0x51D9)]
    public byte Unk_51D9;

    /// <summary>Not named yet. Seen: compared with the result of 1784C70; compared with 0; set to 0.</summary>
    [FieldOffset(0x51DB)]
    public byte Unk_51DB;

    /// <summary>Handle of the one who speaks to the player now, -1 for none.</summary>
    [FieldOffset(0x51E8)]
    [Source("1781810 stores it when a talk line starts, 17811C0 sets it to -1 when the same speaker's line ends")]
    public long SpeakerHandle;

    /// <summary>Not named yet. Seen: copied to CSWorldTalkMan&lt;CS::CSWorldTalkManImpl&gt;+5208; copied to another object.</summary>
    [FieldOffset(0x51F0)]
    public uint Unk_51F0;

    /// <summary>Handle of the one who spoke before.</summary>
    [FieldOffset(0x5200)]
    [Source("1781810 and 17811C0 move SpeakerHandle here")]
    public long PreviousSpeakerHandle;

    /// <summary>Not named yet. Seen: set to CSWorldTalkMan&lt;CS::CSWorldTalkManImpl&gt;+51F0; copied to another object.</summary>
    [FieldOffset(0x5208)]
    public uint Unk_5208;

    /// <summary>Distance used for a talk line without its own, in metres.</summary>
    [FieldOffset(0x5210)]
    [Source("1796BE0 (ESD) takes it for a talk line without a distance of its own")]
    public float DefaultTalkDistance;

    /// <summary>Distance from which the player counts as having left the conversation, in metres.</summary>
    [FieldOffset(0x5214)]
    [Source("ESD function 32 compares a distance with it when the talk has no distance of its own")]
    public float DefaultLeaveDistance;

    /// <summary>Time left during which the player can't use items or actions because of a talk, in seconds.</summary>
    [FieldOffset(0x5218)]
    [Source("ESD command SetTalkTime writes it; 736270, BA9730 and BAA5A0 block actions and items while it is above 0")]
    public float TalkBlockTime;

    /// <summary>Time left during which prompts stay hidden after a talk line, in seconds.</summary>
    [FieldOffset(0x521C)]
    [Source("1781D00 sets 1; 736270, 1195100 and 11A69C0 block prompts and pickup while above 0")]
    public float ActionBlockTime;

    /// <summary>Not named yet. Seen: set to 0.05f.</summary>
    [FieldOffset(0x5220)]
    public float Unk_5220;

    /// <summary>Seconds between two checks of how far the player moved.</summary>
    [FieldOffset(0x5224)]
    [Source("17BD130 checks the player's position again when MoveCheckTime reaches it")]
    public float MoveCheckInterval;

    /// <summary>Seconds since the last check of how far the player moved.</summary>
    [FieldOffset(0x5228)]
    [Source("17BD130 counts it up and clears it at each check")]
    public float MoveCheckTime;

    [FieldOffset(0x522C)]
    [Source("ESD command TalkToPlayer sets it; 17BD130 then checks the position at once and clears it")]
    public bool HasTalkStarted;

    /// <summary>Where the player was at the last check.</summary>
    [FieldOffset(0x5230)]
    [Source("17BD130 compares the player's position with it and stores the new one")]
    public Vector4 PlayerPosition;

    /// <summary>Someone attacked the player since the script last cleared it.</summary>
    [FieldOffset(0x5240)]
    [Source("8635E0 sets it, ESD function 33 returns it, an ESD command clears it")]
    public bool WasPlayerAttacked;

    /// <summary>Handle of the character that last attacked the player, -1 for none.</summary>
    [FieldOffset(0x5248)]
    [Source("8635E0 stores it with WasPlayerAttacked, -1 when that is cleared")]
    public long PlayerAttackerHandle;

    /// <summary>Turns that talk scripts asked for.</summary>
    [FieldOffset(0x5250)]
    [Source("17BC1C0 updates it each frame, 17A15C8 (ESD turn command) adds to it")]
    public CSEventTurnCtrl* TurnCtrl;

    /// <summary>A talk script plays the looping rest animation of a bonfire.</summary>
    [FieldOffset(0x525C)]
    [Source("ESD commands StartBonfireAnimLoop and EndBonfireKindleAnimLoop set and clear it")]
    public bool IsBonfireAnimLooping;

    /// <summary>Not named yet. Seen: compared with 0; tested for 0; set to 0.</summary>
    [FieldOffset(0x525D)]
    public byte Unk_525D;

    /// <summary>Not named yet. Seen: set to 0; set to 1.</summary>
    [FieldOffset(0x525E)]
    public byte Unk_525E;

    /// <summary>Not named yet. Seen: compared with 0; copied to another object; set to 0.</summary>
    [FieldOffset(0x5268)]
    public ulong Unk_5268;

    /// <summary>Not named yet. Seen: copied to another object; set to 0.</summary>
    [FieldOffset(0x5270)]
    public ulong Unk_5270;

    /// <summary>Not named yet. Seen: compared with FFh; passed as r8 to D67470.</summary>
    [FieldOffset(0x5342)]
    public byte Unk_5342;

    /// <summary>Not named yet. Seen: passed as r8 to 1C79928.</summary>
    [FieldOffset(0x534C)]
    public uint Unk_534C;

    /// <summary>Not named yet. Seen: passed as rcx to 178A550; tested for 0.</summary>
    [FieldOffset(0x5350)]
    public ulong Unk_5350;

    /// <summary>Not named yet. Seen: points to an object: reads its +8 (UInt64); tested for 0.</summary>
    [FieldOffset(0x5358)]
    public ulong Unk_5358;
}
