using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>CS::WorldBlockHit</summary>
[GameClass("CS::WorldBlockHit", Vtable = 0x38D3730, Size = 0x98)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x98)]
public unsafe struct WorldBlockHit
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>Not named yet. Seen: points to an object: reads its +50 (UInt64); points to an object: reads its +3C (UInt32); points to an object: reads its +A0 (UInt8).</summary>
    [FieldOffset(0x8)]
    public ulong Unk_8;

    /// <summary>Not named yet. Seen: set to the result of 15577D0; sub 1; tested for 0.</summary>
    [FieldOffset(0x60)]
    public uint Unk_60;

    /// <summary>Not named yet. Seen: passed as rcx to 29233D0; add 30h; tested for 0.</summary>
    [FieldOffset(0x68)]
    public ulong Unk_68;

    /// <summary>Not named yet. Seen: passed as rcx to 29233D0; tested for 0; set to 0.</summary>
    [FieldOffset(0x78)]
    public ulong Unk_78;
}
