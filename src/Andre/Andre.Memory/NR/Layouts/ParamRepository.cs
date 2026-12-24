using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::ParamRepositoryImp. Its size isn't known: the struct ends at the last field found. Holds the loaded params</summary>
[GameClass("CS::ParamRepositoryImp", Vtable = 0x2CADC50)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xB0)]
public unsafe struct ParamRepository
{
    [FieldOffset(0x0)]
    public FD4ResCap Base;

    /// <summary>The loaded params by name</summary>
    [FieldOffset(0x78)]
    [Source("constructor E68DF0 has it set up as a resource table by 27D3820")]
    public FD4ResCapHashHolder ResCaps;

    [FieldOffset(0xA0)]
    public ulong Unk_A0;

    [FieldOffset(0xA8)]
    public ulong Unk_A8;
}
