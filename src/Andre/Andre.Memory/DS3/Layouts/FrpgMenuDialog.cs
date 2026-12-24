using System.Runtime.InteropServices;

namespace Andre.Memory.DS3;

/// <summary>NS_SPRJ::FrpgMenuDialog</summary>
[GameClass("NS_SPRJ::FrpgMenuDialog", Vtable = 0x2816388, Size = 0x180)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x180)]
public unsafe struct FrpgMenuDialog
{
    [FieldOffset(0x0)]
    public EzMenuDialog Base;
}
