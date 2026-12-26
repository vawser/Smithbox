using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>GXSR::GXWorld</summary>
[GameClass("GXSR::GXWorld", Vtable = 0x323FDB8, Size = 0x38)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x38)]
public unsafe struct GXWorld
{
    [FieldOffset(0x0)]
    public GXSgWorld Base;

    [FieldOffset(0x30)]
    public GXDecalManager* GXDecalManager;
}
