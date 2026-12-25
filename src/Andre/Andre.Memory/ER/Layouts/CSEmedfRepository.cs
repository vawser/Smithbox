using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::CSEmedfRepositoryImp. Holds the loaded EMEDF files, the definitions for event scripts</summary>
[GameClass("CS::CSEmedfRepositoryImp", Vtable = 0x2BA7DC0, Size = 0xA0)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xA0)]
public unsafe struct CSEmedfRepository
{
    [FieldOffset(0x0)]
    public FD4ResCap Base;

    /// <summary>The loaded files by name</summary>
    [FieldOffset(0x78)]
    [Source("constructor CE1890 has it set up as a resource table by 26550C0")]
    public FD4ResCapHashHolder ResCaps;
}
