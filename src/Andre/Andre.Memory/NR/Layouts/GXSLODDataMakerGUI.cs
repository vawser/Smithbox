using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>GXSR::GXSLODDataMakerGUI. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("GXSR::GXSLODDataMakerGUI")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xD8)]
public unsafe struct GXSLODDataMakerGUI
{
    [FieldOffset(0x18)]
    public ulong Unk_18;

    [FieldOffset(0x20)]
    public uint Unk_20;

    [FieldOffset(0x2C)]
    public uint Unk_2C;

    [FieldOffset(0x38)]
    public uint Unk_38;

    [FieldOffset(0x3C)]
    public uint Unk_3C;

    [FieldOffset(0x44)]
    public uint Unk_44;

    [FieldOffset(0x48)]
    public uint Unk_48;

    [FieldOffset(0x98)]
    public ulong Unk_98;

    [FieldOffset(0xD4)]
    public uint Unk_D4;
}
