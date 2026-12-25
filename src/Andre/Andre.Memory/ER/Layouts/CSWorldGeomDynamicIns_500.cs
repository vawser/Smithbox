using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>What CS::CSWorldGeomDynamicIns points to at 0x500. It has no vtable, so the game doesn't tell its name.</summary>
[GameClass("CS::CSWorldGeomDynamicIns+500")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x38)]
public unsafe struct CSWorldGeomDynamicIns_500
{
    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 68.</summary>
    [FieldOffset(0x8)]
    public ulong Unk_8;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 68.</summary>
    [FieldOffset(0x10)]
    public ulong Unk_10;

    /// <summary>Not named yet. Seen: points to a table of 8-byte steps (UInt64); points to an object: reads its +0 (UInt64); used in sub with CS::CSWorldGeomDynamicIns+500+20.</summary>
    [FieldOffset(0x18)]
    public ulong Unk_18;

    /// <summary>Not named yet. Seen: compared with CS::CSWorldGeomDynamicIns+500+18; sub CS::CSWorldGeomDynamicIns+500+18; set to 0.</summary>
    [FieldOffset(0x20)]
    public ulong Unk_20;

    /// <summary>Not named yet. Seen: sub 1.</summary>
    [FieldOffset(0x30)]
    public byte Unk_30;

    [FieldOffset(0x34)]
    public float Unk_34;
}
