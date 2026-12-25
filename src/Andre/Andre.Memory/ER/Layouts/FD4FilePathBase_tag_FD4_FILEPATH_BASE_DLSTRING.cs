using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>FD4::FD4FilePathBase&lt;FD4::tag_FD4_FILEPATH_BASE_DLSTRING&gt;. File path; its text is the string at offset 8</summary>
[GameClass("FD4::FD4FilePathBase<FD4::tag_FD4_FILEPATH_BASE_DLSTRING>", Vtable = 0x29E1350, Size = 0x38)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x38)]
public unsafe struct FD4FilePathBase_tag_FD4_FILEPATH_BASE_DLSTRING
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 68; address passed as rcx to 1202B0.</summary>
    [FieldOffset(0x8)]
    public ulong Unk_8;

    /// <summary>Not named yet. Seen: returned by 120780 sets up or destroys FD4::FD4FilePathBase&lt;FD4::tag_FD4_FILEPATH_BASE_DLSTRING&gt;; asked for through 120780 by 28EF6D0; asked for through 120780 by 2715C26.</summary>
    [FieldOffset(0x10)]
    public ulong Unk_10;

    /// <summary>Not named yet. Seen: compared with 8; set to 7.</summary>
    [FieldOffset(0x28)]
    public ulong Unk_28;
}
