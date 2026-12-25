using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::CSEntryfilelistRepositoryImp. Holds the loaded entry file lists</summary>
[GameClass("CS::CSEntryfilelistRepositoryImp", Vtable = 0x29FF1C8, Size = 0xA0)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xA0)]
public unsafe struct CSEntryfilelistRepository
{
    [FieldOffset(0x0)]
    public FD4ResCap Base;

    /// <summary>The loaded lists by name</summary>
    [FieldOffset(0x78)]
    [Source("constructor 2A4720 has it set up as a resource table by 26550C0")]
    public FD4ResCapHashHolder ResCaps;
}
