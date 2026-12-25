using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>CS::CSEntryfilelistRepositoryImp. Holds the loaded entry file lists</summary>
[GameClass("CS::CSEntryfilelistRepositoryImp", Vtable = 0x376FC40, Size = 0xA0)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xA0)]
public unsafe struct CSEntryfilelistRepository
{
    [FieldOffset(0x0)]
    public FD4ResCap Base;

    /// <summary>The lists by name</summary>
    [FieldOffset(0x78)]
    [Source("4F26E0 looks a name up in it with 323A720 and adds a new one")]
    public FD4ResCapHashHolder ResCaps;
}
