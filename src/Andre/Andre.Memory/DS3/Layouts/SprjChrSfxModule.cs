using System.Runtime.InteropServices;

namespace Andre.Memory.DS3;

/// <summary>NS_SPRJ::SprjChrSfxModule</summary>
[GameClass("NS_SPRJ::SprjChrSfxModule", Vtable = 0x289D2D0, Size = 0x38)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x38)]
public unsafe struct SprjChrSfxModule
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0x18)]
    public byte Unk_18;
}
