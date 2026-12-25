using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>FD4::FD4RepPathRepository. Holds the registered resource paths</summary>
[GameClass("FD4::FD4RepPathRepository", Vtable = 0x423F308, Size = 0xA8)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xA8)]
public unsafe struct FD4RepPathRepository
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>The paths by name</summary>
    [FieldOffset(0x78)]
    [Source("constructor 329D360 has it set up as a resource table by 323A870")]
    public FD4ResCapHashHolder ResCaps;
}
