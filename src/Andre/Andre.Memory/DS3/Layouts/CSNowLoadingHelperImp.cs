using System.Runtime.InteropServices;

namespace Andre.Memory.DS3;

/// <summary>NS_SPRJ::CSNowLoadingHelperImp</summary>
[GameClass("NS_SPRJ::CSNowLoadingHelperImp", Vtable = 0x2884B78, Size = 0x50)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x50)]
public unsafe struct CSNowLoadingHelperImp
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0x8)]
    public SprjRand_forDLRandomGenerator_DLRandomGeneratorXorshift* Rand_forDLRandomGenerator_DLRandomGeneratorXorshift;

    [FieldOffset(0x10)]
    public SprjEzUpdateTask_SprjEzTask EzUpdateTask_SprjEzTask;

    [FieldOffset(0x38)]
    public ulong Unk_38;

    [FieldOffset(0x40)]
    public uint Unk_40;

    [FieldOffset(0x44)]
    public uint Unk_44;

    [FieldOffset(0x48)]
    public uint Unk_48;

    [FieldOffset(0x4D)]
    public byte Unk_4D;
}
