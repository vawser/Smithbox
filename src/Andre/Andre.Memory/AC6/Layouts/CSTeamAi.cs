using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>CS::CSTeamAi. A team of enemies that shares out who attacks and who supports.</summary>
[GameClass("CS::CSTeamAi", Vtable = 0x37B1438, Size = 0x78)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x78)]
public unsafe struct CSTeamAi
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0x8)]
    [Source("list allocator, constructor 6133C0")]
    public nint MembersAllocator;

    /// <summary>Head of the list of members.</summary>
    [FieldOffset(0x10)]
    [Source("615A00 and 613CF0 walk it; each entry holds the AI of a character")]
    public nint MembersHead;

    [FieldOffset(0x18)]
    [Source("613CF0 stops at 0; list size beside its head")]
    public long MemberCount;

    /// <summary>Seconds until the roles of the members are chosen again.</summary>
    [FieldOffset(0x20)]
    [Source("614E00 counts it down and restarts it with EnemyCommonParam assignRoleEvaluateInterval")]
    public float RoleEvaluateTime;

    /// <summary>Not named yet. Seen: set to a new object of 48h bytes; passed as rcx to 2921E60; passed as rcx to 611200.</summary>
    [FieldOffset(0x28)]
    public CSTeamAi_28* Unk_28;

    /// <summary>Not named yet. Seen: compared with 0; passed as rcx to 614D10; passed as rcx to 2921E60.</summary>
    [FieldOffset(0x30)]
    public ulong Unk_30;

    /// <summary>Not named yet. Seen: compared with 0; passed as rcx to 2921E60; add 8.</summary>
    [FieldOffset(0x38)]
    public ulong Unk_38;

    [FieldOffset(0x48)]
    [Source("vector allocator, constructor 6133C0")]
    public nint CandidatesAllocator;

    /// <summary>Members that can get a role.</summary>
    [FieldOffset(0x50)]
    [Source("inferred: 615A00 empties the array and refills it from the members that pass its checks")]
    public nint CandidatesBegin;

    [FieldOffset(0x58)]
    [Source("vector end")]
    public nint CandidatesEnd;

    [FieldOffset(0x60)]
    [Source("vector end of the allocated memory")]
    public nint CandidatesCapacityEnd;
}
