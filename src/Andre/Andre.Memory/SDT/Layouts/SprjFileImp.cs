using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>NS_SPRJ::SprjFileImp</summary>
[GameClass("NS_SPRJ::SprjFileImp", Vtable = 0x29A3878, Size = 0xC0)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xC0)]
public unsafe struct SprjFileImp
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0x8)]
    public SprjFileImp_10* Unk_8;

    [FieldOffset(0x10)]
    public SprjFileImp_10* Unk_10;

    [FieldOffset(0x18)]
    public SprjFileImp_18* Unk_18;

    [FieldOffset(0x20)]
    public SprjFileImp_20* Unk_20;

    [FieldOffset(0x38)]
    public ulong Unk_38;

    [FieldOffset(0x40)]
    public SprjFileImp_40* Unk_40;

    [FieldOffset(0xA0)]
    public ulong Unk_A0;

    [FieldOffset(0xA8)]
    public ulong Unk_A8;

    [FieldOffset(0xB0)]
    public ulong Unk_B0;
}
