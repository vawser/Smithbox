using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>What CS::CSFgFgIns points to at 0x18. It has no vtable, so the game doesn't tell its name.</summary>
[GameClass("CS::CSFgFgIns+18")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x88)]
public unsafe struct CSFgFgIns_18
{
    /// <summary>Not named yet. Seen: is an index into a table; points to an object: reads its +1578 (UInt32); points to an object: reads its +157C (UInt32).</summary>
    [FieldOffset(0x8)]
    public ulong Unk_8;

    /// <summary>Not named yet. Seen: compared with 4.</summary>
    [FieldOffset(0x18)]
    public uint Unk_18;

    [FieldOffset(0x1C)]
    public uint Unk_1C;

    /// <summary>Not named yet. Seen: points to a table of 4-byte steps (Float32); points to a table of 4-byte steps (UInt32); used in sub with CS::CSFgFgIns+18+30.</summary>
    [FieldOffset(0x28)]
    public ulong Unk_28;

    /// <summary>Not named yet. Seen: sub CS::CSFgFgIns+18+28.</summary>
    [FieldOffset(0x30)]
    public ulong Unk_30;

    /// <summary>Not named yet. Seen: points to a table of 4-byte steps (UInt32); used in sub with CS::CSFgFgIns+18+58.</summary>
    [FieldOffset(0x50)]
    public ulong Unk_50;

    /// <summary>Not named yet. Seen: sub CS::CSFgFgIns+18+50.</summary>
    [FieldOffset(0x58)]
    public ulong Unk_58;

    /// <summary>Not named yet. Seen: compared with 4.</summary>
    [FieldOffset(0x68)]
    public uint Unk_68;

    [FieldOffset(0x6C)]
    public uint Unk_6C;

    /// <summary>Not named yet. Seen: points to a table of 4-byte steps (UInt32); points to a table of 4-byte steps (Float32); passed as r9 to 1112C0.</summary>
    [FieldOffset(0x78)]
    public ulong Unk_78;

    /// <summary>Not named yet. Seen: sub CS::CSFgFgIns+18+78.</summary>
    [FieldOffset(0x80)]
    public ulong Unk_80;
}
