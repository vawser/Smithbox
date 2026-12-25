using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>CS::CSWorldMissionAreaAi. Its size isn't known: the struct ends at the last field found. AI of the enemies of a mission's map.</summary>
[GameClass("CS::CSWorldMissionAreaAi", Vtable = 0x37BE0D8)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x48)]
public unsafe struct CSWorldMissionAreaAi
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>Not named yet. Seen: compared with 1; set to 2.</summary>
    [FieldOffset(0x14)]
    public uint Unk_14;

    [FieldOffset(0x20)]
    [Source("map allocator, constructor 66A590")]
    public nint GroupsAllocator;

    /// <summary>Head of the map of the AI groups of the area.</summary>
    [FieldOffset(0x28)]
    [Source("66AB50 looks an AI group up by its number, 66ABA0 updates all")]
    public nint GroupsHead;

    [FieldOffset(0x30)]
    [Source("map size beside its head")]
    public long GroupCount;

    /// <summary>Team that shares out roles among the enemies.</summary>
    [FieldOffset(0x38)]
    [Source("66AE80 makes a CSTeamAi, 66AA00 hands it out")]
    public CSTeamAi* Team;

    /// <summary>Not named yet. Seen: returned by 66AA40 virtual CS::CSWorldMissionAreaAi[98].</summary>
    [FieldOffset(0x40)]
    public ulong Unk_40;
}
