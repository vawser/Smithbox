using System.Runtime.InteropServices;

namespace Andre.Memory.DS3;

/// <summary>NS_SPRJ::SprjChrMaterialModule</summary>
[GameClass("NS_SPRJ::SprjChrMaterialModule", Vtable = 0x289B5A0, Size = 0x20)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x20)]
public unsafe struct SprjChrMaterialModule
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0x8)]
    public SprjChrMaterialModule_8* Unk_8;

    [FieldOffset(0x10)]
    public ushort Unk_10;
}
