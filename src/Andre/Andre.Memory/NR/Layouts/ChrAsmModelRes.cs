using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::ChrAsmModelRes. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("CS::ChrAsmModelRes")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x128)]
public unsafe struct ChrAsmModelRes
{
    [FieldOffset(0x8)]
    public ulong Unk_8;

    [FieldOffset(0x20)]
    public ulong Unk_20;

    [FieldOffset(0x28)]
    public ulong Unk_28;

    [FieldOffset(0x30)]
    public ulong Unk_30;

    [FieldOffset(0x38)]
    public ulong Unk_38;

    [FieldOffset(0x40)]
    public ulong Unk_40;

    [FieldOffset(0x58)]
    public ulong Unk_58;

    /// <summary>vtable of an embedded DLTX::DLInplaceStr&lt;1,64,DLTX::DLCodedStr&lt;1&gt; &gt;, whose own fields aren't traced</summary>
    [FieldOffset(0x78)]
    public nint DLInplaceStr_1_64_DLCodedStr_1;

    /// <summary>vtable of an embedded DLUT::DLNonCopyable, whose own fields aren't traced</summary>
    [FieldOffset(0x120)]
    public nint DLNonCopyable;
}
