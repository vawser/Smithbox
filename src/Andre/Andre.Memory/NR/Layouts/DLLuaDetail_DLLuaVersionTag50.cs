using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>DLLU::DLLuaDetail&lt;DLLU::DLLuaVersionTag50&gt;. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("DLLU::DLLuaDetail<DLLU::DLLuaVersionTag50>")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xB8)]
public unsafe struct DLLuaDetail_DLLuaVersionTag50
{
    [FieldOffset(0x8)]
    public ulong Unk_8;

    [FieldOffset(0x18)]
    public ulong Unk_18;

    [FieldOffset(0x20)]
    public ulong Unk_20;

    [FieldOffset(0x28)]
    public ulong Unk_28;

    [FieldOffset(0x30)]
    public ulong Unk_30;

    [FieldOffset(0x38)]
    public ulong Unk_38;

    [FieldOffset(0x40)]
    public uint Unk_40;

    [FieldOffset(0x48)]
    public ulong Unk_48;

    /// <summary>vtable of an embedded DLUT::DLNonCopyable, whose own fields aren't traced</summary>
    [FieldOffset(0x50)]
    public nint DLNonCopyable;

    [FieldOffset(0x80)]
    public ulong Unk_80;

    [FieldOffset(0x88)]
    public ulong Unk_88;

    [FieldOffset(0x90)]
    public ulong Unk_90;

    [FieldOffset(0x9C)]
    public uint Unk_9C;

    [FieldOffset(0xA8)]
    public ulong Unk_A8;

    [FieldOffset(0xB0)]
    public ulong Unk_B0;
}
