using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::OnavRepositoryImp</summary>
[GameClass("CS::OnavRepositoryImp", Vtable = 0x2BB3DB8, Size = 0xA0)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xA0)]
public unsafe struct OnavRepository
{
    [FieldOffset(0x0)]
    public FD4ResCap Base;
}
