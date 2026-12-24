using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>What CS::PlayerGameData points to at 0x6F8. It has no vtable, so the game doesn't tell its name.</summary>
[GameClass("CS::PlayerGameData+6F8")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x1F84)]
public unsafe struct PlayerGameData_6F8
{
    [FieldOffset(0x0)] public ulong Unk_0;
    [FieldOffset(0x8)] public ulong Unk_8;
    [FieldOffset(0x18)] public ulong Unk_18;
    [FieldOffset(0x20)] public ulong Unk_20;
    [FieldOffset(0x28)] public ulong Unk_28;
    [FieldOffset(0x1F78)] public ulong Unk_1F78;
    [FieldOffset(0x1F80)] public ushort Unk_1F80;
    [FieldOffset(0x1F82)] public ushort Unk_1F82;
}
