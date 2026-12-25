using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>CS::CSTestUserNameManager. Keeps the user name for signing in to a test server</summary>
[GameClass("CS::CSTestUserNameManager", Size = 0x82)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x82)]
public unsafe struct CSTestUserNameManager
{
    /// <summary>Name in use, with its end mark; empty for none</summary>
    [FieldOffset(0x0)]
    [Source("1506C20 fills it from DefaultUserName if its first letter is 0, which 11833B0 tests")]
    public fixed byte UserName[65];

    /// <summary>Name used when no other was given</summary>
    [FieldOffset(0x41)]
    [Source("1506C20 copies it to UserName when that is empty")]
    public fixed byte DefaultUserName[65];
}
