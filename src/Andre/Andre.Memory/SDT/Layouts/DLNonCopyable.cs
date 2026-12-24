using System.Numerics;
using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>DLUT::DLNonCopyable</summary>
[GameClass("DLUT::DLNonCopyable", Vtable = 0x29706D8, Size = 0x148)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x148)]
public unsafe struct DLNonCopyable
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0x8)]
    public SceneHolder SceneHolder;

    [FieldOffset(0x18)]
    public Vector4 Unk_18;

    [FieldOffset(0x40)]
    public ulong Unk_40;

    [FieldOffset(0x68)]
    public ulong Unk_68;

    [FieldOffset(0xB0)]
    public ulong Unk_B0;
}
