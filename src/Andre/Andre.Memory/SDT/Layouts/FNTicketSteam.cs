using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>FromNet::FNTicketSteam. Sign-in ticket of the platform for the game server</summary>
[GameClass("FromNet::FNTicketSteam", Vtable = 0x30938E8, Size = 0xE8)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xE8)]
public unsafe struct FNTicketSteam
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>List behind the map of ticket requests that wait for the platform.</summary>
    [FieldOffset(0x18)]
    [Source("constructor 22841C0 sets up a map here (2283FA0), 2284800 looks an answer up in it and takes it out")]
    public nint TicketRequestsHead;

    /// <summary>Number of ticket requests that wait.</summary>
    [FieldOffset(0x20)]
    [Source("second member of the same list, 2283FA0 sets 0")]
    public long TicketRequestCount;

    /// <summary>Not named yet. Seen: points to a table of 8-byte steps (UInt64); set to 0.</summary>
    [FieldOffset(0x28)]
    public ulong Unk_28;

    [FieldOffset(0x40)]
    public ulong Unk_40;

    /// <summary>Not named yet. Seen: address passed as rcx to 2283610; address passed as rcx to 2285770; address passed as rcx to 22856D0.</summary>
    [FieldOffset(0xA0)]
    public ulong Unk_A0;

    /// <summary>Answers of the platform that still have to be handled.</summary>
    [FieldOffset(0xC0)]
    [Source("2284D80 takes answers out of the queue until this is 0 and gives each to 2284800")]
    public long AnswerCount;

    [FieldOffset(0xC8)]
    public CCallback_FNTicketSteam_GetAuthSessionTicketResponse_t_0 CCallback_FNTicketSteam_GetAuthSessionTicketResponse_t_0;
}
