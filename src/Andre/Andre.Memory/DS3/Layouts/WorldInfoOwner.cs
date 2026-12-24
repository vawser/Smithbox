using System.Runtime.InteropServices;

namespace Andre.Memory.DS3;

/// <summary>NS_SPRJ::WorldInfoOwner</summary>
[GameClass("NS_SPRJ::WorldInfoOwner", Vtable = 0x27D7E50, Size = 0xAE90)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xAE90)]
public unsafe struct WorldInfoOwner
{
    [FieldOffset(0x0)]
    public WorldRes Base;
}
