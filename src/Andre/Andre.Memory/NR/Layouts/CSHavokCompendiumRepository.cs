using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::CSHavokCompendiumRepositoryImp</summary>
[GameClass("CS::CSHavokCompendiumRepositoryImp", Vtable = 0x2C9F7C8, Size = 0xA0)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xA0)]
public unsafe struct CSHavokCompendiumRepository
{
    [FieldOffset(0x0)]
    public FD4ResCap Base;
}
