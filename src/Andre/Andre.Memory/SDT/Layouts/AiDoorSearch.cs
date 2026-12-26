using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>What NS_SPRJ::SprjAiThink points to at 0xAC48. It has no vtable, so the game doesn't tell its name. Checks whether the character is at a door. NpcThinkParam enableNaviFlg_Door turns it on.</summary>
[GameClass("NS_SPRJ::SprjAiThink+AC48", Size = 0x20)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x20)]
public unsafe struct AiDoorSearch
{
    [FieldOffset(0x0)]
    [Source("constructor 5B2070")]
    public CSAiThink* AiThink;

    /// <summary>Points to the param row ID, with the row 8 bytes after it.</summary>
    [FieldOffset(0x8)]
    [Source("constructor 5B2070 stores the address of SprjAiThink.NpcThinkParamId")]
    public nint NpcThinkParam;

    /// <summary>The character stands on a navmesh face of a door.</summary>
    [FieldOffset(0x10)]
    [Source("5B4E90 sets it when the navmesh face under the character has one of the attributes 18000h; 60C460 raises interrupt 26 for it, INTERUPT_FLAG_RideNode_Door in the game's scripts")]
    public bool HasFoundDoor;

    /// <summary>Seconds between two searches; 0.9.</summary>
    [FieldOffset(0x18)]
    [Source("constructor 5B2070; 5B4E90 looks when SearchTimer reaches it")]
    public float SearchInterval;

    /// <summary>Seconds since the last search.</summary>
    [FieldOffset(0x1C)]
    [Source("5B4E90 counts it up")]
    public float SearchTimer;
}
