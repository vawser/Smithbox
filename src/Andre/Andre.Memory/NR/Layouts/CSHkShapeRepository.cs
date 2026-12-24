using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::CSHkShapeRepositoryImp. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("CS::CSHkShapeRepositoryImp", Vtable = 0x2C9EBC8)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x29)]
public unsafe struct CSHkShapeRepository
{
    [FieldOffset(0x0)] public nint Vtable;
    [FieldOffset(0x8)] public ulong Unk_8;
    [FieldOffset(0x10)] public ulong Unk_10;
    [FieldOffset(0x18)] public ulong Unk_18;
    [FieldOffset(0x20)] public ulong Unk_20;
    [FieldOffset(0x28)] public byte Unk_28;
}
