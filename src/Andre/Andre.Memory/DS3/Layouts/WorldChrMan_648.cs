using System.Runtime.InteropServices;

namespace Andre.Memory.DS3;

/// <summary>What NS_SPRJ::WorldChrManImp points to at 0x648. It has no vtable, so the game doesn't tell its name.</summary>
[GameClass("NS_SPRJ::WorldChrManImp+648")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x18)]
public unsafe struct WorldChrMan_648
{
    [FieldOffset(0x0)]
    public ulong Unk_0;

    [FieldOffset(0x10)]
    public ulong Unk_10;
}
