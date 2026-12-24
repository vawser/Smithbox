using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>GXUT::GXGUIResourceRepository. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("GXUT::GXGUIResourceRepository", Vtable = 0x2F1F1D8)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x10)]
public unsafe struct GXGUIResourceRepository
{
    [FieldOffset(0x0)]
    public IGXResourceRepository Base;
}
