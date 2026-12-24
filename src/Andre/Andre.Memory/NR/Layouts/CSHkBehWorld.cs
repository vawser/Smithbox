using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::CSHkBehWorld. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("CS::CSHkBehWorld", Vtable = 0x2C9B090)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x100)]
public unsafe struct CSHkBehWorld
{
    [FieldOffset(0x0)]
    public hkbWorld Base;

    [FieldOffset(0xB8)]
    public ulong Unk_B8;

    [FieldOffset(0xC0)]
    public ulong Unk_C0;

    [FieldOffset(0xC8)]
    public ulong Unk_C8;

    [FieldOffset(0xD0)]
    public ulong Unk_D0;

    [FieldOffset(0xE8)]
    public ulong Unk_E8;

    /// <summary>vtable of an embedded DLUT::DLNonCopyable, whose own fields aren't traced</summary>
    [FieldOffset(0xF8)]
    public nint DLNonCopyable;
}
