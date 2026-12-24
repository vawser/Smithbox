using System.Runtime.InteropServices;

namespace Andre.Memory.DS3;

/// <summary>NS_SPRJ::CSLoadBalancerImp</summary>
[GameClass("NS_SPRJ::CSLoadBalancerImp", Vtable = 0x29A17D8, Size = 0x68)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x68)]
public unsafe struct CSLoadBalancerImp
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0x28)]
    public byte Unk_28;

    [FieldOffset(0x2C)]
    public uint Unk_2C;

    [FieldOffset(0x58)]
    public ulong Unk_58;

    [FieldOffset(0x64)]
    public byte Unk_64;
}
