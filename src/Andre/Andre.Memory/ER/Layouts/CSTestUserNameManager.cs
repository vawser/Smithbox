using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::CSTestUserNameManagerImp. Keeps the user name for signing in to a test server</summary>
[GameClass("CS::CSTestUserNameManagerImp", Size = 0x82)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x82)]
public unsafe struct CSTestUserNameManager
{
    /// <summary>Name in use, with its end mark; empty for none</summary>
    [FieldOffset(0x0)]
    [Source("CBD110 returns it, after filling it from DefaultUserName while it is empty")]
    public fixed byte UserName[65];

    /// <summary>Name used when no other was given</summary>
    [FieldOffset(0x41)]
    [Source("CBD160 makes it from a number; CBD110 copies it to UserName while that is empty")]
    public fixed byte DefaultUserName[65];
}
