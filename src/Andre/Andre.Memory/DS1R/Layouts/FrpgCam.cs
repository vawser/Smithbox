using System.Runtime.InteropServices;

namespace Andre.Memory.DS1R;

/// <summary>NS_FRPG::FrpgCam. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("NS_FRPG::FrpgCam", Vtable = 0x12F2808)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x10)]
public unsafe struct FrpgCam
{
    [FieldOffset(0x0)]
    public FrpgHgCam Base;
}
