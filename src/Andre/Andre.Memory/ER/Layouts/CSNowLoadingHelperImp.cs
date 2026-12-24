using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::CSNowLoadingHelperImp</summary>
[GameClass("CS::CSNowLoadingHelperImp", Vtable = 0x29FE918, Size = 0xF8)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xF8)]
public unsafe struct CSNowLoadingHelperImp
{
    [FieldOffset(0x0)] public nint Vtable;
    [FieldOffset(0x8)] public CSRand_forDLRandomGenerator_DLRandomGeneratorXorshift* Rand_forDLRandomGenerator_DLRandomGeneratorXorshift;
    [FieldOffset(0x10)] public CSEzUpdateTask_CSEzTask EzUpdateTask_CSEzTask;
    [FieldOffset(0x38)] public ulong Unk_38;
    [FieldOffset(0x40)] public uint Unk_40;
    [FieldOffset(0x44)] public uint Unk_44;
    [FieldOffset(0x48)] public uint Unk_48;
    [FieldOffset(0xD0)] public uint Unk_D0;
    [FieldOffset(0xD8)] public ulong Unk_D8;
    [FieldOffset(0xE0)] public ulong Unk_E0;
    [FieldOffset(0xED)] public byte Unk_ED;
    [FieldOffset(0xF0)] public uint Unk_F0;
}
