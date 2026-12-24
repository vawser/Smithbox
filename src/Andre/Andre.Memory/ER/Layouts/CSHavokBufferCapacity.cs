using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::CSHavokBufferCapacity</summary>
[GameClass("CS::CSHavokBufferCapacity", Vtable = 0x2B971B8, Size = 0x78)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x78)]
public unsafe struct CSHavokBufferCapacity
{
    [FieldOffset(0x0)] public nint Vtable;
    [FieldOffset(0x8)] public ulong Unk_8;
    [FieldOffset(0x18)] public ulong Unk_18;
    [FieldOffset(0x28)] public ulong Unk_28;
    [FieldOffset(0x38)] public ulong Unk_38;
    [FieldOffset(0x48)] public ulong Unk_48;
    [FieldOffset(0x58)] public ulong Unk_58;
    [FieldOffset(0x68)] public ulong Unk_68;
}
