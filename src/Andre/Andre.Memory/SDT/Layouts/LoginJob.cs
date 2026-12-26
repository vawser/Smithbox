using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>NS_SPRJ::LoginJob. Logs the player in to the game server.</summary>
[GameClass("NS_SPRJ::LoginJob", Vtable = 0x2B35740, Size = 0xA0)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xA0)]
public unsafe struct LoginJob
{
    [FieldOffset(0x0)]
    public ServerRequestJob Base;

    /// <summary>Where the job writes the result, LoginState of the server interface.</summary>
    [FieldOffset(0x90)]
    [Source("E97070 stores it, E97B60 writes 1 and E97B80 writes 3 through it")]
    public nint LoginStatePointer;
}
