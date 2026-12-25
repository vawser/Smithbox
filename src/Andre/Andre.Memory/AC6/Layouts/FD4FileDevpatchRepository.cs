using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>FD4::FD4FileDevpatchRepository. Holds the list of files that a downloaded patch replaces</summary>
[GameClass("FD4::FD4FileDevpatchRepository", Vtable = 0x4236ED0, Size = 0xC8)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xC8)]
public unsafe struct FD4FileDevpatchRepository
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>Not named yet. Seen: points to an object: reads its +20 (UInt64); tested for 0; set to 0.</summary>
    [FieldOffset(0x68)]
    public ulong Unk_68;

    /// <summary>Not named yet. Seen: compared with 0; set to 0.</summary>
    [FieldOffset(0x70)]
    public byte Unk_70;

    /// <summary>The files by name</summary>
    [FieldOffset(0x78)]
    [Source("constructor 322BA50 has it set up as a resource table by 323A870; 322B750 looks a name up in it with 323A720 and adds a new one")]
    public FD4ResCapHashHolder ResCaps;

    /// <summary>Not named yet. Seen: passed as r8 to 2935400; passed as r8 to 322B1D0; passed as r8 to 322AFD0 sets up or destroys DLUT::DLReferenceCountObject.</summary>
    [FieldOffset(0xA0)]
    public ulong Unk_A0;

    /// <summary>Not named yet. Seen: passed as rdx to 322B1D0; passed as rdx to 32884F0.</summary>
    [FieldOffset(0xA8)]
    public ulong Unk_A8;

    /// <summary>Not named yet. Seen: passed as r9 to 322B1D0.</summary>
    [FieldOffset(0xB0)]
    public ulong Unk_B0;

    /// <summary>Not named yet. Seen: set to the result of 2923280; points to an object: reads its +0 (UInt64); points to an object: calls its virtual 0.</summary>
    [FieldOffset(0xC0)]
    public ulong Unk_C0;
}
