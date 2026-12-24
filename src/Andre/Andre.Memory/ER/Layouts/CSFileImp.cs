using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::CSFileImp</summary>
[GameClass("CS::CSFileImp", Vtable = 0x29D6800, Size = 0xC0)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xC0)]
public unsafe struct CSFileImp
{
    [FieldOffset(0x0)] public nint Vtable;
    [FieldOffset(0x8)] public CSFileImp_10* Unk_8;
    [FieldOffset(0x10)] public CSFileImp_10* Unk_10;
    [FieldOffset(0x18)] public CSFileImp_18* Unk_18;
    [FieldOffset(0x20)] public CSFileImp_20* Unk_20;
    [FieldOffset(0x40)] public CSFileImp_40* Unk_40;
    [FieldOffset(0xA0)] public ulong Unk_A0;
}
