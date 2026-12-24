using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::WorldGridAreaChr. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("CS::WorldGridAreaChr", Vtable = 0x2C1C0F0)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x30)]
public unsafe struct WorldGridAreaChr
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0x8)]
    public ulong Unk_8;

    [FieldOffset(0x20)]
    public ulong Unk_20;

    [FieldOffset(0x28)]
    public ulong Unk_28;
}
