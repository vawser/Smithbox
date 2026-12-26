using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>NS_SPRJ::RevengeRankingMan</summary>
[GameClass("NS_SPRJ::RevengeRankingMan", Vtable = 0x29C0708, Size = 0x40)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x40)]
public unsafe struct RevengeRankingMan
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 68; points to an object: calls its virtual 50.</summary>
    [FieldOffset(0x8)]
    public ulong Unk_8;

    /// <summary>Not named yet. Seen: set to the result of 786070; points to an object: reads its +0 (UInt64); set to 0.</summary>
    [FieldOffset(0x10)]
    public ulong Unk_10;

    /// <summary>Not named yet. Seen: compared with 0; dec; set to 0.</summary>
    [FieldOffset(0x18)]
    public ulong Unk_18;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 68; points to an object: calls its virtual 50.</summary>
    [FieldOffset(0x20)]
    public ulong Unk_20;

    /// <summary>Not named yet. Seen: set to the result of 7860D0; compared with ; points to an object: reads its +0 (UInt64).</summary>
    [FieldOffset(0x28)]
    public ulong Unk_28;

    /// <summary>Not named yet. Seen: compared with 0; dec; set to 0.</summary>
    [FieldOffset(0x30)]
    public ulong Unk_30;
}
