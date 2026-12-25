using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>CS::WorldInfoOwner</summary>
[GameClass("CS::WorldInfoOwner", Vtable = 0x38AC118, Size = 0x29800)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x29800)]
public unsafe struct WorldInfoOwner
{
    [FieldOffset(0x0)]
    public WorldRes Base;
}
