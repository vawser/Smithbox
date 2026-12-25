using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::CSIgnoreHitPartsMask</summary>
[GameClass("CS::CSIgnoreHitPartsMask", Vtable = 0x2A3ED30, Size = 0x138)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x138)]
public unsafe struct CSIgnoreHitPartsMask
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>Not named yet. Seen: passed as rcx to C86410; passed as rcx to C86390; tested for 0.</summary>
    [FieldOffset(0x8)]
    public ulong Unk_8;

    /// <summary>Not named yet. Seen: set to argument rdx.</summary>
    [FieldOffset(0x10)]
    public uint Unk_10;

    /// <summary>Not named yet. Seen: is an index into a table; tested for 0; set to 0.</summary>
    [FieldOffset(0x128)]
    public ulong Unk_128;
}
