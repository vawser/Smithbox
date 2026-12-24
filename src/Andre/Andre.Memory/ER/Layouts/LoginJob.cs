using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::LoginJob. Logs in to the game server.</summary>
[GameClass("CS::LoginJob", Vtable = 0x2B41018, Size = 0xA8)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xA8)]
public unsafe struct LoginJob
{
    [FieldOffset(0x0)]
    public ServerRequestJob Base;

    /// <summary>Where the job stores the login state.</summary>
    [FieldOffset(0x90)]
    [Source("writes 1 or 3 to CSServerInterfaceImpl.LoginState")]
    public nint LoginStatePointer;

    /// <summary>Where the job stores the login error.</summary>
    [FieldOffset(0x98)]
    [Source("writes to CSServerInterfaceImpl.LoginError")]
    public nint LoginErrorPointer;

    /// <summary>The running login request.</summary>
    [FieldOffset(0xA0)]
    [Source("1DE1B90 clears it, the login call fills it")]
    public nint Request;
}
