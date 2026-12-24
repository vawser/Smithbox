using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::CSGxLoadBalancerHelperImp. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("CS::CSGxLoadBalancerHelperImp", Vtable = 0x2CC51F0)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x13)]
public unsafe struct CSGxLoadBalancerHelperImp
{
    [FieldOffset(0x0)] public nint Vtable;
    [FieldOffset(0x10)] public ushort Unk_10;
    [FieldOffset(0x12)] public byte Unk_12;
}
