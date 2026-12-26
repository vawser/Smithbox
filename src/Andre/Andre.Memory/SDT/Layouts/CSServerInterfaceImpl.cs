using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>NS_SPRJ::CSServerInterfaceImpl. Its size isn't known: the struct ends at the last field found. Connection to the game server: login, the jobs that talk to it and the play log</summary>
[GameClass("NS_SPRJ::CSServerInterfaceImpl")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x90)]
public unsafe struct CSServerInterfaceImpl
{
    /// <summary>Client of the game server.</summary>
    [FieldOffset(0x0)]
    [Source("update E95280 runs it, requests get it through E94EC0")]
    public nint ServerClient;

    /// <summary>0 while the login runs, 1 logged in, 3 not logged in, also after a failed login.</summary>
    [FieldOffset(0x8)]
    [Source("LoginJob E97BB0 sets 0 at its start, E97B60 sets 1, E97B80 and LogoutJob E984E0 set 3")]
    public int LoginState;

    [FieldOffset(0x10)]
    public ulong Unk_10;

    /// <summary>Reports the player's status to the server from time to time.</summary>
    [FieldOffset(0x18)]
    [Source("update E95280 runs it (E98F70), E95840 copies the player's place out of it for other requests")]
    public nint PlayerStatusSender;

    /// <summary>Login or logout that runs now, or null.</summary>
    [FieldOffset(0x28)]
    [Source("E95040 starts the logout job here, E94FA0 answers \"not logged in\" while it isn't null, update E95280 runs it")]
    public nint LoginJob;

    /// <summary>vtable of an embedded Asterids::ASAllocator, whose own fields aren't traced</summary>
    [FieldOffset(0x30)]
    public nint ASAllocator;

    /// <summary>The game logs in to the server.</summary>
    [FieldOffset(0x54)]
    [Source("TitleFlowStep STEP_Init AFD7C0 writes it, LoginJob E97BB0 tests it")]
    public bool IsLoginEnabled;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 68; address passed as rcx to 123360.</summary>
    [FieldOffset(0x58)]
    public ulong Unk_58;

    /// <summary>Not named yet. Seen: set to 0.</summary>
    [FieldOffset(0x60)]
    public ulong Unk_60;

    /// <summary>Not named yet. Seen: passed as rdx to 123360; set to 0.</summary>
    [FieldOffset(0x70)]
    public ulong Unk_70;

    /// <summary>Not named yet. Seen: compared with 8; set to 7.</summary>
    [FieldOffset(0x78)]
    public ulong Unk_78;

    /// <summary>Not named yet. Seen: copied to NS_SPRJ::CSServerInterfaceImpl+50.</summary>
    [FieldOffset(0x8C)]
    public uint Unk_8C;
}
