using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>NS_SPRJ::LogoutJob. Logs the player out of the game server.</summary>
[GameClass("NS_SPRJ::LogoutJob", Vtable = 0x2B359B0, Size = 0x90)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x90)]
public unsafe struct LogoutJob
{
    [FieldOffset(0x0)]
    public ServerRequestJob Base;

    /// <summary>Where the job writes the result, LoginState of the server interface.</summary>
    [FieldOffset(0x88)]
    [Source("constructor E983F0 stores it, E984E0 writes 3 through it")]
    public nint LoginStatePointer;
}
