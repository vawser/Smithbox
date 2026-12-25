using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>CS::LoginJob. Logs in to the game server.</summary>
[GameClass("CS::LoginJob", Vtable = 0x3A13DB8, Size = 0xB8)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xB8)]
public unsafe struct LoginJob
{
    [FieldOffset(0x0)]
    public ServerRequestJob Base;

    /// <summary>Where the job stores the login state.</summary>
    [FieldOffset(0x98)]
    [Source("116E440 passes the address of CSServerInterface.LoginState, 11730F0 writes through it")]
    public nint LoginStatePointer;

    /// <summary>The running login request.</summary>
    [FieldOffset(0xA0)]
    [Source("constructor 1172050 creates it, 11730F0 waits for it")]
    public nint Request;

    /// <summary>Not named yet. Seen: compared with 0; passed as rdx to virtual 30 of CS::CSFileImp; set to 0.</summary>
    [FieldOffset(0xA8)]
    public ulong Unk_A8;

    /// <summary>Not named yet. Seen: compared with 0; passed as rdx to virtual 30 of CS::CSFileImp; set to 0.</summary>
    [FieldOffset(0xB0)]
    public ulong Unk_B0;
}
