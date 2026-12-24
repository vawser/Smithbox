using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>What CS::CSEventManImp points to at 0x58. It has no vtable, so the game doesn't tell its name.</summary>
[GameClass("CS::CSEventManImp+58")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x24)]
public unsafe struct CSEventMan_58
{
    [FieldOffset(0x0)] public ulong Unk_0;
    [FieldOffset(0x10)] public ulong Unk_10;
    [FieldOffset(0x20)] public uint Unk_20;
}
