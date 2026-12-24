using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>What CS::CSSfxImp points to at 0x1A0. It has no vtable, so the game doesn't tell its name.</summary>
[GameClass("CS::CSSfxImp+1A0")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x30)]
public unsafe struct CSSfx_1A0
{
    [FieldOffset(0x0)] public ulong Unk_0;
    [FieldOffset(0x10)] public byte Unk_10;
    [FieldOffset(0x20)] public ulong Unk_20;
    [FieldOffset(0x28)] public ulong Unk_28;
}
