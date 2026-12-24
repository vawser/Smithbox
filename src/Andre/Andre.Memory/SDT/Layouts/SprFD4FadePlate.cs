using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>NS_SPRJ::SprFD4FadePlate</summary>
[GameClass("NS_SPRJ::SprFD4FadePlate", Vtable = 0x2B4DA78, Size = 0x78)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x78)]
public unsafe struct SprFD4FadePlate
{
    [FieldOffset(0x0)]
    public DLReferenceCountObject Base;

    [FieldOffset(0x48)]
    public ulong Unk_48;

    [FieldOffset(0x50)]
    public ulong Unk_50;

    [FieldOffset(0x68)]
    public ulong Unk_68;
}
