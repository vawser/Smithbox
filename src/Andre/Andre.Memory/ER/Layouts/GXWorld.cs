using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>GXSR::GXWorld</summary>
[GameClass("GXSR::GXWorld", Vtable = 0x2F1D6D8, Size = 0x40)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x40)]
public unsafe struct GXWorld
{
    [FieldOffset(0x0)]
    public GXSgWorld Base;

    /// <summary>Points to a GXSR::GXDecalManager</summary>
    [FieldOffset(0x30)]
    public nint GXDecalManager;

    [FieldOffset(0x38)]
    public nint Unk_38;
}
