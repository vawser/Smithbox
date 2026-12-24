using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::WorldInfoOwner</summary>
[GameClass("CS::WorldInfoOwner", Vtable = 0x2A82FD0, Size = 0xB33A0)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xB33A0)]
public unsafe struct WorldInfoOwner
{
    [FieldOffset(0x0)]
    public WorldRes Base;
}
