using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::HkxpwvRepositoryImp</summary>
[GameClass("CS::HkxpwvRepositoryImp", Vtable = 0x2B99C58, Size = 0xA0)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xA0)]
public unsafe struct HkxpwvRepository
{
    [FieldOffset(0x0)]
    public FD4ResCap Base;
}
