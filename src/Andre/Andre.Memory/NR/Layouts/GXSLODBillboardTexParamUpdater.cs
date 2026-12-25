using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>GXSR::GXSLODBillboardTexParamUpdater. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("GXSR::GXSLODBillboardTexParamUpdater")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x108)]
public unsafe struct GXSLODBillboardTexParamUpdater
{
    /// <summary>Not named yet. Seen: compared with 0.</summary>
    [FieldOffset(0x8)]
    public byte Unk_8;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 68; points to an object: calls its virtual 50.</summary>
    [FieldOffset(0x10)]
    public ulong Unk_10;

    /// <summary>Not named yet. Seen: set to a new object of 10h bytes; passed as rcx to 1C4C400.</summary>
    [FieldOffset(0x30)]
    public nint Unk_30;

    /// <summary>Not named yet. Seen: set to a new object of 10h bytes.</summary>
    [FieldOffset(0x38)]
    public nint Unk_38;

    /// <summary>Not named yet. Seen: set to a new object of 10h bytes.</summary>
    [FieldOffset(0x40)]
    public nint Unk_40;

    /// <summary>Not named yet. Seen: add 20h.</summary>
    [FieldOffset(0x88)]
    public ulong Unk_88;

    /// <summary>Not named yet. Seen: is an index into a table.</summary>
    [FieldOffset(0x90)]
    public ulong Unk_90;

    /// <summary>Not named yet. Seen: points to a table of 8-byte steps (UInt64); passed as r8 to 1C49000.</summary>
    [FieldOffset(0x98)]
    public ulong Unk_98;

    /// <summary>Not named yet. Seen: passed as rcx to 1CA3380.</summary>
    [FieldOffset(0xA0)]
    public ulong Unk_A0;

    /// <summary>Not named yet. Seen: used in sub with GXSR::GXSLODBillboardTexParamUpdater+F0.</summary>
    [FieldOffset(0xE8)]
    public ulong Unk_E8;

    /// <summary>Not named yet. Seen: sub GXSR::GXSLODBillboardTexParamUpdater+E8.</summary>
    [FieldOffset(0xF0)]
    public ulong Unk_F0;

    /// <summary>Not named yet. Seen: passed as rcx to 1E5A082; tested for 0.</summary>
    [FieldOffset(0x100)]
    public ulong Unk_100;
}
