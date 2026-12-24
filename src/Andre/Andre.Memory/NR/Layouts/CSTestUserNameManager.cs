using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::CSTestUserNameManagerImp. Keeps the user name for signing in to a test server</summary>
[GameClass("CS::CSTestUserNameManagerImp", Size = 0x82)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x82)]
public unsafe struct CSTestUserNameManager
{
    /// <summary>Name in use, with its end mark; empty for none</summary>
    [FieldOffset(0x0)]
    [Source("E01440 stores a name; E01370 returns it for the sign-in DEC110")]
    public fixed byte UserName[65];

    /// <summary>Name used when no other was given</summary>
    [FieldOffset(0x41)]
    [Source("E013C0 makes it from a number; E01370 copies it to UserName while that is empty")]
    public fixed byte DefaultUserName[65];
}
