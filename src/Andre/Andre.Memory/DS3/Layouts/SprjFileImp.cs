using System.Runtime.InteropServices;

namespace Andre.Memory.DS3;

/// <summary>NS_SPRJ::SprjFileImp</summary>
[GameClass("NS_SPRJ::SprjFileImp", Vtable = 0x279AAA8, Size = 0xA0)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xA0)]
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
    public ulong Unk_20;

    [FieldOffset(0x38)]
    public uint Unk_38;
}
