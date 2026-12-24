using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::FlverShaderGroupRepositoryImp. Its size isn't known: the struct ends at the last field found. Holds the loaded shader groups for models</summary>
[GameClass("CS::FlverShaderGroupRepositoryImp", Vtable = 0x2C93FC8)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xA0)]
public unsafe struct FlverShaderGroupRepository
{
    [FieldOffset(0x0)]
    public FD4ResCap Base;

    /// <summary>The loaded shader groups by name</summary>
    [FieldOffset(0x78)]
    [Source("constructor CBC780 has it set up as a resource table by 27D3820")]
    public FD4ResCapHashHolder ResCaps;
}
