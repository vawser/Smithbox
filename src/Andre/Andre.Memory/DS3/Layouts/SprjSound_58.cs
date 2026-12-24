using System.Runtime.InteropServices;

namespace Andre.Memory.DS3;

/// <summary>What NS_SPRJ::SprjSoundImp points to at 0x58. It has no vtable, so the game doesn't tell its name.</summary>
[GameClass("NS_SPRJ::SprjSoundImp+58")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x8)]
public unsafe struct SprjSound_58
{
    [FieldOffset(0x0)]
    public ulong Unk_0;
}
