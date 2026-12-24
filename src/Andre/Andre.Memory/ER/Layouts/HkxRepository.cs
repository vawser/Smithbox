using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::HkxRepositoryImp. Holds the loaded Havok (HKX) files</summary>
[GameClass("CS::HkxRepositoryImp", Vtable = 0x2B9A610, Size = 0xB0)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xB0)]
public unsafe struct HkxRepository
{
    [FieldOffset(0x0)]
    public FD4ResCap Base;

    [FieldOffset(0xA8)]
    public ulong Unk_A8;
}
