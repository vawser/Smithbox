using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>NS_SPRJ::SprjFadeImp</summary>
[GameClass("NS_SPRJ::SprjFadeImp", Vtable = 0x2B4E210, Size = 0x58)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x58)]
public unsafe struct SprjFadeImp
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0x8)]
    public SprFD4FadeSystem* SprFD4FadeSystem;

    [FieldOffset(0x10)]
    public SprFD4FadePlate* SprFD4FadePlate;

    [FieldOffset(0x50)]
    public byte Unk_50;
}
