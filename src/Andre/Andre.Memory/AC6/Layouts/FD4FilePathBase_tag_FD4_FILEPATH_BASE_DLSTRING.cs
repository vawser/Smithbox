using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>FD4::FD4FilePathBase&lt;FD4::tag_FD4_FILEPATH_BASE_DLSTRING&gt;. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("FD4::FD4FilePathBase<FD4::tag_FD4_FILEPATH_BASE_DLSTRING>", Vtable = 0x42345A8)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x30)]
public unsafe struct FD4FilePathBase_tag_FD4_FILEPATH_BASE_DLSTRING
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 68; address passed as rcx to 246E30.</summary>
    [FieldOffset(0x8)]
    public ulong Unk_8;

    /// <summary>Not named yet. Seen: set to 0.</summary>
    [FieldOffset(0x10)]
    public ulong Unk_10;

    /// <summary>Not named yet. Seen: compared with 8; set to 7.</summary>
    [FieldOffset(0x28)]
    public ulong Unk_28;
}
