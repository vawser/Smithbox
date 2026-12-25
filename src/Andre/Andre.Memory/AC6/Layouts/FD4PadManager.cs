using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>FD4::FD4PadManager. Holds the pads of the game, the devices they read and their key assignments</summary>
[GameClass("FD4::FD4PadManager", Size = 0x160)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x160)]
public unsafe struct FD4PadManager
{
    /// <summary>Allocator of the manager</summary>
    [FieldOffset(0x0)]
    [Source("constructor 3233000 copies it from the seed; 3231F20 allocates the device set with it")]
    public nint Allocator;

    /// <summary>Not named yet. Seen: passed as r8 to 322EFA0; passed as rdx to 2993F50.</summary>
    [FieldOffset(0x8)]
    public ulong Unk_8;

    /// <summary>Not named yet. Seen: passed as r8 to 3233950.</summary>
    [FieldOffset(0x10)]
    public byte Unk_10;

    /// <summary>The input devices of the player</summary>
    [FieldOffset(0x18)]
    [Source("3231F20 makes it (398h bytes); the update 3232C70 first passes the frame time to it")]
    public nint Devices;

    /// <summary>Pointer to the map of the pads by kind; a node holds the pad at 28</summary>
    [FieldOffset(0x20)]
    [Source("the update 3232C70 goes through the map and updates every pad; 448A10 looks a pad up in it")]
    public nint Pads;

    /// <summary>Pointer to the map of the key assignments by kind; a node holds the assignment at 28</summary>
    [FieldOffset(0x28)]
    [Source("449220 looks the assignment up for a new pad; 3231CF0 frees all of them")]
    public nint KeyAssigns;

    /// <summary>Decides by priority which pad gets the input when several want it</summary>
    [FieldOffset(0x48)]
    [Source("3231F20 makes it from an FD4PriorityModeratorSeed; 448A10 registers a new pad with 3230AC0")]
    public nint PriorityModerator;

    /// <summary>Not named yet. Seen: is an index into a table; is an index into a table at FD4::FD4PadManager+80; inc.</summary>
    [FieldOffset(0xC8)]
    public ulong Unk_C8;

    /// <summary>True to update only the devices and none of the pads</summary>
    [FieldOffset(0xD0)]
    [Source("the update 3232C70 ends after the devices when it is set; constructor 3233000 clears it")]
    public bool IsPadUpdateStopped;

    /// <summary>Request to ignore all input in the next update</summary>
    [FieldOffset(0x158)]
    [Source("the pad step 1707510 sets it while the game window is not active; 3232C70 moves it to IsInputOff and clears it")]
    public bool IsInputOffRequested;

    /// <summary>True while no pad returns any input</summary>
    [FieldOffset(0x159)]
    [Source("3232C70 takes it from IsInputOffRequested; 322E6C0, 322E850 and 322E950 return no input while it is set")]
    public bool IsInputOff;
}
