using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::WorldAreaChr. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("CS::WorldAreaChr", Vtable = 0x2C1BEB8)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x28)]
public unsafe struct WorldAreaChr
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0x18)]
    public uint Unk_18;

    [FieldOffset(0x20)]
    public ulong Unk_20;
}
