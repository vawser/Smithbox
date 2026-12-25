using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::CSPlayerDataMan</summary>
[GameClass("CS::CSPlayerDataMan", Vtable = 0x2CA1298, Size = 0x58)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x58)]
public unsafe struct CSPlayerDataMan
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>Not named yet. Seen: set to the result of 214E8D0; passed as rcx to F61390; tested for 0.</summary>
    [FieldOffset(0x8)]
    public ulong Unk_8;

    /// <summary>Not named yet. Seen: set to the result of 214E8D0; passed as rcx to F61390; tested for 0.</summary>
    [FieldOffset(0x10)]
    public ulong Unk_10;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 68.</summary>
    [FieldOffset(0x38)]
    public ulong Unk_38;

    /// <summary>Not named yet. Seen: tested for 0; set to 0.</summary>
    [FieldOffset(0x40)]
    public ulong Unk_40;
}
