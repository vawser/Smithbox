using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::CSNetworkUserManagerImp</summary>
[GameClass("CS::CSNetworkUserManagerImp", Vtable = 0x2CA1C60, Size = 0x130)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x130)]
public unsafe struct CSNetworkUserManager
{
    [FieldOffset(0x0)] public nint Vtable;
    [FieldOffset(0x70)] public uint Unk_70;
    [FieldOffset(0x90)] public ulong Unk_90;
    [FieldOffset(0xC0)] public ulong Unk_C0;
    [FieldOffset(0xC8)] public ulong Unk_C8;
    [FieldOffset(0xD8)] public ulong Unk_D8;
    [FieldOffset(0xE0)] public ulong Unk_E0;
    [FieldOffset(0xE8)] public uint Unk_E8;
    [FieldOffset(0x108)] public ulong Unk_108;
    [FieldOffset(0x110)] public ulong Unk_110;
    [FieldOffset(0x118)] public ulong Unk_118;
}
