using System.Runtime.InteropServices;

namespace Andre.Memory.DS3;

/// <summary>NS_SPRJ::SprFD4FadeSystem</summary>
[GameClass("NS_SPRJ::SprFD4FadeSystem", Vtable = 0x294A250, Size = 0x30)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x30)]
public unsafe struct SprFD4FadeSystem
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0x8)]
    public ulong Unk_8;

    [FieldOffset(0x18)]
    public ulong Unk_18;

    [FieldOffset(0x20)]
    public float Unk_20;

    [FieldOffset(0x24)]
    public float Unk_24;

    [FieldOffset(0x28)]
    public float Unk_28;

    [FieldOffset(0x2C)]
    public float Unk_2C;
}
