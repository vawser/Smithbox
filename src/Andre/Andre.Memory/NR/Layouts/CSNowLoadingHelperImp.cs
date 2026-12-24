using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::CSNowLoadingHelperImp</summary>
[GameClass("CS::CSNowLoadingHelperImp", Vtable = 0x2BF5340, Size = 0xC8)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xC8)]
public unsafe struct CSNowLoadingHelperImp
{
    [FieldOffset(0x0)] public nint Vtable;
    [FieldOffset(0x8)] public ulong Unk_8;
    [FieldOffset(0x10)] public CSEzUpdateTask_CSEzTask EzUpdateTask_CSEzTask;
    [FieldOffset(0x38)] public ulong Unk_38;
    [FieldOffset(0x40)] public uint Unk_40;
    [FieldOffset(0x44)] public uint Unk_44;
    [FieldOffset(0xA4)] public uint Unk_A4;
    [FieldOffset(0xA8)] public ulong Unk_A8;
    [FieldOffset(0xB0)] public ulong Unk_B0;
    [FieldOffset(0xBD)] public byte Unk_BD;
    [FieldOffset(0xC0)] public uint Unk_C0;
}
