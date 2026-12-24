using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::CSGxLoadBalancerHelperImp</summary>
[GameClass("CS::CSGxLoadBalancerHelperImp", Vtable = 0x2BDF280, Size = 0x20)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x20)]
public unsafe struct CSGxLoadBalancerHelperImp
{
    [FieldOffset(0x0)] public nint Vtable;
    [FieldOffset(0x8)] public byte Unk_8;
    [FieldOffset(0xC)] public uint Unk_C;
    [FieldOffset(0x14)] public uint Unk_14;
    [FieldOffset(0x18)] public uint Unk_18;
    [FieldOffset(0x1C)] public byte Unk_1C;
    [FieldOffset(0x1D)] public byte Unk_1D;
    [FieldOffset(0x1E)] public byte Unk_1E;
}
