using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::CSEntryfilelistRepositoryImp</summary>
[GameClass("CS::CSEntryfilelistRepositoryImp", Vtable = 0x29FF1C8, Size = 0xA0)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xA0)]
public unsafe struct CSEntryfilelistRepository
{
    [FieldOffset(0x0)]
    public FD4ResCap Base;
}
