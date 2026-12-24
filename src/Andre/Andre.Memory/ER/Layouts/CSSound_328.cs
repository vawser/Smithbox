using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>What CS::CSSoundImp points to at 0x328. It has no vtable, so the game doesn't tell its name.</summary>
[GameClass("CS::CSSoundImp+328")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x1624)]
public unsafe struct CSSound_328
{
    [FieldOffset(0x1)] public byte Unk_1;
    [FieldOffset(0x1C4)] public short Unk_1C4;
    [FieldOffset(0x230)] public ulong Unk_230;
    [FieldOffset(0x1620)] public float Unk_1620;
}
