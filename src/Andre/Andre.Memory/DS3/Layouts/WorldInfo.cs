using System.Runtime.InteropServices;

namespace Andre.Memory.DS3;

/// <summary>NS_SPRJ::WorldInfo. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("NS_SPRJ::WorldInfo", Vtable = 0x27D7A50)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x1298)]
public unsafe struct WorldInfo
{
    [FieldOffset(0x0)]
    public DLNonCopyable Base;

    [FieldOffset(0x1290)]
    public ulong Unk_1290;
}
