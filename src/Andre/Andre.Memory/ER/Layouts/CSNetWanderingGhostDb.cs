using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::CSNetWanderingGhostDb</summary>
[GameClass("CS::CSNetWanderingGhostDb", Vtable = 0x29D2278, Size = 0x70)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x70)]
public unsafe struct CSNetWanderingGhostDb
{
    [FieldOffset(0x0)] public nint Vtable;
    [FieldOffset(0x8)] public ulong Unk_8;
    [FieldOffset(0x10)] public ulong Unk_10;
    [FieldOffset(0x18)] public ulong Unk_18;
    [FieldOffset(0x20)] public ulong Unk_20;
    [FieldOffset(0x28)] public ulong Unk_28;
    [FieldOffset(0x50)] public ulong Unk_50;
    [FieldOffset(0x64)] public ulong Unk_64;
    [FieldOffset(0x6D)] public byte Unk_6D;
    [FieldOffset(0x6E)] public byte Unk_6E;
}
