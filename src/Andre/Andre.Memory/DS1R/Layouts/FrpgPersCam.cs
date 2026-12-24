using System.Runtime.InteropServices;

namespace Andre.Memory.DS1R;

/// <summary>NS_FRPG::FrpgPersCam</summary>
[GameClass("NS_FRPG::FrpgPersCam", Vtable = 0x12F2D90, Size = 0x60)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x60)]
public unsafe struct FrpgPersCam
{
    [FieldOffset(0x0)]
    public FrpgCam Base;
}
