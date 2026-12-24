using System.Runtime.InteropServices;

namespace Andre.Memory.DS3;

/// <summary>What NS_SPRJ::SprjSfxImp points to at 0xD8. It has no vtable, so the game doesn't tell its name.</summary>
[GameClass("NS_SPRJ::SprjSfxImp+D8")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x11)]
public unsafe struct SprjSfx_D8
{
    [FieldOffset(0x0)]
    public ulong Unk_0;

    [FieldOffset(0x10)]
    public byte Unk_10;
}
