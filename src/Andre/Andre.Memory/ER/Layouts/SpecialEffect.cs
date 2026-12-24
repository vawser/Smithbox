using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::SpecialEffect</summary>
[GameClass("CS::SpecialEffect", Vtable = 0x2A4F490, Size = 0x138)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x138)]
public unsafe struct SpecialEffect
{
    [FieldOffset(0x0)] public nint Vtable;
    [FieldOffset(0x8)] public ulong Unk_8;
    [FieldOffset(0x10)] public ChrIns* ChrIns;
    [FieldOffset(0x18)] public nint Unk_18;
    [FieldOffset(0x20)] public byte Unk_20;
    [FieldOffset(0x28)] public ulong Unk_28;
}
