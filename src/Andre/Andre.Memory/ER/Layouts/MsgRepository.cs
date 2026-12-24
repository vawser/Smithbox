using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::MsgRepositoryImp</summary>
[GameClass("CS::MsgRepositoryImp", Vtable = 0x2BAF7E0, Size = 0x48)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x48)]
public unsafe struct MsgRepository
{
    [FieldOffset(0x0)] public nint Vtable;
    [FieldOffset(0x8)] public ulong Unk_8;
    [FieldOffset(0x10)] public uint Unk_10;
    [FieldOffset(0x14)] public uint Unk_14;
    [FieldOffset(0x20)] public ulong Unk_20;
    [FieldOffset(0x30)] public ulong Unk_30;
}
