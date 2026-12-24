using System.Runtime.InteropServices;

namespace Andre.Memory.DS3;

/// <summary>NS_SPRJ::WorldRes. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("NS_SPRJ::WorldRes", Vtable = 0x27D7FB8)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xAE88)]
public unsafe struct WorldRes
{
    [FieldOffset(0x0)]
    public WorldInfo Base;

    [FieldOffset(0xAE80)]
    public ulong Unk_AE80;
}
