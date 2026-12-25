using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>FD4::FD4ParamRepositoryImp. Holds the loaded params</summary>
[GameClass("FD4::FD4ParamRepositoryImp", Vtable = 0x423A258, Size = 0xA8)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xA8)]
public unsafe struct FD4ParamRepository
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>Not named yet. Seen: points to an object: reads its +20 (UInt64); tested for 0; set to 0.</summary>
    [FieldOffset(0x68)]
    public ulong Unk_68;

    /// <summary>Not named yet. Seen: compared with 0; set to 0.</summary>
    [FieldOffset(0x70)]
    public byte Unk_70;

    /// <summary>The params by name</summary>
    [FieldOffset(0x78)]
    [Source("constructor 3258DA0 has it set up as a resource table by 323A870")]
    public FD4ResCapHashHolder ResCaps;

    /// <summary>Not named yet. Seen: passed as r8 to 2923280.</summary>
    [FieldOffset(0xA0)]
    public ulong Unk_A0;
}
