using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>What CS::CSEventManImp points to at 0xD0. It has no vtable, so the game doesn't tell its name.</summary>
[GameClass("CS::CSEventManImp+D0")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x8)]
public unsafe struct CSEventMan_D0
{
    [FieldOffset(0x0)] public byte Unk_0;
    [FieldOffset(0x4)] public uint Unk_4;
}
