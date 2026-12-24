using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>NS_SPRJ::SprjGaitemImp</summary>
[GameClass("NS_SPRJ::SprjGaitemImp", Vtable = 0x2A9EB28, Size = 0x1E068)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x1E068)]
public unsafe struct SprjGaitemImp
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>vtable of an embedded DLKR::DLPlainLightMutex, whose own fields aren't traced</summary>
    [FieldOffset(0x8)]
    public nint DLPlainLightMutex;

    [FieldOffset(0x38)]
    public ulong Unk_38;

    [FieldOffset(0x1E038)]
    public uint Unk_1E038;

    [FieldOffset(0x1E03C)]
    public uint Unk_1E03C;

    [FieldOffset(0x1E040)]
    public SprjRand_forDLRandomGenerator_DLRandomGeneratorXorshift Rand_forDLRandomGenerator_DLRandomGeneratorXorshift;

    [FieldOffset(0x1E058)]
    public ulong Unk_1E058;

    [FieldOffset(0x1E060)]
    public byte Unk_1E060;

    [FieldOffset(0x1E061)]
    public byte Unk_1E061;
}
