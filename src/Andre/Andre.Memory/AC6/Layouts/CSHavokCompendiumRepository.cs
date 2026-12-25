using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>CS::CSHavokCompendiumRepositoryImp. Holds the loaded Havok compendium files, which describe the types in other Havok files</summary>
[GameClass("CS::CSHavokCompendiumRepositoryImp", Vtable = 0x3AD1850, Size = 0xA0)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xA0)]
public unsafe struct CSHavokCompendiumRepository
{
    [FieldOffset(0x0)]
    public FD4ResCap Base;

    /// <summary>The files by name</summary>
    [FieldOffset(0x78)]
    [Source("constructor 14D1330 has it set up as a resource table by 323A870; 14D1700 looks a name up in it with 323A720")]
    public FD4ResCapHashHolder ResCaps;
}
