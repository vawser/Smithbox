using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::ParamRepositoryImp</summary>
[GameClass("CS::ParamRepositoryImp", Vtable = 0x2BB4AB8, Size = 0xB8)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xB8)]
public unsafe struct ParamRepository
{
    [FieldOffset(0x0)]
    public FD4ResCap Base;

    [FieldOffset(0xA0)]
    public ulong Unk_A0;

    [FieldOffset(0xA8)]
    public ulong Unk_A8;
}
