using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>What CS::PlayerIns points to at 0x638. It has no vtable, so the game doesn't tell its name.</summary>
[GameClass("CS::PlayerIns+638")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x28)]
public unsafe struct PlayerIns_638
{
    [FieldOffset(0x8)] public uint Unk_8;
    [FieldOffset(0x24)] public uint Unk_24;
}
