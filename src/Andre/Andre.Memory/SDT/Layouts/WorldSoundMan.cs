using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>NS_SPRJ::WorldSoundManImp</summary>
[GameClass("NS_SPRJ::WorldSoundManImp", Vtable = 0x29EEA80, Size = 0x1570)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x1570)]
public unsafe struct WorldSoundMan
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>World layout the sound areas are made from</summary>
    [FieldOffset(0x10)]
    [Source("constructor 8A88D0 takes the counts of areas and blocks from it")]
    public nint WorldInfo;

    /// <summary>Whether the sounds placed on the map may play</summary>
    [FieldOffset(0x18)]
    [Source("8AA810 passes it to every placed sound; 8A4950 stops a sound with a fade while it is 0")]
    public bool AreSoundPointsEnabled;

    /// <summary>Number of map areas</summary>
    [FieldOffset(0x1C)]
    [Source("from the world info; 8AA810 loops over +20 with it")]
    public int AreaCount;

    /// <summary>Array of the areas' sound data</summary>
    [FieldOffset(0x20)]
    [Source("8A88D0 points it at +40; entries of 20h bytes, WorldAreaSound")]
    public nint Areas;

    /// <summary>Number of map blocks</summary>
    [FieldOffset(0x28)]
    [Source("from the world info; number of entries at +30")]
    public int BlockCount;

    /// <summary>Array of the map blocks' sound data</summary>
    [FieldOffset(0x30)]
    [Source("8A88D0 points it at +2C0; entries of 78h bytes, WorldBlockSound")]
    public nint Blocks;

    /// <summary>Map music that plays now, -1 = none</summary>
    [FieldOffset(0x11C0)]
    [Source("8ACC00 sets it when it starts the music; a map block and sound index, 8AA2F0 finds the sound from it")]
    public int CurrentMapBgmId;

    /// <summary>Map music that should play next, -1 = none</summary>
    [FieldOffset(0x11C4)]
    [Source("8AA230 stores it for EMEVD 2010[03] and boss cutscenes; 8ACC00 changes to it")]
    public int NextMapBgmId;

    /// <summary>Map music that has just ended, -1 = none</summary>
    [FieldOffset(0x11C8)]
    [Source("8AA440 stores it when FMOD reports the end of the sound; 8ACC00 then starts the next music")]
    public int EndedMapBgmId;

    /// <summary>Whether the map music is to stop. Nothing in this game asks for it.</summary>
    [FieldOffset(0x11CC)]
    [Source("8AA200 sets it, which nothing calls; 8ACC00 stops the current and the next music")]
    public bool IsBgmStopRequested;

    /// <summary>Lock of the map music data</summary>
    [FieldOffset(0x11D0)]
    [Source("8AA440 locks it because FMOD calls it from another thread")]
    public DLPlainSpinLock BgmLock;

    /// <summary>Whether the next music waits for the right point of the current one</summary>
    [FieldOffset(0x11E0)]
    [Source("8ACC00 changes the music only after the callback that 8A48A0 registers, or at once when it is 0")]
    public bool WaitForBgmCallback;

    /// <summary>Whether the music is quieter because a map name is shown. As the time at MapNameVolumeTime is 0 in this game, it ends after one frame.</summary>
    [FieldOffset(0x11E4)]
    [Source("8AA580 sets it when the map name appears; 8ACC00 clears it when the time is over")]
    public bool IsMapNameVolumeActive;

    /// <summary>Music volume while a map name is shown</summary>
    [FieldOffset(0x11E8)]
    [Source("0.3 from constructor 8A88D0; 8ACC00 uses it as the volume; debug menu text for the volume in 8AB7C0")]
    public float MapNameBgmVolume;

    /// <summary>Seconds the music stays quieter when a map name appears. 0 in this game, which turns the feature off.</summary>
    [FieldOffset(0x11EC)]
    [Source("0 from constructor 8A88D0, only the debug menu function 8AB1D0 changes it; 8AA580 copies it to +11F0; debug text for the time to wait in 8AB7C0")]
    public float MapNameVolumeTime;

    /// <summary>Seconds the music stays quiet</summary>
    [FieldOffset(0x11F0)]
    [Source("8AA580 sets it from +11EC, 8ACC00 counts it down and sets volume 1 at the end")]
    public float MapNameVolumeTimeLeft;

    /// <summary>Seconds the map music takes to fade in</summary>
    [FieldOffset(0x11F4)]
    [Source("2 from constructor 8A88D0; 8A4520 passes it to the fade")]
    public float BgmFadeInTime;

    /// <summary>Seconds the map music takes to fade out when it is stopped; a change to the next music doesn't use it</summary>
    [FieldOffset(0x11F8)]
    [Source("0.7 from constructor 8A88D0; 8A44B0 passes it to the fade when the music is stopped")]
    public float BgmFadeOutTime;

    /// <summary>State of the map music: 0 normal, 1 before detection, 2 alert, 3 combat, 4 deathblow outside combat, 5 ordinary deathblow, 6 deathblow that ends a section</summary>
    [FieldOffset(0x11FC)]
    [Source("the EMEVD condition CSEcTestIsMapBgmState (65B2B0) reads it; 8AA950 copies it from +11FD each frame; the names of the values are in the table at 3B13980")]
    public byte MapBgmState;

    /// <summary>Highest music state found so far in this frame</summary>
    [FieldOffset(0x11FD)]
    [Source("8AA5C0 keeps the highest state of all characters; 8AA950 copies it to +11FC and clears it")]
    public byte CollectedMapBgmState;

    /// <summary>Whether the map music is to be paused or resumed</summary>
    [FieldOffset(0x11FE)]
    [Source("8AA560 and 8AA5A0 set it; 8ACC00 carries it out")]
    public bool IsBgmPauseChanged;

    /// <summary>What to do: 1 pause, 0 resume</summary>
    [FieldOffset(0x11FF)]
    [Source("8AA560 sets 1 at the start of a cutscene, 8AA5A0 sets 0 at its end")]
    public bool PauseBgm;

    /// <summary>Seconds of the fade for the pause or the resume</summary>
    [FieldOffset(0x1200)]
    [Source("8AA560 and 8AA5A0 store CutsceneParam.bgmFadeoutTime and bgmFadeinTime in it")]
    public float BgmPauseFadeTime;

    /// <summary>Finds the sound regions the player is in</summary>
    [FieldOffset(0x1208)]
    [Source("8A88D0 creates it with EE53D0; 8A6100 gives it the sound regions of a block")]
    public SoundRegionMan* SoundRegionMan;

    /// <summary>Works out how rooms and portals muffle sounds</summary>
    [FieldOffset(0x1210)]
    [Source("8A88D0 creates it with ED98C0; holds the boxes, portals, routes and boards")]
    public SoundOcclusionMan* SoundOcclusionMan;

    /// <summary>Number of sounds placed on the loaded blocks</summary>
    [FieldOffset(0x1218)]
    [Source("8A6810 adds the sounds of each block; shown as MaxNum by the debug menu")]
    public int SoundCount;

    /// <summary>Number of those sounds that are started</summary>
    [FieldOffset(0x121C)]
    [Source("8A6810 raises it for each started sound; shown as ReadyNum by the debug menu")]
    public int ReadySoundCount;

    /// <summary>Debug: menu of the world sounds</summary>
    [FieldOffset(0x1220)]
    [Source("8ABEC0 creates the menu WORLD SOUND")]
    public nint DebugMenu;

    /// <summary>Debug: menu of this manager</summary>
    [FieldOffset(0x1228)]
    [Source("8ABEC0 creates the menu WORLD SOUND MAN")]
    public nint DebugManMenu;

    /// <summary>Debug: menu of the map music</summary>
    [FieldOffset(0x1230)]
    [Source("8ABEC0 creates the menu MapBgmMan")]
    public nint DebugBgmMenu;

    /// <summary>Debug: menu with the changes of the music state</summary>
    [FieldOffset(0x1238)]
    [Source("8ABEC0 creates it for the history at +1258")]
    public nint DebugBgmHistoryMenu;

    /// <summary>Debug: allocator of the list at BgmStateCharactersHead</summary>
    [FieldOffset(0x1240)]
    [Source("allocator part of the list at +1248")]
    public nint BgmStateCharactersAllocator;

    /// <summary>Debug: head node of the list of characters that ask for the current music state</summary>
    [FieldOffset(0x1248)]
    [Source("8AA5C0 adds the character that causes the collected state")]
    public nint BgmStateCharactersHead;

    /// <summary>Debug: number of those characters</summary>
    [FieldOffset(0x1250)]
    [Source("count of the list at +1240")]
    public long BgmStateCharacterCount;

    /// <summary>Debug: allocator of the list at BgmStateHistoryHead</summary>
    [FieldOffset(0x1258)]
    [Source("allocator part of the list at +1260")]
    public nint BgmStateHistoryAllocator;

    /// <summary>Debug: head node of the list of music state changes</summary>
    [FieldOffset(0x1260)]
    [Source("8AA950 adds an entry when the state changes, 64 at most")]
    public nint BgmStateHistoryHead;

    /// <summary>Debug: number of music state changes in the list</summary>
    [FieldOffset(0x1268)]
    [Source("count of the list at +1258")]
    public long BgmStateHistoryCount;

    /// <summary>Debug: whether the changes of the music state are written down</summary>
    [FieldOffset(0x1270)]
    [Source("8ABC50 sets it when the menu is opened")]
    public bool IsBgmStateHistoryOn;

    /// <summary>Debug: menu of the placed sounds</summary>
    [FieldOffset(0x1278)]
    [Source("8ABEC0 creates the menu SoundPoint")]
    public nint DebugSoundPointMenu;

    /// <summary>Debug: shape of the sound the menu places</summary>
    [FieldOffset(0x1280)]
    [Source("the menu in 8ABEC0 offers 2 sphere and 5 box")]
    public int DebugSoundShape;

    /// <summary>Debug: ID of the sound the menu places</summary>
    [FieldOffset(0x1284)]
    [Source("menu number in 8ABEC0")]
    public int DebugSoundId;

    [FieldOffset(0x1288)]
    public SprjEzVoidTask_SprjEzTask EzVoidTask_SprjEzTask;

    /// <summary>Not named yet. Seen: compared with -1; compared with -2; set to -2.</summary>
    [FieldOffset(0x14A0)]
    public uint Unk_14A0;

    /// <summary>Allocator of the map at BlockSoundMapHead</summary>
    [FieldOffset(0x14B0)]
    [Source("allocator part of the map at +14B8")]
    public nint BlockSoundMapAllocator;

    /// <summary>Head node of a map of sound data by map block</summary>
    [FieldOffset(0x14B8)]
    [Source("8AA4A0 takes the entry of a block out when the block is unloaded")]
    public nint BlockSoundMapHead;

    /// <summary>Number of blocks in that map</summary>
    [FieldOffset(0x14C0)]
    [Source("count of the map at +14B0")]
    public long BlockSoundMapCount;

    /// <summary>Debug: menu for the sound space of the floor under the player</summary>
    [FieldOffset(0x14C8)]
    [Source("8ABEC0 creates the menu FloorHitReverb")]
    public nint DebugFloorReverbMenu;

    /// <summary>Debug: text of the floor reverb menu</summary>
    [FieldOffset(0x14D0)]
    [Source("8AB030 sets it as the text of the menu at +14C8")]
    public DLString DebugFloorReverbMenuText;

    /// <summary>Debug: meant as the name of the collision part the player stands on. Always empty in this game.</summary>
    [FieldOffset(0x1500)]
    [Source("shown as Hit PartsName by the debug menu 8AB7C0; 8AB1D0 looks up the changed parts with it; 8AB030 empties it and nothing fills it")]
    public DLString CurrentHitPartName;

    /// <summary>Debug: meant as the map block the player is on. Always -1 in this game.</summary>
    [FieldOffset(0x1530)]
    [Source("text \"Current MapName\" of the debug menu 8AB7C0; 8AB1D0 looks up the changed parts with it; 8AB030 sets it to -1 and nothing else writes it")]
    public int CurrentMapId;

    /// <summary>Debug: meant as the sound space type of the collision part the player stands on. Always -1 in this game.</summary>
    [FieldOffset(0x1538)]
    [Source("text \"Hit SoundSpaceType\" of the debug menu 8AB7C0; 8AB030 sets it to -1 and nothing else writes it")]
    public int HitSoundSpaceType;

    /// <summary>Debug: sound space type used instead of the floor's, -1 = none. A sound region the player is in goes before it.</summary>
    [FieldOffset(0x153C)]
    [Source("text \"Hit OverrideType\" of the debug menu 8AB7C0; the menu function 8AB1D0 changes it, 8AB030 and 8A9A60 set -1; 8AA250 and 8AA2A0 return it when the player is in no sound region")]
    public int ForcedSoundSpaceType;

    /// <summary>Debug: collision part that is drawn now, -1 = none</summary>
    [FieldOffset(0x1540)]
    [Source("8AB030 finds the collision part with it and turns its display off again")]
    public int DisplayedHitId;

    /// <summary>Debug: shows the floor parts without asking</summary>
    [FieldOffset(0x1548)]
    [Source("shown as AutoRigidDisp by the menu in 8ABEC0")]
    public bool AutoRigidDisplay;

    /// <summary>Debug: allocator of the map at EditedHitsHead</summary>
    [FieldOffset(0x1550)]
    [Source("allocator part of the map at +1558")]
    public nint EditedHitsAllocator;

    /// <summary>Debug: head node of the map of changed collision parts</summary>
    [FieldOffset(0x1558)]
    [Source("the FloorHitReverb menu adds the parts changed in it")]
    public nint EditedHitsHead;

    /// <summary>Debug: number of changed collision parts</summary>
    [FieldOffset(0x1560)]
    [Source("shown as Edited Hit Num by the menu")]
    public long EditedHitCount;
}
