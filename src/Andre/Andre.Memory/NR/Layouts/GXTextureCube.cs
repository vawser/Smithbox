using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>GXBS::GXTextureCube. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("GXBS::GXTextureCube")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x64)]
public unsafe struct GXTextureCube
{
    [FieldOffset(0x0)]
    public ulong Unk_0;

    [FieldOffset(0x40)]
    public ulong Unk_40;

    [FieldOffset(0x48)]
    public ulong Unk_48;

    [FieldOffset(0x50)]
    public ulong Unk_50;

    [FieldOffset(0x60)]
    public uint Unk_60;
}
