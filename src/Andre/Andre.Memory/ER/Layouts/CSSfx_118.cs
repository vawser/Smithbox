using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>What CS::CSSfxImp points to at 0x118. It has no vtable, so the game doesn't tell its name.</summary>
[GameClass("CS::CSSfxImp+118")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x28)]
public unsafe struct CSSfx_118
{
    [FieldOffset(0x0)]
    public byte Unk_0;

    [FieldOffset(0x8)]
    public ulong Unk_8;

    [FieldOffset(0x10)]
    public ulong Unk_10;

    [FieldOffset(0x18)]
    public ulong Unk_18;

    [FieldOffset(0x20)]
    public ulong Unk_20;
}
