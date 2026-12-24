using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::CSEmedfRepositoryImp</summary>
[GameClass("CS::CSEmedfRepositoryImp", Vtable = 0x2BA7DC0, Size = 0xA0)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xA0)]
public unsafe struct CSEmedfRepository
{
    [FieldOffset(0x0)]
    public FD4ResCap Base;
}
