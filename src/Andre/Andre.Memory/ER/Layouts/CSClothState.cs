using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::CSClothState</summary>
[GameClass("CS::CSClothState", Vtable = 0x2B94D48, Size = 0x30)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x30)]
public unsafe struct CSClothState
{
    [FieldOffset(0x0)] public nint Vtable;
    [FieldOffset(0x18)] public ulong Unk_18;
    [FieldOffset(0x20)] public ulong Unk_20;
}
