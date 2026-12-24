using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::CSItemGetMenuManImpl</summary>
[GameClass("CS::CSItemGetMenuManImpl", Vtable = 0x2AA3378, Size = 0x38)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x38)]
public unsafe struct CSItemGetMenuMan
{
    [FieldOffset(0x0)] public nint Vtable;
    [FieldOffset(0x8)] public ulong Unk_8;
    [FieldOffset(0x10)] public ulong Unk_10;
    [FieldOffset(0x18)] public ulong Unk_18;
    [FieldOffset(0x20)] public byte Unk_20;
}
