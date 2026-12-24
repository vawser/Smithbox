using System.Runtime.InteropServices;

namespace Andre.Memory.DS3;

/// <summary>NS_SPRJ::SprjChrThrowModule</summary>
[GameClass("NS_SPRJ::SprjChrThrowModule", Vtable = 0x289FB50, Size = 0x170)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x170)]
public unsafe struct SprjChrThrowModule
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0x28)]
    public ulong Unk_28;

    [FieldOffset(0xA0)]
    public CsChrThrowDirectionModule CsChrThrowDirectionModule;
}
