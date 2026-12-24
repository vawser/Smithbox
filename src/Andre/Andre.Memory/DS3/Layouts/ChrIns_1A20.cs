using System.Runtime.InteropServices;

namespace Andre.Memory.DS3;

/// <summary>What NS_SPRJ::ChrIns points to at 0x1A20. It has no vtable, so the game doesn't tell its name.</summary>
[GameClass("NS_SPRJ::ChrIns+1A20")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x30)]
public unsafe struct ChrIns_1A20
{
    [FieldOffset(0x0)] public ulong Unk_0;
    [FieldOffset(0x28)] public ulong Unk_28;
}
