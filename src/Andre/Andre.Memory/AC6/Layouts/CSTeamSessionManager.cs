using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>CSTeamSessionManager. Its size isn't known: the struct ends at the last field found. Online session of a custom arena room or team, apart from the match's own session</summary>
[GameClass("CSTeamSessionManager")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xB0)]
public unsafe struct CSTeamSessionManager
{
    /// <summary>Platform library's handle of the session, 0 for none.</summary>
    [FieldOffset(0x0)]
    [Source("1502980 refuses while it isn't 0; every call to the platform library passes it, clean-up 1505920 sets 0")]
    public int SessionHandle;

    /// <summary>Handle of the running "create session" request, 0 for none.</summary>
    [FieldOffset(0x4)]
    [Source("1502140 stores the platform request")]
    public int CreateRequest;

    /// <summary>Handle of the running "join session" request, 0 for none.</summary>
    [FieldOffset(0x8)]
    [Source("1502980 and 1502A70 store the platform request")]
    public int JoinRequest;

    /// <summary>Handle of the running "leave session" request, 0 for none.</summary>
    [FieldOffset(0xC)]
    [Source("1502C30 stores the platform request")]
    public int LeaveRequest;

    /// <summary>Object with the key for the ciphers of the session.</summary>
    [FieldOffset(0x10)]
    [Source("1505FE0 makes both ciphers with it")]
    public nint CipherKey;

    /// <summary>First of the two ciphers of the session's messages.</summary>
    [FieldOffset(0x18)]
    [Source("1505FE0 makes it when it is null, 15046B0 hands it to the session settings")]
    public nint FirstCipher;

    /// <summary>Second of the two ciphers of the session's messages.</summary>
    [FieldOffset(0x20)]
    [Source("1505FE0 makes it when it is null, 15046B0 hands it to the session settings")]
    public nint SecondCipher;

    [FieldOffset(0x28)]
    [Source("first member of the vector at 30")]
    public nint MembersAllocator;

    /// <summary>Members of the room including the own player, F8h bytes each.</summary>
    [FieldOffset(0x30)]
    [Source("clean-up 1505920 and the room 1140460 go through it; the team of a member is the byte at EC, 0 and 1 for the two teams")]
    public nint MembersBegin;

    /// <summary>End of the members at MembersBegin.</summary>
    [FieldOffset(0x38)]
    [Source("end of the same vector")]
    public nint MembersEnd;

    /// <summary>End of the memory made for members.</summary>
    [FieldOffset(0x40)]
    [Source("vector end of storage")]
    public nint MembersCapacityEnd;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 68.</summary>
    [FieldOffset(0x48)]
    public ulong Unk_48;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt32); used in sub with CSTeamSessionManager+58; tested for 0.</summary>
    [FieldOffset(0x50)]
    public ulong Unk_50;

    /// <summary>Not named yet. Seen: compared with CSTeamSessionManager+50; sub CSTeamSessionManager+50; set to 0.</summary>
    [FieldOffset(0x58)]
    public ulong Unk_58;

    /// <summary>1 creating, 2 creating failed, 3 hosting, 4 joining, 5 joining failed, 6 in someone else's session, 7 leaving; 0 none.</summary>
    [FieldOffset(0x70)]
    [Source("1502140 sets 1 or 2, 1504EC0 sets 3, 1502980 and 1502A70 set 4, 1502A70 sets 5, 1503A20 sets 6, 1502C30 sets 7, clean-up 1505920 sets 0")]
    public byte SessionState;

    /// <summary>Not named yet. Seen: returned by 15028E0; asked for through 15028E0 by 113E320; tested for 0.</summary>
    [FieldOffset(0x71)]
    public byte Unk_71;

    /// <summary>True after the session was closed, until the next one starts.</summary>
    [FieldOffset(0x72)]
    [Source("clean-up 1505920 sets it, 1504EC0 and 1503A20 clear it with a new session, the room code 113CE60 tests it")]
    public bool HasSessionEnded;

    /// <summary>Not named yet. Seen: compared with 0.</summary>
    [FieldOffset(0x73)]
    public byte Unk_73;

    /// <summary>Not named yet. Seen: compared with argument rdx; set through 1503630 to 0, by 14F03A0; set through 1503630 to 1, by 113C3B0.</summary>
    [FieldOffset(0x74)]
    public byte Unk_74;

    /// <summary>Not named yet. Seen: returned by 1502600; passed as xmm0 to D5B260; passed as r8 to 115DCD0.</summary>
    [FieldOffset(0x78)]
    public uint Unk_78;

    /// <summary>Code of the platform library for the last try to join; 0 for none.</summary>
    [FieldOffset(0x7C)]
    [Source("1503A20 stores the result of the finished join request, 1156260 and 1157B30 compare it with 81040004, AF62B0 clears it")]
    public int JoinResult;

    /// <summary>Not named yet. Seen: compared with 2; compared with 1; set to 0.</summary>
    [FieldOffset(0x80)]
    public byte Unk_80;

    [FieldOffset(0x88)]
    public CSEzVoidTask_CSEzTask EzVoidTask_CSEzTask;
}
