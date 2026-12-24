using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>What CS::MapItemManImpl points to at 0x50. It has no vtable, so the game doesn't tell its name.</summary>
[GameClass("CS::MapItemManImpl+50")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x34)]
public unsafe struct MapItemMan_50
{
    [FieldOffset(0x0)] public ulong Unk_0;
    [FieldOffset(0x18)] public ulong Unk_18;
    [FieldOffset(0x30)] public uint Unk_30;
}
