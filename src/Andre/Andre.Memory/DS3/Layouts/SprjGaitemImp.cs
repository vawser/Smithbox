using System.Runtime.InteropServices;

namespace Andre.Memory.DS3;

/// <summary>NS_SPRJ::SprjGaitemImp</summary>
[GameClass("NS_SPRJ::SprjGaitemImp", Vtable = 0x28AA738, Size = 0x1E070)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x1E070)]
public unsafe struct SprjGaitemImp
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0x8)]
    public DLPlainLightMutex DLPlainLightMutex;

    [FieldOffset(0x40)]
    public ulong Unk_40;

    [FieldOffset(0x1E040)]
    public ulong Unk_1E040;

    [FieldOffset(0x1E048)]
    public SprjRand_forDLRandomGenerator_DLRandomGeneratorXorshift Rand_forDLRandomGenerator_DLRandomGeneratorXorshift;

    [FieldOffset(0x1E060)]
    public ulong Unk_1E060;

    [FieldOffset(0x1E068)]
    public byte Unk_1E068;

    [FieldOffset(0x1E069)]
    public byte Unk_1E069;
}
