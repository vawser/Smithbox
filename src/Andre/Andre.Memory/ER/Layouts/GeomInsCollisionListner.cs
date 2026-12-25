using System.Numerics;
using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::GeomInsCollisionListner</summary>
[GameClass("CS::GeomInsCollisionListner", Vtable = 0x2A8BF60, Size = 0x80)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x80)]
public unsafe struct GeomInsCollisionListner
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>Not named yet. Seen: points to an object: reads its +433 (UInt8); passed as rdx to D967B0 sets up or destroys FX4HG::FXHGSfxCtrl; add 18h.</summary>
    [FieldOffset(0x8)]
    public ulong Unk_8;

    [FieldOffset(0x14)]
    public uint Unk_14;

    /// <summary>Not named yet. Seen: compared with 0; set to 0; set to 1.</summary>
    [FieldOffset(0x18)]
    public byte Unk_18;

    /// <summary>Not named yet. Seen: compared with 0; set to 101h.</summary>
    [FieldOffset(0x19)]
    public byte Unk_19;

    /// <summary>Not named yet. Seen: compared with 0; set to 0.</summary>
    [FieldOffset(0x1A)]
    public byte Unk_1A;

    /// <summary>Not named yet. Seen: compared with 0; set to 0; set to 1.</summary>
    [FieldOffset(0x1B)]
    public byte Unk_1B;

    /// <summary>Not named yet. Seen: passed as xmm0 to D9F870; unpcklps CS::GeomInsCollisionListner+28.</summary>
    [FieldOffset(0x20)]
    public Vector4 Unk_20;

    /// <summary>Not named yet. Seen: changed by a calculation with itself (addss 0.5f); addss 0.5f; set to 0.</summary>
    [FieldOffset(0x30)]
    public float Unk_30;

    [FieldOffset(0x34)]
    public float Unk_34;

    [FieldOffset(0x54)]
    public float Unk_54;
}
