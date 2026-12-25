using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>FD4::FD4ResCap. A loaded resource, shared by reference count</summary>
[GameClass("FD4::FD4ResCap", Vtable = 0x4235328, Size = 0x78)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x78)]
public unsafe struct FD4ResCap
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>Not named yet. Seen: points to a table of 2-byte steps (UInt16); compared with 0; points to an object: reads its +0 (UInt64).</summary>
    [FieldOffset(0x18)]
    public ulong Unk_18;

    /// <summary>Not named yet. Seen: compared with 8.</summary>
    [FieldOffset(0x30)]
    public ulong Unk_30;

    /// <summary>Number of users of the resource</summary>
    [FieldOffset(0x58)]
    [Source("constructor 327FD90 clears it; the release in 323A970 and 1359730 lowers it and looks at it")]
    public int RefCount;

    /// <summary>Number of holds that keep the resource loaded while nothing uses it</summary>
    [FieldOffset(0x5C)]
    [Source("constructor 327FD90 clears it; 323A970 and 1359730 free the resource at a RefCount of 0 only if this is 0 or less too")]
    public int KeepCount;

    /// <summary>Not named yet. Seen: compared with 0; set to 0.</summary>
    [FieldOffset(0x60)]
    public byte Unk_60;

    /// <summary>Not named yet. Seen: points to an object: reads its +20 (UInt64); tested for 0; set to 0.</summary>
    [FieldOffset(0x68)]
    public ulong Unk_68;

    /// <summary>Not named yet. Seen: compared with 0; set to 0.</summary>
    [FieldOffset(0x70)]
    public byte Unk_70;
}
