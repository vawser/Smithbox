using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::ChrCam. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("CS::ChrCam", Vtable = 0x2C07EF8)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x80)]
public unsafe struct ChrCam
{
    [FieldOffset(0x0)]
    public CSPersCam Base;

    [FieldOffset(0x60)]
    public ulong Unk_60;

    [FieldOffset(0x68)]
    public ulong Unk_68;

    [FieldOffset(0x70)]
    public ulong Unk_70;

    [FieldOffset(0x78)]
    public ulong Unk_78;
}
