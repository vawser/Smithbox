using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>CSAiAreaTeamManager. Its size isn't known: the struct ends at the last field found. Updates the area teams, groups of enemies made for areas on the map.</summary>
[GameClass("CSAiAreaTeamManager")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x24)]
public unsafe struct CSAiAreaTeamManager
{
    [FieldOffset(0x0)]
    [Source("vector allocator; 50B710 hands it out")]
    public nint Allocator;

    /// <summary>Array of pointers to the area teams.</summary>
    [FieldOffset(0x8)]
    [Source("50AC00 adds the teams of a map block when it becomes active, 50AAD0 walks them")]
    public nint TeamsBegin;

    [FieldOffset(0x10)]
    [Source("vector end")]
    public nint TeamsEnd;

    [FieldOffset(0x18)]
    [Source("50AC00 grows the vector when TeamsEnd reaches it")]
    public nint TeamsCapacityEnd;

    /// <summary>Which area team is updated next.</summary>
    [FieldOffset(0x20)]
    [Source("50AF60 updates one team each frame and then adds 1")]
    public int UpdateIndex;
}
