using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::CSEmkResManImp. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("CS::CSEmkResManImp", Vtable = 0x2CA6760)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x4F8)]
public unsafe struct CSEmkResMan
{
    [FieldOffset(0x0)] public nint Vtable;
    [FieldOffset(0x490)] public ulong Unk_490;
    [FieldOffset(0x498)] public ulong Unk_498;
    [FieldOffset(0x4A0)] public ulong Unk_4A0;
    [FieldOffset(0x4A8)] public ulong Unk_4A8;
    [FieldOffset(0x4B0)] public ulong Unk_4B0;
    [FieldOffset(0x4C0)] public ulong Unk_4C0;
    [FieldOffset(0x4D8)] public ulong Unk_4D8;
    [FieldOffset(0x4F0)] public ulong Unk_4F0;
}
