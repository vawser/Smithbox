using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::CSMemoryImp</summary>
[GameClass("CS::CSMemoryImp", Vtable = 0x2CC7818, Size = 0x2B8)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x2B8)]
public unsafe struct CSMemoryImp
{
    [FieldOffset(0x0)] public nint Vtable;
    [FieldOffset(0x8)] public CSMemoryImp_8* Unk_8;
    [FieldOffset(0x10)] public ulong Unk_10;
    [FieldOffset(0x2B0)] public byte Unk_2B0;
}
