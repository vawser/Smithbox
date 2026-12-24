using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::CSLoadBalancerImp</summary>
[GameClass("CS::CSLoadBalancerImp", Vtable = 0x2BDF5E0, Size = 0x148)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x148)]
public unsafe struct CSLoadBalancerImp
{
    [FieldOffset(0x0)] public nint Vtable;
    [FieldOffset(0x34)] public uint Unk_34;
}
