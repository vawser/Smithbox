using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>CS::CSWorldObjActManImpl. Holds the object acts (assets the player can use, such as doors) of every loaded map block</summary>
[GameClass("CS::CSWorldObjActManImpl", Vtable = 0x388C838, Size = 0x4770)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x4770)]
public unsafe struct WorldObjActMan
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>The loaded maps' area and block information.</summary>
    [FieldOffset(0x10)]
    [Source("constructor ACF2F0 stores its argument and takes the area and block counts from it")]
    public WorldInfo* WorldRes;

    /// <summary>Number of map areas.</summary>
    [FieldOffset(0x18)]
    [Source("ACF2F0 stores it with the array after it")]
    public int AreaCount;

    /// <summary>Array of map areas.</summary>
    [FieldOffset(0x20)]
    [Source("ACF2F0 makes one entry for each map area")]
    public nint Areas;

    /// <summary>Number of map blocks.</summary>
    [FieldOffset(0x28)]
    [Source("ACF2F0 stores it with the array after it")]
    public int BlockCount;

    /// <summary>Array of map blocks.</summary>
    [FieldOffset(0x30)]
    [Source("ACF2F0 makes entries of 0xB8 bytes")]
    public nint Blocks;

    /// <summary>Number of map areas made of tiles.</summary>
    [FieldOffset(0x38)]
    [Source("ACF2F0 stores it with the array after it")]
    public int GridAreaCount;

    /// <summary>Array of map areas made of tiles, which come and go.</summary>
    [FieldOffset(0x40)]
    [Source("ACF2F0 makes entries of 0x98 bytes")]
    public nint GridAreas;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 0; passed as rcx to 2921E60.</summary>
    [FieldOffset(0x48)]
    public ulong Unk_48;

    /// <summary>First of the pointers to the areas of both kinds; the others follow it.</summary>
    [FieldOffset(0x4580)]
    [Source("first of the pointers that ACFFC0 walks, AllAreaCount of them")]
    public nint AllAreas;

    /// <summary>Number of areas of both kinds.</summary>
    [FieldOffset(0x46D0)]
    [Source("ACFFC0 ends its loop with it")]
    public int AllAreaCount;

    /// <summary>Linked list of object act states to apply after a delay.</summary>
    [FieldOffset(0x4738)]
    [Source("AD18A0 counts down a time in each entry of the list (+8 time, +10 map ID, +14 state, +16 object act index) and then sets the state if the act differs")]
    public nint PendingSyncList;

    /// <summary>vtable of an embedded FD4::FD4Time, whose own fields aren't traced</summary>
    [FieldOffset(0x4740)]
    public nint FD4Time;

    /// <summary>Seconds between checks for object act states from other players; 0 checks every frame.</summary>
    [FieldOffset(0x4748)]
    [Source("AD1380 sets ReceiveTimer back to it, constructor ACF2F0 sets 0")]
    public float ReceiveInterval;

    /// <summary>vtable of an embedded FD4::FD4Time, whose own fields aren't traced</summary>
    [FieldOffset(0x4750)]
    public nint FD4Time_4750;

    /// <summary>Seconds until the next check.</summary>
    [FieldOffset(0x4758)]
    [Source("AD1380 subtracts the frame time and checks when it reaches 0")]
    public float ReceiveTimer;

    /// <summary>Not named yet. Seen: compared with 0; set to 0.</summary>
    [FieldOffset(0x4760)]
    public byte Unk_4760;
}
