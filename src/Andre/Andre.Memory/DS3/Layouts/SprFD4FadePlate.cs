using System.Runtime.InteropServices;

namespace Andre.Memory.DS3;

/// <summary>NS_SPRJ::SprFD4FadePlate</summary>
[GameClass("NS_SPRJ::SprFD4FadePlate", Vtable = 0x2949D70, Size = 0x78)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x78)]
public unsafe struct SprFD4FadePlate
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0x30)]
    public FD4TimeTemplate_float FD4TimeTemplate_float;

    [FieldOffset(0x60)]
    public ulong Unk_60;

    [FieldOffset(0x68)]
    public ulong Unk_68;
}
