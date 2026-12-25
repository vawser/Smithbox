using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>FD4::FD4ParamdefRepositoryImplement. Holds the loaded param definitions (PARAMDEF)</summary>
[GameClass("FD4::FD4ParamdefRepositoryImplement", Vtable = 0x4237058, Size = 0xC8)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xC8)]
public unsafe struct FD4ParamdefRepository
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>Not named yet. Seen: points to an object: reads its +20 (UInt64); tested for 0; set to 0.</summary>
    [FieldOffset(0x68)]
    public ulong Unk_68;

    /// <summary>Not named yet. Seen: compared with 0; set to 0.</summary>
    [FieldOffset(0x70)]
    public byte Unk_70;

    /// <summary>The definitions by name</summary>
    [FieldOffset(0x78)]
    [Source("constructor 322C1E0 has it set up as a resource table by 323A870")]
    public FD4ResCapHashHolder ResCaps;

    /// <summary>Not named yet. Seen: passed as r8 to 2923280.</summary>
    [FieldOffset(0xA0)]
    public ulong Unk_A0;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 68.</summary>
    [FieldOffset(0xA8)]
    public ulong Unk_A8;

    /// <summary>Not named yet. Seen: copied to FD4::FD4ParamdefRepositoryImplement+B8; passed as rcx to 26DCF0; tested for 0.</summary>
    [FieldOffset(0xB0)]
    public ulong Unk_B0;

    /// <summary>Not named yet. Seen: passed as rdx to 26DCF0; set to FD4::FD4ParamdefRepositoryImplement+B0; set to 0.</summary>
    [FieldOffset(0xB8)]
    public ulong Unk_B8;
}
