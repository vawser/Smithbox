using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::CSMemoryImp</summary>
[GameClass("CS::CSMemoryImp", Vtable = 0x2BE32B8, Size = 0x2B8)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x2B8)]
public unsafe struct CSMemoryImp
{
    [FieldOffset(0x0)] public nint Vtable;
    [FieldOffset(0x8)] public CSMemoryImp_8* Unk_8;
    [FieldOffset(0x10)] public ulong Unk_10;
    [FieldOffset(0x18)] public ulong Unk_18;
    [FieldOffset(0x20)] public nint Unk_20;
    [FieldOffset(0x38)] public nint Unk_38;
    [FieldOffset(0x50)] public uint Unk_50;
    [FieldOffset(0x260)] public ulong Unk_260;
    [FieldOffset(0x278)] public ulong Unk_278;
    [FieldOffset(0x2B0)] public byte Unk_2B0;
}
