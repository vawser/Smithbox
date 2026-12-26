using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>NS_SPRJ::CSPauseIns_DebugBool</summary>
[GameClass("NS_SPRJ::CSPauseIns_DebugBool", Vtable = 0x2BBEC68, Size = 0x20)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x20)]
public unsafe struct CSPauseIns_DebugBool
{
    [FieldOffset(0x0)]
    public CSPauseInsBase Base;

    /// <summary>Address of the switch that decides about the pause</summary>
    [FieldOffset(0x18)]
    [Source("1173A00 stores the address of a test switch of the manager; 1173740 returns what is there")]
    public nint Switch;
}
