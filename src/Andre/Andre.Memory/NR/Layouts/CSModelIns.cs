using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::CSModelIns. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("CS::CSModelIns", Vtable = 0x2C70990)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x11B)]
public unsafe struct CSModelIns
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>Not named yet. Seen: points to an object: reads its +70 (UInt64); points to an object: reads its +658 (UInt64); passed as rcx to CB65D0.</summary>
    [FieldOffset(0x10)]
    public ulong Unk_10;

    /// <summary>Not named yet. Seen: compared with 0; points to an object: calls its virtual 0; points to an object: reads its +0 (UInt64).</summary>
    [FieldOffset(0x18)]
    public ulong Unk_18;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 0; points to an object: reads its +90 (Packed128_Float32).</summary>
    [FieldOffset(0x20)]
    public ulong Unk_20;

    /// <summary>Not named yet. Seen: passed as rcx to 27B7925; passed as rcx to CB88A0; add 60h.</summary>
    [FieldOffset(0x28)]
    public ulong Unk_28;

    [FieldOffset(0xD8)]
    public CSEzUpdateTask_CSEzRabbitTask_CSModelIns EzUpdateTask_CSEzRabbitTask_CSModelIns;

    /// <summary>Not named yet. Seen: set to the result of B2B9AC; compared with 0; passed as rdx to B2B9AC.</summary>
    [FieldOffset(0x108)]
    public ulong Unk_108;

    [FieldOffset(0x119)]
    public byte Unk_119;

    /// <summary>Not named yet. Seen: set to 0.</summary>
    [FieldOffset(0x11A)]
    public byte Unk_11A;
}
