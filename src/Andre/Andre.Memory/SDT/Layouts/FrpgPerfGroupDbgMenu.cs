using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>NS_SPRJ::FrpgPerfGroupDbgMenu. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("NS_SPRJ::FrpgPerfGroupDbgMenu", Vtable = 0x2A09F40)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x28)]
public unsafe struct FrpgPerfGroupDbgMenu
{
    [FieldOffset(0x0)]
    public FrpgPerfGroup Base;
}
