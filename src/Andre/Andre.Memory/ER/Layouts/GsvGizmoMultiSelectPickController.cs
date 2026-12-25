using System.Numerics;
using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>Gsv::GsvGizmoMultiSelectPickController</summary>
[GameClass("Gsv::GsvGizmoMultiSelectPickController", Vtable = 0x2B858A8, Size = 0x2B0)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x2B0)]
public unsafe struct GsvGizmoMultiSelectPickController
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0x40)]
    public float Unk_40;

    [FieldOffset(0x44)]
    public float Unk_44;

    [FieldOffset(0x48)]
    public float Unk_48;

    [FieldOffset(0x60)]
    public Vector4 Unk_60;

    [FieldOffset(0x88)]
    public float Unk_88;

    [FieldOffset(0x8C)]
    public float Unk_8C;

    [FieldOffset(0x90)]
    public float Unk_90;

    [FieldOffset(0xC0)]
    public byte Unk_C0;

    [FieldOffset(0xC3)]
    public byte Unk_C3;

    [FieldOffset(0xC5)]
    public byte Unk_C5;

    [FieldOffset(0xC8)]
    public nint Unk_C8;

    [FieldOffset(0xD0)]
    public ulong Unk_D0;

    [FieldOffset(0xD8)]
    public ushort Unk_D8;

    [FieldOffset(0xDA)]
    public byte Unk_DA;

    [FieldOffset(0xDE)]
    public ushort Unk_DE;

    [FieldOffset(0xE0)]
    public byte Unk_E0;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 68; points to an object: calls its virtual 50.</summary>
    [FieldOffset(0x290)]
    public ulong Unk_290;

    /// <summary>Not named yet. Seen: set to the result of BC3890; points to a table of 8-byte steps (UInt64); compared with Gsv::GsvGizmoMultiSelectPickController+2A0.</summary>
    [FieldOffset(0x298)]
    public ulong Unk_298;

    /// <summary>Not named yet. Seen: compared with argument rdx; compared with Gsv::GsvGizmoMultiSelectPickController+298; passed as rdx to BC1960.</summary>
    [FieldOffset(0x2A0)]
    public ulong Unk_2A0;
}
