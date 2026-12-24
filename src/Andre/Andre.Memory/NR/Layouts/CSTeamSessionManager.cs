using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::CSTeamSessionManagerImp. Its size isn't known: the struct ends at the last field found. The session of a party.</summary>
[GameClass("CS::CSTeamSessionManagerImp")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xE0)]
public unsafe struct CSTeamSessionManager
{
    /// <summary>Session in the network library, 0 for none.</summary>
    [FieldOffset(0x0)]
    [Source("DFE740 stores the session a finished create or join request returned; E00440 deletes it and sets 0")]
    public int SessionId;

    /// <summary>Running request to create the session, 0 for none.</summary>
    [FieldOffset(0x4)]
    [Source("DFD0C0 starts creating a session and stores the request; DFE740 waits for it")]
    public int CreateRequestId;

    /// <summary>Running request to join a session, 0 for none.</summary>
    [FieldOffset(0x8)]
    [Source("E00E20 starts joining a session and stores the request; DFE740 waits for it")]
    public int JoinRequestId;

    /// <summary>Running request to leave the session, 0 for none.</summary>
    [FieldOffset(0xC)]
    [Source("DFD940 starts leaving and stores the request; DFE740 waits for it")]
    public int LeaveRequestId;

    [FieldOffset(0x10)]
    public ulong Unk_10;

    [FieldOffset(0x18)]
    public ulong Unk_18;

    [FieldOffset(0x20)]
    public ulong Unk_20;

    /// <summary>Members of the session, 240 bytes each.</summary>
    [FieldOffset(0x30)]
    [Source("DFFDB0 adds a member of F0h bytes and looks for one by the ID at 10h")]
    public nint MembersBegin;

    /// <summary>End of the members in MembersBegin.</summary>
    [FieldOffset(0x38)]
    [Source("DFFDB0 adds a member at this place; E00440 removes all")]
    public nint MembersEnd;

    [FieldOffset(0x40)]
    [Source("DFFDB0 grows the list when MembersEnd reaches it")]
    public nint MembersCapacityEnd;

    [FieldOffset(0x48)]
    public ulong Unk_48;

    [FieldOffset(0x50)]
    public ulong Unk_50;

    [FieldOffset(0x58)]
    public ulong Unk_58;

    /// <summary>Platform ID of the player who owns the session, 0 for none.</summary>
    [FieldOffset(0x68)]
    [Source("E00850 stores the ID of the owner of the session and marks the member who has it; DFE740 compares it with the current owner")]
    public ulong OwnerId;

    /// <summary>0 no session, 1 creating, 2 creating failed to start, 3 created, 4 joining, 5 joined and waiting for the data of the members, 7 at least two members and all of them ready, 8 leaving.</summary>
    [FieldOffset(0x70)]
    [Source("DFD0C0, E00E20, DFE740, DFF900 and DFD940 set it when they start a step")]
    public byte Phase;

    [FieldOffset(0x71)]
    public byte Unk_71;

    /// <summary>Seconds left to receive the data of the other members after joining.</summary>
    [FieldOffset(0x78)]
    [Source("vtable of an embedded FD4::FD4Time, whose own fields aren't traced")]
    public nint JoinTimeout;

    /// <summary>Seconds to wait before a new session is joined.</summary>
    [FieldOffset(0x88)]
    [Source("vtable of an embedded FD4::FD4Time, whose own fields aren't traced")]
    public nint JoinDelay;

    /// <summary>Step of joining another party: 0 none, 1 leave the old session, 2 wait until it was left, 3 wait for JoinDelay, 4 join.</summary>
    [FieldOffset(0x9C)]
    [Source("E00E20 switches on it")]
    public byte JoinStep;

    /// <summary>Reason for leaving; 7 is also the value while nobody is leaving and the reason when the owner of the session changed.</summary>
    [FieldOffset(0x9D)]
    [Source("DFD940 stores it; DFE740 hands it to E00440 when the session was left, then sets 7 again")]
    public byte LeaveReason;

    /// <summary>Error code of the network library from the last failed request.</summary>
    [FieldOffset(0xA0)]
    [Source("DFE740 stores the result of a failed create or join request")]
    public ulong LastError;

    /// <summary>Result code of the last invitation; an error stops the joining.</summary>
    [FieldOffset(0xA8)]
    [Source("DFD9F0 stores it with an invitation, E00E20 joins only when its upper half is 0")]
    public ulong InvitationResult;

    /// <summary>Runs every frame while there is a session.</summary>
    [FieldOffset(0xB0)]
    [Source("DFE740 registers it when a session exists, E00440 removes it")]
    public CSEzVoidTask_CSEzTask UpdateTask;

    [FieldOffset(0xDE)]
    public byte Unk_DE;

    [FieldOffset(0xDF)]
    public byte Unk_DF;
}
