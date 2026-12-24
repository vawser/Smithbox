using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>What CS::CSSoundImp points to at 0x310. It has no vtable, so the game doesn't tell its name. Chooses and plays the background music: map, field battle and boss music</summary>
[GameClass("CS::CSSoundImp+310")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x166C)]
public unsafe struct SoundBgmController
{
    /// <summary>Whether the main music is playing</summary>
    [FieldOffset(0x1)]
    [Source("EFE230 sets it when sound type 6, ID 0 is started")]
    public bool IsMainBgmPlaying;

    /// <summary>Whether the second music is playing</summary>
    [FieldOffset(0x2)]
    [Source("EFE230 sets it when sound type 6, ID 555555555 is started")]
    public bool IsSecondBgmPlaying;

    /// <summary>Whether the music waits after a boss fight before it changes</summary>
    [FieldOffset(0x7)]
    [Source("EFED50 sets it on boss request -2 and counts +19C up to 5 s")]
    public bool IsWaitingAfterBossBgm;

    /// <summary>Whether the music is silenced for a while, as at a fog gate</summary>
    [FieldOffset(0x8)]
    [Source("EFE230 holds it while +194 is above 0")]
    public bool IsBgmSuppressed;

    /// <summary>Whether the silence has been sent to Wwise</summary>
    [FieldOffset(0x9)]
    [Source("EFFCD0 sets it (piece AEA97) after it has sent the silent state")]
    public bool IsSuppressStateSent;

    /// <summary>Whether the choice of music is held back</summary>
    [FieldOffset(0xA)]
    [Source("EFE230 holds it while +198 is above 0")]
    public bool IsUpdateHeld;

    /// <summary>Bits of the battles going on: bit 1 is the normal field battle, bits 2-31 are the slots</summary>
    [FieldOffset(0x10)]
    [Source("EFED50 builds it from the slot bytes at +9D and +DF")]
    public uint BattleSlotMask;

    /// <summary>Number of the battle slot the music follows</summary>
    [FieldOffset(0x14)]
    [Source("EFED50")]
    public int BattleSlot;

    /// <summary>Battle state of the ordinary enemies; 2 = in battle</summary>
    [FieldOffset(0x9C)]
    [Source("EFED50 reads it from CSWorldAiManager+38A0")]
    public byte FieldBattleState;

    /// <summary>Battle state of each battle slot</summary>
    [FieldOffset(0x9D)]
    [Source("EFED50 fills it with 332EE0")]
    public fixed byte SlotBattleStates[32];

    /// <summary>Slot states set by event scripts and not applied yet, 0-2, for the slots 3 to 30</summary>
    [FieldOffset(0xC0)]
    [Source("EFD300 writes entry slot-3 for the slots 3 to 30 (EMEVD 2010[12])")]
    public fixed byte PendingSlotStates[28];

    /// <summary>What to do with the main music: 0 start, 1 stop, -1 nothing</summary>
    [FieldOffset(0x110)]
    [Source("EFE230 reads and clears it")]
    public int MainBgmRequest;

    /// <summary>Which part of the code asked for the main music change, 1-3</summary>
    [FieldOffset(0x114)]
    [Source("written with +110")]
    public int MainBgmRequestSource;

    /// <summary>What to do with the second music: 0 start, 1 stop, -1 nothing</summary>
    [FieldOffset(0x118)]
    [Source("EFE230 reads and clears it")]
    public int SecondBgmRequest;

    /// <summary>BGM place now sent to Wwise; 999 = none</summary>
    [FieldOffset(0x11C)]
    [Source("EFFCD0 compares it before it sends the state BgmPlaceType")]
    public short BgmPlace;

    /// <summary>BGM place of the map; 999 = none</summary>
    [FieldOffset(0x11E)]
    [Source("EFED50 copies it from the default info of the map (map info +84)")]
    public short MapBgmPlace;

    /// <summary>BGM place of the region the player is in; 999 = none</summary>
    [FieldOffset(0x120)]
    [Source("EFED50 copies it from the sound region search at +360; it wins over +11E")]
    public short RegionBgmPlace;

    /// <summary>Enemy type the music follows, as an index into the enemy type names</summary>
    [FieldOffset(0x124)]
    [Source("EFFCD0 sends the name with this index of the list at +1B0")]
    public int BgmEnemyType;

    /// <summary>Row of the boss that chooses the boss music</summary>
    [FieldOffset(0x128)]
    [Source("EFED50 copies it from +168, EFFCD0 sends it")]
    public int BossBgmChrId;

    /// <summary>State of the boss fight: 0 battle, 1 HU1, 2 HU2, 3 no battle</summary>
    [FieldOffset(0x130)]
    [Source("EFFCD0 sends the state BossBattleState")]
    public int BossBattleState;

    /// <summary>Time of day for the music: 0 day, 1 night</summary>
    [FieldOffset(0x134)]
    [Source("EFED50: 0 from 5.75 to 19.999 h, else 1; EFFCD0 sends it")]
    public int TimeZone;

    /// <summary>Whether a field battle is going on: 0 no, 1 yes</summary>
    [FieldOffset(0x138)]
    [Source("EFED50 from the battle slots, EFFCD0 sends FieldBattleState")]
    public int FieldBattleBgmState;

    /// <summary>Whether the field music is silent: 0 no, 1 yes</summary>
    [FieldOffset(0x13C)]
    [Source("EFED50 sets 1 when +120 is 999, EFFCD0 sends FieldBgmSilent")]
    public int FieldBgmSilent;

    /// <summary>Course of the expedition: 1-3 matching and landing, 4-11 day 1, 12-19 day 2, 20 start of day 3, 21 last boss beaten, 22 tutorial</summary>
    [FieldOffset(0x140)]
    [Source("EFED50 from event flags 7500 to 7512 and the day phase, EFFCD0 sends it with F0DA60")]
    public int GameFlow;

    /// <summary>Whether the player is in a hot spot; 255 = not sent yet</summary>
    [FieldOffset(0x144)]
    [Source("EFED50 from event flag 9025, EFFCD0 sends the state HotSpot")]
    public byte IsHotSpot;

    /// <summary>Whether the crystal curse area is active; 255 = not sent yet</summary>
    [FieldOffset(0x145)]
    [Source("EFED50 from event flag 9045, EFFCD0 sends the state CrystalCurseArea")]
    public byte IsCrystalCurseArea;

    /// <summary>Number of the sky in use; -1 = not sent yet</summary>
    [FieldOffset(0x148)]
    [Source("EFED50 from WorldPlayAreaManager 68B0F0 on map area 60, EFFCD0 sends it with F0E410")]
    public int Skydome;

    /// <summary>State shared by the boss fights, 0-5; -1 = not sent yet</summary>
    [FieldOffset(0x14C)]
    [Source("EFED50 takes it from +158, EFFCD0 sends it with F0D7E0")]
    public int BossCommonState;

    /// <summary>Hero whose personal story runs, 0 none, 1-10; -1 = not sent yet</summary>
    [FieldOffset(0x150)]
    [Source("EFED50 takes it from +15C, EFFCD0 sends it with F0E0D0")]
    public int PersonalScenario;

    /// <summary>Boss state asked for by an event script; -1 = none</summary>
    [FieldOffset(0x158)]
    [Source("EFD320 writes it (EMEVD 2010[13])")]
    public int BossCommonStateRequest;

    /// <summary>Personal story asked for by an event script; -1 = none</summary>
    [FieldOffset(0x15C)]
    [Source("EFD330 writes it (EMEVD 2010[14])")]
    public int PersonalScenarioRequest;

    /// <summary>Boss music state asked for by an event script: 0 battle, 1 HU1, 2 HU2, -1 and -2 stop, -9999 none</summary>
    [FieldOffset(0x160)]
    [Source("EFD0E0 writes it (EMEVD 2010[10])")]
    public int BossBgmRequestState;

    /// <summary>Enemy type of the boss music asked for</summary>
    [FieldOffset(0x164)]
    [Source("EFD0E0 writes the index found through WwiseValueToStrParam_BgmBossChrIdConv")]
    public int BossBgmRequestEnemyType;

    /// <summary>Boss row of the boss music asked for</summary>
    [FieldOffset(0x168)]
    [Source("EFD0E0 writes the row it was given")]
    public int BossBgmRequestChrId;

    /// <summary>Request of an event script: 1 play, 2 stop</summary>
    [FieldOffset(0x174)]
    [Source("EFD340 writes 1 and EFD3E0 writes 2 (EMEVD 2010[07])")]
    public short ResidentBgmRequest;

    /// <summary>Seconds until the BGM place may change again</summary>
    [FieldOffset(0x190)]
    [Source("EFED50 starts it at 2 when the place changes and counts it down")]
    public float BgmPlaceChangeDelay;

    /// <summary>Seconds the music stays silent</summary>
    [FieldOffset(0x194)]
    [Source("EFD3B0 sets it (EMEVD 2010[11]); EFE230 counts it down")]
    public float SuppressTime;

    /// <summary>Seconds the choice of music is held back</summary>
    [FieldOffset(0x198)]
    [Source("EFE230 counts it down and skips the choice of music until then")]
    public float UpdateHoldTime;

    /// <summary>Seconds since the boss music was told to stop</summary>
    [FieldOffset(0x19C)]
    [Source("EFED50 counts it up to 5 s while +7 is set")]
    public float AfterBossBgmTimer;

    /// <summary>Sound object the music plays on</summary>
    [FieldOffset(0x1A8)]
    [Source("EFD340 plays on it, EFD3E0 stops it")]
    public MoWwiseSoundObj* BgmSoundObj;

    /// <summary>Names of the enemy types music can follow</summary>
    [FieldOffset(0x1B0)]
    [Source("72h names of 32 characters each; EFD0E0 and EFFCD0 index it with +164 and +124")]
    public fixed byte EnemyTypeNames[3648];

    /// <summary>Debug: stop choosing the music state</summary>
    [FieldOffset(0x164D)]
    [Source("EFED50 returns when it is set")]
    public bool IsStateUpdateStopped;

    /// <summary>Debug: seconds of silence to use</summary>
    [FieldOffset(0x1654)]
    [Source("EFD3B0 uses it instead of its argument when it is above 0")]
    public float ForcedSuppressTime;

    /// <summary>Debug: course of the expedition to use; -1 = none</summary>
    [FieldOffset(0x165C)]
    [Source("EFED50 uses it instead when it isn't -1")]
    public int ForcedGameFlow;

    /// <summary>Debug: hot spot state to use; -1 = none</summary>
    [FieldOffset(0x1660)]
    [Source("EFED50 uses it instead of the flag when it isn't -1")]
    public sbyte ForcedHotSpot;

    /// <summary>Debug: crystal curse state to use; -1 = none</summary>
    [FieldOffset(0x1661)]
    [Source("EFED50 uses it instead of the flag when it isn't -1")]
    public sbyte ForcedCrystalCurseArea;

    /// <summary>Debug: sky number to use; -1 = none</summary>
    [FieldOffset(0x1662)]
    [Source("EFED50 uses it instead when it isn't -1")]
    public short ForcedSkydome;

    /// <summary>Debug: shared boss state to use; -1 = none</summary>
    [FieldOffset(0x1664)]
    [Source("EFED50 uses it instead when it isn't -1")]
    public int ForcedBossCommonState;

    /// <summary>Debug: personal story to use; -1 = none</summary>
    [FieldOffset(0x1668)]
    [Source("EFED50 uses it instead when it isn't -1")]
    public int ForcedPersonalScenario;
}
