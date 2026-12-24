using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>What CS::CSEventManImp points to at 0xE0. It has no vtable, so the game doesn't tell its name.</summary>
[GameClass("CS::CSEventManImp+E0")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x22)]
public unsafe struct CSEventMan_E0
{
    [FieldOffset(0x0)] public ulong Unk_0;
    [FieldOffset(0x8)] public ulong Unk_8;
    [FieldOffset(0x10)] public ulong Unk_10;
    [FieldOffset(0x18)] public ulong Unk_18;
    [FieldOffset(0x20)] public byte Unk_20;
    [FieldOffset(0x21)] public byte Unk_21;
}
