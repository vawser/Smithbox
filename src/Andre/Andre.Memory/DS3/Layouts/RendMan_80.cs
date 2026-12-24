using System.Runtime.InteropServices;

namespace Andre.Memory.DS3;

/// <summary>What NS_SPRJ::RendManImp points to at 0x80. It has no vtable, so the game doesn't tell its name.</summary>
[GameClass("NS_SPRJ::RendManImp+80")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x8)]
public unsafe struct RendMan_80
{
    [FieldOffset(0x0)]
    public ulong Unk_0;
}
