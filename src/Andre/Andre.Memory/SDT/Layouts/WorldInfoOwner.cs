using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>NS_SPRJ::WorldInfoOwner</summary>
[GameClass("NS_SPRJ::WorldInfoOwner", Vtable = 0x29DCFC8, Size = 0xBA80)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xBA80)]
public unsafe struct WorldInfoOwner
{
    [FieldOffset(0x0)]
    public WorldRes Base;
}
