using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>NS_SPRJ::SprjSoundImp</summary>
[GameClass("NS_SPRJ::SprjSoundImp", Vtable = 0x2BAB790, Size = 0xE0)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xE0)]
public unsafe struct SprjSound
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>List of the sound instances being updated (allocator, head and count)</summary>
    [FieldOffset(0x8)]
    [Source("list the update 1126320 walks; it splices the new sounds in from +20")]
    public nint ActiveFd4SoundList;

    /// <summary>Head node of the active sound instance list</summary>
    [FieldOffset(0x10)]
    [Source("std::list head of +8")]
    public nint ActiveFd4SoundHead;

    /// <summary>Number of active sound instances</summary>
    [FieldOffset(0x18)]
    [Source("std::list count of +8")]
    public long ActiveFd4SoundCount;

    /// <summary>List of sound instances created since the last update (allocator, head and count)</summary>
    [FieldOffset(0x20)]
    [Source("1126320 moves its nodes to the list at +8")]
    public nint PendingFd4SoundList;

    /// <summary>Head node of the new sound instance list</summary>
    [FieldOffset(0x28)]
    [Source("std::list head of +20")]
    public nint PendingFd4SoundHead;

    /// <summary>Number of new sound instances</summary>
    [FieldOffset(0x30)]
    [Source("std::list count of +20")]
    public long PendingFd4SoundCount;

    /// <summary>Lock of the list of new sounds</summary>
    [FieldOffset(0x38)]
    [Source("11265F0 locks it around each use of the list at +20")]
    public DLPlainLightMutex PendingLock;

    /// <summary>Not named yet. Seen: set to 0.</summary>
    [FieldOffset(0x70)]
    public ulong Unk_70;

    /// <summary>File with extra data of the sound events, while it loads</summary>
    [FieldOffset(0x78)]
    [Source("1126060 requests wwise:/AdditionalEventInfo.moaeibnd and stores it; 1126290 releases it once it is loaded")]
    public nint AdditionalEventInfoFile;

    /// <summary>Whether the sound system has started shutting down</summary>
    [FieldOffset(0x80)]
    [Source("1126170 sets it when it begins the teardown")]
    public bool IsFinalizeStarted;

    /// <summary>Whether the sound system has finished shutting down</summary>
    [FieldOffset(0x81)]
    [Source("1126170 sets it when the teardown is done")]
    public bool IsFinalizeFinished;

    /// <summary>Debug: menu of the sound system</summary>
    [FieldOffset(0x88)]
    [Source("1126E80 creates the menu FDP SOUND; 1125B00 returns it")]
    public nint DebugMenu;

    /// <summary>Debug: which sound banks the menu has loaded</summary>
    [FieldOffset(0xA0)]
    [Source("the menus in 1126AA0 and 1126C00 switch the entries: 0 the resident banks, the others one main bank each")]
    public fixed byte DebugLoadedBanks[14];

    /// <summary>Debug: data of the sounds that play</summary>
    [FieldOffset(0xB0)]
    [Source("1125BD0 creates it")]
    public SprjFD4MoDebugInfo* DebugInfo;

    /// <summary>Debug: shows the IDs of the sounds that play</summary>
    [FieldOffset(0xB8)]
    [Source("1125BD0 creates it")]
    public SprjFD4DbgSoundIdViewer* DebugSoundIdViewer;

    /// <summary>Debug: plays a sound picked in a menu</summary>
    [FieldOffset(0xC0)]
    [Source("1125BD0 creates it")]
    public CSFD4DbgSoundPlayer* DebugSoundPlayer;

    /// <summary>Allocator of the list at ReloadingBanksHead</summary>
    [FieldOffset(0xC8)]
    [Source("1125D90 adds a node with it")]
    public nint ReloadingBanksAllocator;

    /// <summary>Debug: head node of the list of sound banks that are loaded again</summary>
    [FieldOffset(0xD0)]
    [Source("1127050 (RequestReloadSoundbank) adds a bank; 1126320 waits until all are loaded, then starts the map sounds again and empties the list")]
    public nint ReloadingBanksHead;

    /// <summary>Debug: number of sound banks that are loaded again</summary>
    [FieldOffset(0xD8)]
    [Source("count of the list at +C8")]
    public long ReloadingBankCount;
}
