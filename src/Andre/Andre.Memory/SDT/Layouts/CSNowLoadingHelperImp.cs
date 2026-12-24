using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>NS_SPRJ::CSNowLoadingHelperImp</summary>
[GameClass("NS_SPRJ::CSNowLoadingHelperImp", Vtable = 0x2A682C8, Size = 0x90)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x90)]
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

    [FieldOffset(0x4C)]
    public uint Unk_4C;

    [FieldOffset(0x88)]
    public uint Unk_88;

    [FieldOffset(0x8D)]
    public byte Unk_8D;
}
