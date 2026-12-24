using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::CSHavokCompendiumRepositoryImp. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("CS::CSHavokCompendiumRepositoryImp", Vtable = 0x2C9F7C8)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x5C)]
public unsafe struct CSHavokCompendiumRepository
{
    [FieldOffset(0x0)]
    public FD4ResCap Base;
}
