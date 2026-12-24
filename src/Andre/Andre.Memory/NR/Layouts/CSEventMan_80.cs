using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>What CS::CSEventManImp points to at 0x80. It has no vtable, so the game doesn't tell its name.</summary>
[GameClass("CS::CSEventManImp+80")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xD8)]
public unsafe struct CSEventMan_80
{
    [FieldOffset(0x0)] public ulong Unk_0;
    [FieldOffset(0xD4)] public byte Unk_D4;
    [FieldOffset(0xD7)] public byte Unk_D7;
}
