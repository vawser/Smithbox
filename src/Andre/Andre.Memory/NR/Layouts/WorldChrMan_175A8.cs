using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>What CS::WorldChrManImp points to at 0x175A8. It has no vtable, so the game doesn't tell its name.</summary>
[GameClass("CS::WorldChrManImp+175A8")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x29)]
public unsafe struct WorldChrMan_175A8
{
    [FieldOffset(0x0)] public ulong Unk_0;
    [FieldOffset(0x8)] public ulong Unk_8;
    [FieldOffset(0x10)] public ulong Unk_10;
    [FieldOffset(0x20)] public uint Unk_20;
    [FieldOffset(0x24)] public uint Unk_24;
    [FieldOffset(0x28)] public byte Unk_28;
}
