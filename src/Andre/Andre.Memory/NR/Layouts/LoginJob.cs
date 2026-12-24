using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::LoginJob. Logs the player in to the game server</summary>
[GameClass("CS::LoginJob", Vtable = 0x2C74B90, Size = 0x98)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x98)]
public unsafe struct LoginJob
{
    [FieldOffset(0x0)]
    public ServerRequestJob Base;

    /// <summary>Address of the login state the job updates.</summary>
    [FieldOffset(0x80)]
    [Source("AFAAF0 passes the address of CSServerInterfaceImpl+8; B1BF30 writes 0 at the start, B1B9E0 1 and B1BED0 3")]
    public nint LoginStatePointer;

    /// <summary>Where the job stores the login error.</summary>
    [FieldOffset(0x88)]
    [Source("AFAAF0 passes the address of CSServerInterfaceImpl+234; B1B9E0 writes 0 to it, the failure path of B1BED0 the code of the error")]
    public nint LoginErrorPointer;

    /// <summary>The running login request.</summary>
    [FieldOffset(0x90)]
    [Source("20453D0 sets it up in the constructor, the login call in B1BF30 fills it")]
    public nint Request;
}
