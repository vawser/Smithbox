using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>NS_SPRJ::WorldAreaMap</summary>
[GameClass("NS_SPRJ::WorldAreaMap", Vtable = 0x29E3230, Size = 0x20)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x20)]
public unsafe struct WorldAreaMap
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>Not named yet. Seen: set to argument r8.</summary>
    [FieldOffset(0x10)]
    public uint Unk_10;

    /// <summary>Not named yet. Seen: set to argument r9.</summary>
    [FieldOffset(0x18)]
    public ulong Unk_18;
}
