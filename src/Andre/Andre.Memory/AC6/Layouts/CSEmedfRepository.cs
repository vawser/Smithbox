using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>CS::CSEmedfRepositoryImp. Holds the loaded EMEDF files, the definitions for event scripts</summary>
[GameClass("CS::CSEmedfRepositoryImp", Vtable = 0x3AE6698, Size = 0xA0)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xA0)]
public unsafe struct CSEmedfRepository
{
    [FieldOffset(0x0)]
    public FD4ResCap Base;

    /// <summary>The files by name</summary>
    [FieldOffset(0x78)]
    [Source("constructor 1534340 has it set up as a resource table by 323A870")]
    public FD4ResCapHashHolder ResCaps;
}
