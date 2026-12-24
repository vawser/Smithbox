using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>NS_SPRJ::CSFD4DbgSoundPlayer</summary>
[GameClass("NS_SPRJ::CSFD4DbgSoundPlayer", Vtable = 0x2BA75D8, Size = 0x30)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x30)]
public unsafe struct CSFD4DbgSoundPlayer
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0x28)]
    public ulong Unk_28;
}
