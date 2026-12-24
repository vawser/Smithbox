using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>FD4::FD4FilePathBase&lt;FD4::tag_FD4_FILEPATH_BASE_DLSTRING&gt;. File path; its text is the string at offset 8</summary>
[GameClass("FD4::FD4FilePathBase<FD4::tag_FD4_FILEPATH_BASE_DLSTRING>", Vtable = 0x29E1350, Size = 0x38)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x38)]
public unsafe struct FD4FilePathBase_tag_FD4_FILEPATH_BASE_DLSTRING
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0x8)]
    public ulong Unk_8;

    [FieldOffset(0x10)]
    public ulong Unk_10;

    [FieldOffset(0x28)]
    public ulong Unk_28;
}
