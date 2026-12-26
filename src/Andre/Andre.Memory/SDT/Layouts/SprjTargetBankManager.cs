using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>NS_SPRJ::SprjTargetBankManagerImp. Its size isn't known: the struct ends at the last field found. Keeps a list of the characters that can be targets, so searches need not go through all</summary>
[GameClass("NS_SPRJ::SprjTargetBankManagerImp")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xBC)]
public unsafe struct SprjTargetBankManager
{
    /// <summary>Allocator of TargetsBegin</summary>
    [FieldOffset(0x0)]
    [Source("6157F0 frees the old list through it")]
    public nint Allocator;

    /// <summary>Characters that can be targets, 8 bytes each</summary>
    [FieldOffset(0x8)]
    [Source("614DD0 fills it; the search 5B1020 goes through it")]
    public nint TargetsBegin;

    /// <summary>End of the entries in TargetsBegin</summary>
    [FieldOffset(0x10)]
    [Source("614DD0 raises it for each character")]
    public nint TargetsEnd;

    /// <summary>End of the memory of TargetsBegin</summary>
    [FieldOffset(0x18)]
    [Source("6157F0 sets it when it makes the list larger")]
    public nint TargetsCapacityEnd;

    /// <summary>Seconds between two updates of the list of targets; default 5</summary>
    [FieldOffset(0x20)]
    [Source("debug menu text ターゲット一覧更新頻度; 614DD0 makes the list again once UpdateTimer reaches it; constructor 6142B0 sets 5")]
    public float UpdateInterval;

    /// <summary>Seconds since the last update of the list of targets</summary>
    [FieldOffset(0x24)]
    [Source("debug menu text 現在の更新時間; 614DD0 adds the frame time and clears it with each update")]
    public float UpdateTimer;

    /// <summary>Target searches planned for each of the next 100 frames, used as a ring</summary>
    [FieldOffset(0x28)]
    [Source("614BE0 adds one at the frame it gives to an AI, 614DD0 clears the current frame's entry")]
    public fixed byte SearchCounts[100];

    /// <summary>Entry of SearchCounts that stands for this frame</summary>
    [FieldOffset(0x8C)]
    [Source("614DD0 clears that entry of SearchCounts and goes on to the next each frame, back to 0 after 99; 614BE0 counts from it")]
    public int CurrentFrame;

    /// <summary>Most target searches that are planned for one frame; default 3</summary>
    [FieldOffset(0x90)]
    [Source("614BE0 takes the next frame once the count of one has reached it; constructor 6142B0 sets 3")]
    public byte MaxSearchesPerFrame;

    /// <summary>Searches are planned at the wanted time without a limit per frame</summary>
    [FieldOffset(0x91)]
    [Source("debug menu text \"Disable System\"; 614BE0 skips looking for a free frame when it is set")]
    public bool DisableSpreading;

    /// <summary>Allocator of ExtraTargetsBegin</summary>
    [FieldOffset(0x98)]
    [Source("614520 frees the list of extra targets through it")]
    public nint ExtraTargetsAllocator;

    /// <summary>Handles of characters from other maps that can be targets too, 4 bytes each</summary>
    [FieldOffset(0xA0)]
    [Source("614810 adds a handle for EMEVD 2004[67] and 614AF0 takes it out; 614DD0 also puts these characters in the list of targets")]
    public nint ExtraTargetsBegin;

    /// <summary>End of the handles from ExtraTargetsBegin</summary>
    [FieldOffset(0xA8)]
    [Source("614AF0 moves it back by 4 when it takes a handle out")]
    public nint ExtraTargetsEnd;

    /// <summary>End of the memory of ExtraTargetsBegin</summary>
    [FieldOffset(0xB0)]
    [Source("615D30 compares ExtraTargetsEnd with it before it adds")]
    public nint ExtraTargetsCapacityEnd;

    /// <summary>Page of the target list shown in the debug menu</summary>
    [FieldOffset(0xB8)]
    [Source("the debug menu 6153A0 shows 10 targets from this page on")]
    public int DebugPage;
}
