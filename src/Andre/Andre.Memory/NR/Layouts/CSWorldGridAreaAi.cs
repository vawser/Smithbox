using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::CSWorldGridAreaAi. AI data of a map area made of tiles, which come and go</summary>
[GameClass("CS::CSWorldGridAreaAi", Vtable = 0x2C072B8, Size = 0x40)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x40)]
public unsafe struct CSWorldGridAreaAi
{
    [FieldOffset(0x0)]
    public CSWorldAreaAiBase Base;

    /// <summary>Allocator of Blocks</summary>
    [FieldOffset(0x20)]
    [Source("destructor 338DC0 frees Blocks through the map that starts here")]
    public nint BlocksAllocator;

    /// <summary>Head node of the map from map ID to the AI data of the block</summary>
    [FieldOffset(0x28)]
    [Source("338FC0 looks the map ID up in it; 338E20 walks it")]
    public nint Blocks;

    /// <summary>Team AI of the area</summary>
    [FieldOffset(0x38)]
    [Source("339530 makes it with 308100 when the area is loaded")]
    public CSTeamAi* TeamAi;
}
