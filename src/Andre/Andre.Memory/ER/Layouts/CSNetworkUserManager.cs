using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::CSNetworkUserManagerImp</summary>
[GameClass("CS::CSNetworkUserManagerImp", Vtable = 0x2B9E5C0, Size = 0xE8)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xE8)]
public unsafe struct CSNetworkUserManager
{
    [FieldOffset(0x0)] public nint Vtable;
    [FieldOffset(0x8)] public ulong Unk_8;
    [FieldOffset(0x10)] public ulong Unk_10;
    [FieldOffset(0x70)] public uint Unk_70;
    [FieldOffset(0x90)] public CSEzUpdateTask_CSEzTask EzUpdateTask_CSEzTask;
    [FieldOffset(0xC0)] public ulong Unk_C0;
    [FieldOffset(0xC8)] public ulong Unk_C8;
    [FieldOffset(0xD8)] public ulong Unk_D8;
    [FieldOffset(0xE0)] public ulong Unk_E0;
}
