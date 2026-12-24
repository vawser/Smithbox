using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>FX4HG::FXHGSfxCtrl</summary>
[GameClass("FX4HG::FXHGSfxCtrl", Vtable = 0x29CD9D8, Size = 0x420)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x420)]
public unsafe struct FXHGSfxCtrl
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0x58)]
    public ulong Unk_58;

    [FieldOffset(0x60)]
    public ulong Unk_60;
}
