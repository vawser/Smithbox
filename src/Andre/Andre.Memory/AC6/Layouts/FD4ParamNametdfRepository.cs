using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>FD4::FD4ParamNametdfRepositoryImplement. Holds the loaded name lists of the param types</summary>
[GameClass("FD4::FD4ParamNametdfRepositoryImplement", Vtable = 0x423A0F0, Size = 0xC8)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xC8)]
public unsafe struct FD4ParamNametdfRepository
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>Not named yet. Seen: points to an object: reads its +20 (UInt64); tested for 0; set to 0.</summary>
    [FieldOffset(0x68)]
    public ulong Unk_68;

    /// <summary>Not named yet. Seen: compared with 0; set to 0.</summary>
    [FieldOffset(0x70)]
    public byte Unk_70;

    /// <summary>The lists by name</summary>
    [FieldOffset(0x78)]
    [Source("constructor 3258680 has it set up as a resource table by 323A870")]
    public FD4ResCapHashHolder ResCaps;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 68; address passed as rcx to F08065.</summary>
    [FieldOffset(0xA8)]
    public ulong Unk_A8;

    /// <summary>Not named yet. Seen: compared with FD4::FD4ParamNametdfRepositoryImplement+B8; compared with argument rdx; points to an object: reads its +40 (UInt64).</summary>
    [FieldOffset(0xB0)]
    public ulong Unk_B0;

    /// <summary>Not named yet. Seen: compared with a calculation with FD4::FD4ParamNametdfRepositoryImplement+B0; compared with FD4::FD4ParamNametdfRepositoryImplement+B0; compared with argument rdx.</summary>
    [FieldOffset(0xB8)]
    public ulong Unk_B8;
}
