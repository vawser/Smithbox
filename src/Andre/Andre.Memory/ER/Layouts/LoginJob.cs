using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::LoginJob</summary>
[GameClass("CS::LoginJob", Vtable = 0x2B41018, Size = 0xA8)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xA8)]
public unsafe struct LoginJob
{
    [FieldOffset(0x0)] public ServerRequestJob Base;
}
