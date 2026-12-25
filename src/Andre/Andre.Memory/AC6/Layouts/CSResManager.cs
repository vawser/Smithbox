using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>CS::CSResManagerImp</summary>
[GameClass("CS::CSResManagerImp", Vtable = 0x3AE4460, Size = 0x158)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x158)]
public unsafe struct CSResManager
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0x8)]
    public FD4ResCap FD4ResCap;

    [FieldOffset(0xB0)]
    public FD4ResCap FD4ResCap_B0;
}
