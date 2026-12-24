using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::NvcRepositoryImp. Its size isn't known: the struct ends at the last field found. Holds the loaded NVC files</summary>
[GameClass("CS::NvcRepositoryImp", Vtable = 0x2CA00B8)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xA0)]
public unsafe struct NvcRepository
{
    [FieldOffset(0x0)]
    public FD4ResCap Base;

    /// <summary>The loaded files by name</summary>
    [FieldOffset(0x78)]
    [Source("constructor DC91F0 has it set up as a resource table by 27D3820")]
    public FD4ResCapHashHolder ResCaps;
}
