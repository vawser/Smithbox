using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::WorldRes. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("CS::WorldRes", Vtable = 0x2A831A0)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xB3390)]
public unsafe struct WorldRes
{
    [FieldOffset(0x0)] public WorldInfo Base;
    [FieldOffset(0x148)] public ulong Unk_148;
    [FieldOffset(0xB3380)] public ulong Unk_B3380;
    [FieldOffset(0xB3388)] public ulong Unk_B3388;
}
