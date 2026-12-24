using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::CSRemoImp</summary>
[GameClass("CS::CSRemoImp", Vtable = 0x2C7F248, Size = 0x120)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x120)]
public unsafe struct CSRemoImp
{
    [FieldOffset(0x0)] public nint Vtable;
    [FieldOffset(0x10)] public CSRemoMan* RemoMan;
    [FieldOffset(0x35)] public byte Unk_35;
    [FieldOffset(0x36)] public byte Unk_36;
    [FieldOffset(0x37)] public byte Unk_37;
    [FieldOffset(0x38)] public byte Unk_38;
    [FieldOffset(0x3B)] public byte Unk_3B;
    [FieldOffset(0x3C)] public byte Unk_3C;
    [FieldOffset(0x3D)] public byte Unk_3D;
    [FieldOffset(0x3E)] public byte Unk_3E;
    [FieldOffset(0x48)] public DLHybridStr_1_7_DLCodedStr_1 DLHybridStr_1_7_DLCodedStr_1;
    [FieldOffset(0x100)] public ulong Unk_100;
}
