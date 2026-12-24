using System.Numerics;
using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::CSChrProxyListener. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("CS::CSChrProxyListener", Vtable = 0x2C9E768)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x53)]
public unsafe struct CSChrProxyListener
{
    [FieldOffset(0x0)]
    public hknpCharacterProxyListener Base;

    [FieldOffset(0x18)]
    public ulong Unk_18;

    [FieldOffset(0x20)]
    public nint Unk_20;

    [FieldOffset(0x28)]
    public nint Unk_28;

    [FieldOffset(0x30)]
    public ulong Unk_30;

    [FieldOffset(0x40)]
    public Vector4 Unk_40;

    [FieldOffset(0x51)]
    public byte Unk_51;

    [FieldOffset(0x52)]
    public byte Unk_52;
}
