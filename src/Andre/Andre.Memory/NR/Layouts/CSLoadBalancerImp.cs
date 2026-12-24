using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::CSLoadBalancerImp. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("CS::CSLoadBalancerImp", Vtable = 0x2CC5440)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x74)]
public unsafe struct CSLoadBalancerImp
{
    [FieldOffset(0x0)] public nint Vtable;
    [FieldOffset(0xC)] public float Unk_C;
    [FieldOffset(0x30)] public byte Unk_30;
    [FieldOffset(0x34)] public uint Unk_34;
    [FieldOffset(0x38)] public uint Unk_38;
    [FieldOffset(0x48)] public uint Unk_48;
    [FieldOffset(0x58)] public float Unk_58;
    [FieldOffset(0x60)] public uint Unk_60;
    [FieldOffset(0x70)] public float Unk_70;
}
