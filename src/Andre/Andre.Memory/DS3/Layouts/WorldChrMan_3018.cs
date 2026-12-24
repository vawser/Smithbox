using System.Runtime.InteropServices;

namespace Andre.Memory.DS3;

/// <summary>What NS_SPRJ::WorldChrManImp points to at 0x3018. It has no vtable, so the game doesn't tell its name.</summary>
[GameClass("NS_SPRJ::WorldChrManImp+3018")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x8)]
public unsafe struct WorldChrMan_3018
{
    [FieldOffset(0x0)]
    public ulong Unk_0;
}
