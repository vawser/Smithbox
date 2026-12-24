using System.Numerics;
using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::CSFD4LocationMtx44Entity</summary>
[GameClass("CS::CSFD4LocationMtx44Entity", Vtable = 0x2C8FA80, Size = 0xB0)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xB0)]
public unsafe struct CSFD4LocationMtx44Entity
{
    [FieldOffset(0x0)]
    public CSFD4LocationMtxEntity Base;

    [FieldOffset(0x70)]
    public Vector4 Unk_70;

    [FieldOffset(0x80)]
    public Vector4 Unk_80;

    [FieldOffset(0x90)]
    public Vector4 Unk_90;

    [FieldOffset(0xA0)]
    public Vector4 Unk_A0;
}
