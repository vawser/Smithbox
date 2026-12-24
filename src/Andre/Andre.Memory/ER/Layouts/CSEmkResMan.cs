using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::CSEmkResManImp</summary>
[GameClass("CS::CSEmkResManImp", Vtable = 0x2BA7AE8, Size = 0x500)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x500)]
public unsafe struct CSEmkResMan
{
    [FieldOffset(0x0)] public nint Vtable;
    [FieldOffset(0x4B8)] public ulong Unk_4B8;
    [FieldOffset(0x4C0)] public ulong Unk_4C0;
    [FieldOffset(0x4D0)] public ulong Unk_4D0;
    [FieldOffset(0x4D8)] public ulong Unk_4D8;
    [FieldOffset(0x4E8)] public ulong Unk_4E8;
    [FieldOffset(0x4F0)] public ulong Unk_4F0;
}
