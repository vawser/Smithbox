using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::CSLodImp</summary>
[GameClass("CS::CSLodImp", Vtable = 0x2B73558, Size = 0x50)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x50)]
public unsafe struct CSLodImp
{
    [FieldOffset(0x0)] public nint Vtable;
    [FieldOffset(0x8)] public ulong Unk_8;
    [FieldOffset(0x10)] public uint Unk_10;
    [FieldOffset(0x18)] public ulong Unk_18;
    [FieldOffset(0x20)] public byte Unk_20;
    [FieldOffset(0x28)] public CSLodImp_28* Unk_28;
    [FieldOffset(0x30)] public ulong Unk_30;
    [FieldOffset(0x38)] public ulong Unk_38;
    [FieldOffset(0x40)] public ulong Unk_40;
}
