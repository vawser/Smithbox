using System.Numerics;
using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>Gsv::GsvGizmoMultiSelectPickController</summary>
[GameClass("Gsv::GsvGizmoMultiSelectPickController", Vtable = 0x3AA68D8, Size = 0x2B0)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x2B0)]
public unsafe struct GsvGizmoMultiSelectPickController
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0x40)]
    public Vector4 Unk_40;

    [FieldOffset(0x60)]
    public Vector4 Unk_60;

    [FieldOffset(0x90)]
    public uint Unk_90;

    [FieldOffset(0xC0)]
    public byte Unk_C0;

    [FieldOffset(0xC3)]
    public byte Unk_C3;

    [FieldOffset(0xC5)]
    public byte Unk_C5;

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

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 68; address passed as rcx to 13C7AB0.</summary>
    [FieldOffset(0x290)]
    public ulong Unk_290;

    /// <summary>Not named yet. Seen: copied to Gsv::GsvGizmoMultiSelectPickController+2A0; points to a table of 8-byte steps (UInt64); compared with Gsv::GsvGizmoMultiSelectPickController+2A0.</summary>
    [FieldOffset(0x298)]
    public ulong Unk_298;

    /// <summary>Not named yet. Seen: compared with Gsv::GsvGizmoMultiSelectPickController+298; sub Gsv::GsvGizmoMultiSelectPickController+298; set to Gsv::GsvGizmoMultiSelectPickController+298.</summary>
    [FieldOffset(0x2A0)]
    public ulong Unk_2A0;
}
