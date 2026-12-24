using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::CSMtmskRepositoryImp</summary>
[GameClass("CS::CSMtmskRepositoryImp", Vtable = 0x2AC6580, Size = 0xA0)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xA0)]
public unsafe struct CSMtmskRepository
{
    [FieldOffset(0x0)]
    public FD4ResCap Base;
}
